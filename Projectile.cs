// DecompilerFi decompiler from Assembly-CSharp.dll class: Projectile
using ProtoBuf;
using Rust;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
	public Vector3 initialVelocity;

	public float drag;

	public float gravityModifier = 1f;

	public BasePlayer owner;

	public uint sourceWeapon;

	public int projectileID;

	public float thickness;

	public bool remainInWorld;

	public float stickProbability;

	public float breakProbability;

	public float ricochetChance;

	public List<DamageTypeEntry> damageTypes = new List<DamageTypeEntry>();

	public float fullDamageVelocity = 200f;

	private Vector3 _currentVelocity = Vector3.zero;

	[NonSerialized]
	public int seed;

	public Vector3 currentVelocity => _currentVelocity;

	public float velocityScalar => currentVelocity.magnitude / fullDamageVelocity;

	public bool isAuthoritive => owner != null;

	private void Start()
	{
	}

	public void InitializeVelocity(Vector3 overrideVel)
	{
		initialVelocity = overrideVel;
		_currentVelocity = initialVelocity;
	}

	private void Update()
	{
		int num = UnityEngine.Random.seed;
		UnityEngine.Random.seed = seed;
		DoMovement();
		UnityEngine.Random.seed = num;
	}

	private void DoMovement()
	{
		_currentVelocity += Physics.gravity * gravityModifier * Time.deltaTime * Time.timeScale;
		_currentVelocity -= _currentVelocity.normalized * (_currentVelocity.magnitude * drag * Time.deltaTime);
		Vector3 vector = _currentVelocity * Time.deltaTime * Time.timeScale;
		if (vis.attack && isAuthoritive && LocalPlayer.isAdmin)
		{
			DDraw.Arrow(base.transform.position, base.transform.position + vector, 0.1f, Color.yellow, 60f);
		}
		HitTest hitTest = new HitTest();
		hitTest.AttackRay = new Ray(base.transform.position, vector.normalized);
		hitTest.MaxDistance = vector.magnitude;
		hitTest.ignoreEntity = owner;
		hitTest.Radius = thickness;
		if (GameTrace.Trace(hitTest, CollisionSettings.BulletAttack()))
		{
			float num = UnityEngine.Random.Range(0f, 1f);
			bool flag = false;
			if (ricochetChance > 0f && num <= ricochetChance && currentVelocity.magnitude > 50f && (hitTest.HitEntity == null || !hitTest.HitEntity.GetComponent<BaseCombatEntity>()))
			{
				float num2 = 90f - Vector3.Angle(-vector.normalized, hitTest.HitNormal);
				float num3 = Mathf.Clamp(1f - num2 / 30f, 0f, 1f);
				if (num3 > 0f)
				{
					Quaternion lhs = Quaternion.LookRotation(hitTest.HitNormal);
					Vector3 normalized = (lhs * Quaternion.Euler(UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f)) * Vector3.forward).normalized;
					_currentVelocity = Vector3.Reflect(vector.normalized, normalized) * currentVelocity.magnitude * num3 * 0.8f;
					vector = _currentVelocity * Time.deltaTime * Time.timeScale;
					base.transform.position += hitTest.HitNormal * 0.001f;
					flag = true;
					Effect.client.Run("fx/ricochet/ricochet" + UnityEngine.Random.Range(1, 5), hitTest.HitPoint, hitTest.HitNormal);
				}
			}
			if (!flag)
			{
				if (vis.attack && isAuthoritive && LocalPlayer.isAdmin)
				{
					DDraw.Sphere(hitTest.HitPointWorld(), 0.1f, Color.yellow, 60f);
				}
				OnHit(hitTest);
				return;
			}
		}
		base.transform.position += vector;
		base.transform.rotation = Quaternion.LookRotation(vector);
	}

	private void OnHit(HitTest hit)
	{
		if (isAuthoritive)
		{
			PlayerProjectileAttack playerProjectileAttack = new PlayerProjectileAttack();
			playerProjectileAttack.hitVelocity = currentVelocity;
			playerProjectileAttack.playerAttack = new PlayerAttack();
			playerProjectileAttack.playerAttack.attack = hit.BuildAttackMessage();
			playerProjectileAttack.playerAttack.sourceWeapon = sourceWeapon;
			playerProjectileAttack.playerAttack.projectileID = projectileID;
			owner.SendProjectileAttack(playerProjectileAttack);
			if (client.prediction)
			{
				HitInfo hitInfo = new HitInfo();
				hitInfo.LoadFromAttack(playerProjectileAttack.playerAttack.attack, serverSide: false);
				hitInfo.Initiator = owner;
				hitInfo.ProjectileID = projectileID;
				hitInfo.IsPredicting = true;
				hitInfo.damageTypes.Add(damageTypes);
				owner.SharedProjectileAttack(hitInfo);
			}
		}
		BroadcastMessage("OnParentDestroying", SendMessageOptions.DontRequireReceiver);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
