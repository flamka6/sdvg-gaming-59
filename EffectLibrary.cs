// DecompilerFi decompiler from Assembly-CSharp.dll class: EffectLibrary
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public static class EffectLibrary
{
	internal static bool Initialized = false;

	internal static Dictionary<Effect.Type, Action<Effect>> EffectLookup = new Dictionary<Effect.Type, Action<Effect>>();

	private static void GenericEffectSpawn(Effect effect)
	{
		CreateEffect(effect.pooledString, effect);
	}

	private static void ProjectileEffectSpawn(Effect effect)
	{
		GameObject gameObject = GameManager.client.CreatePrefab(effect.pooledString, effect.worldPos, Quaternion.LookRotation(effect.worldNrm), active: false);
		if (!(gameObject == null))
		{
			Projectile component = gameObject.GetComponent<Projectile>();
			if ((bool)component)
			{
				BasePlayer basePlayer = component.owner = ((effect.source == 0L) ? null : BasePlayer.FindByID_Clientside(effect.source));
				component.seed = effect.number;
				component.InitializeVelocity(effect.worldNrm * effect.scale);
			}
			IEffect[] componentsInChildren = gameObject.GetComponentsInChildren<IEffect>(includeInactive: true);
			foreach (IEffect effect2 in componentsInChildren)
			{
				effect2.SetupEffect(effect);
			}
			gameObject.SetActive(value: true);
		}
	}

	public static void Init()
	{
		Initialized = true;
		EffectLookup.Add(Effect.Type.Generic, GenericEffectSpawn);
		EffectLookup.Add(Effect.Type.Projectile, ProjectileEffectSpawn);
	}

	public static void Run(Effect fx)
	{
		if (!Initialized)
		{
			Init();
		}
		if (!EffectLookup.TryGetValue(fx.type, out Action<Effect> value))
		{
			UnityEngine.Debug.Log("Unhandled Effect:" + fx.type);
		}
		else
		{
			value(fx);
		}
	}

	public static GameObject CreateEffect(string strPrefab, Transform parent, [Optional] Vector3 pos, [Optional] Quaternion rot)
	{
		GameObject gameObject = GameManager.client.CreatePrefab(strPrefab, pos, rot, active: false);
		if ((bool)gameObject)
		{
			if ((bool)parent)
			{
				gameObject.transform.parent = parent;
			}
			gameObject.SetActive(value: true);
		}
		return gameObject;
	}

	public static GameObject CreateEffect(string strPrefab, Effect effect)
	{
		Quaternion localRotation = Quaternion.identity;
		Quaternion rot = Quaternion.identity;
		if (effect.worldNrm != Vector3.zero)
		{
			rot = Quaternion.LookRotation(effect.worldNrm, Vector3.up);
		}
		if (effect.normal != Vector3.zero)
		{
			localRotation = Quaternion.LookRotation(effect.normal, Vector3.up);
		}
		GameObject gameObject = GameManager.client.FindPrefab(strPrefab);
		if (gameObject == null)
		{
			return null;
		}
		MaxSpawnDistance component = gameObject.GetComponent<MaxSpawnDistance>();
		if (component != null)
		{
			Vector3 pos = effect.worldPos;
			if (effect.attached)
			{
				pos = effect.transform.localToWorldMatrix.MultiplyPoint3x4(effect.origin);
			}
			if ((bool)effect.gameObject)
			{
				pos = effect.gameObject.transform.localToWorldMatrix.MultiplyPoint3x4(effect.origin);
			}
			if (MainCamera.Distance(pos) > component.maxDistance)
			{
				return null;
			}
		}
		GameObject gameObject2 = GameManager.client.CreatePrefab(gameObject, effect.worldPos, rot, active: false);
		if (gameObject2 == null)
		{
			return null;
		}
		if (effect.attached)
		{
			gameObject2.transform.parent = effect.transform;
			gameObject2.transform.localPosition = effect.origin;
			gameObject2.transform.localRotation = localRotation;
		}
		else if ((bool)effect.gameObject)
		{
			gameObject2.transform.parent = effect.gameObject.transform;
			gameObject2.transform.localPosition = effect.origin;
			gameObject2.transform.localRotation = localRotation;
		}
		IEffect[] componentsInChildren = gameObject2.GetComponentsInChildren<IEffect>(includeInactive: true);
		foreach (IEffect effect2 in componentsInChildren)
		{
			effect2.SetupEffect(effect);
		}
		gameObject2.SetActive(value: true);
		return gameObject2;
	}

	public static GameObject CreateEffect(string strPrefab, Vector3 vPos, Quaternion aAngle)
	{
		GameObject gameObject = GameManager.client.CreatePrefab(strPrefab, vPos, aAngle, active: false);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.SetActive(value: true);
		return gameObject;
	}
}
