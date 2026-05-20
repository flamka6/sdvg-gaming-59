// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseProjectile
using GameMenu;
using ProtoBuf;
using Rust;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseProjectile : AttackEntity
{
	[Serializable]
	public class Magazine
	{
		[Serializable]
		public struct Definition
		{
			[Tooltip("Set to 0 to not use inbuilt mag")]
			public int builtInSize;

			[Tooltip("If using inbuilt mag, will accept these types of ammo")]
			[InspectorFlags]
			public AmmoTypes ammoTypes;
		}

		public Definition definition;

		public int capacity;

		public int contents;

		[ItemSelector(ItemCategory.All)]
		public ItemDefinition ammoType;

		public void ServerInit()
		{
			if (definition.builtInSize > 0)
			{
				capacity = definition.builtInSize;
			}
		}

		public ProtoBuf.Magazine Save()
		{
			ProtoBuf.Magazine magazine = new ProtoBuf.Magazine();
			if (ammoType == null)
			{
				magazine.capacity = capacity;
				magazine.contents = 0;
				magazine.ammoType = 0;
			}
			else
			{
				magazine.capacity = capacity;
				magazine.contents = contents;
				magazine.ammoType = ammoType.itemid;
			}
			return magazine;
		}

		public void Load(ProtoBuf.Magazine mag)
		{
			contents = mag.contents;
			capacity = mag.capacity;
			ammoType = ItemManager.FindItemDefinition(mag.ammoType);
		}

		public bool CanReload(BasePlayer owner)
		{
			if (contents >= capacity)
			{
				return false;
			}
			return owner.inventory.HasAmmo(definition.ammoTypes);
		}
	}

	public Magazine primaryMagazine;

	public int projectileAmount;

	public float aimCone;

	public float repeatDelay;

	public bool automatic;

	public string attackEffect = "weapons/vm_bolt_rifle/attack";

	public float aimSway = 3f;

	public float aimSwaySpeed = 1f;

	public RecoilProperties recoil;

	public bool aiming;

	public float projectileVelocity = 200f;

	public float projectileVelocityRandom = 20f;

	public float reloadTime = 1f;

	public bool noAimingWhileCycling;

	public bool hasADS = true;

	public Menu.Option myOptionInformation;

	[NonSerialized]
	protected float timeSinceLastAttack = 60f;

	[NonSerialized]
	protected float timeSinceLastReload = 60f;

	[NonSerialized]
	protected bool isReloading;

	private static int lastProjectileID = 1;

	public override void Frame()
	{
		if (base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_SECONDARY))
		{
			base.ownerPlayer.BlockSprint(0.2f);
			bool flag = base.ownerPlayer.IsDucked();
			float num = Time.time * aimSwaySpeed;
			float num2 = Mathf.Sin(Time.time * 2f);
			float num3 = (!(num2 < 0f)) ? 1f : (1f - Mathf.Clamp(Mathf.Abs(num2) / 1f, 0f, 1f));
			float num4 = aimSway * ((!flag) ? 1f : 0.6f) * num3;
			Vector3 viewVars = base.ownerPlayer.input.ClientLookVars();
			viewVars.y += (Mathf.PerlinNoise(num, num) - 0.5f) * num4 * Time.deltaTime;
			viewVars.x += (Mathf.PerlinNoise(num + 0.1f, num + 0.2f) - 0.5f) * num4 * Time.deltaTime;
			base.ownerPlayer.input.SetViewVars(viewVars);
		}
		base.Frame();
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		timeSinceLastAttack += delta;
		timeSinceLastReload += delta;
		if (base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY))
		{
			base.ownerPlayer.BlockSprint(0.2f);
		}
		bool flag = base.ownerPlayer.CanAttack() && !isReloading;
		aiming = (hasADS && flag && base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_SECONDARY) && (!noAimingWhileCycling || timeSinceLastAttack >= repeatDelay));
		if ((bool)viewModel)
		{
			viewModel.ironSights = aiming;
		}
		if (flag)
		{
			DoAttack();
		}
		DoReload();
	}

	private void DoReload()
	{
		if (timeSinceLastReload < reloadTime)
		{
			return;
		}
		if (isReloading)
		{
			isReloading = false;
			ServerRPC("Reload", timeSinceLastReload);
		}
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.RELOAD) && primaryMagazine.CanReload(base.ownerPlayer))
		{
			isReloading = true;
			timeSinceLastReload = 0f;
			if ((bool)viewModel)
			{
				viewModel.Play("reload");
			}
			base.ownerPlayer.SendSignalBroadcast(Signal.Reload);
		}
	}

	public virtual void DoAttack()
	{
		if (!base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY) || (!automatic && !base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY)) || timeSinceLastAttack <= repeatDelay)
		{
			return;
		}
		if (primaryMagazine.contents <= 0)
		{
			if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
			{
				DryFire();
			}
			return;
		}
		primaryMagazine.contents--;
		timeSinceLastAttack = 0f;
		SendSignalBroadcast(Signal.Attack);
		if ((bool)viewModel)
		{
			viewModel.Play("attack");
			if ((bool)recoil)
			{
				float num = (!aiming) ? 1f : recoil.ADSScale;
				float num2 = (!base.ownerPlayer.movement.IsDucked) ? 1f : 0.5f;
				float d = num * num2;
				AddPunch(new Vector3(UnityEngine.Random.Range(recoil.recoilPitchMin, recoil.recoilPitchMax), UnityEngine.Random.Range(recoil.recoilYawMin, recoil.recoilYawMax), 0f) * d, UnityEngine.Random.Range(recoil.timeToTakeMin, recoil.timeToTakeMax));
			}
		}
		LaunchProjectile();
		UpdateAmmoDisplay();
	}

	public virtual void LaunchProjectile()
	{
		LaunchProjectileClientside(primaryMagazine.ammoType, projectileAmount, aimCone);
	}

	public void DryFire()
	{
		timeSinceLastAttack = 0f;
		SendSignalBroadcast(Signal.DryFire);
		if ((bool)viewModel)
		{
			viewModel.Play("dryfire");
		}
	}

	public override void GetItemOptions(List<Option> options)
	{
	}

	public override void OnSignal(Signal signal)
	{
		base.OnSignal(signal);
		if (signal == Signal.Attack)
		{
			Effect.client.Run(attackEffect, base.gameObject);
			BasePlayer ownerPlayer = base.ownerPlayer;
			if ((bool)ownerPlayer)
			{
				ownerPlayer.OnSignal(Signal.Attack);
			}
		}
		if (signal != Signal.DryFire)
		{
		}
	}

	internal void LaunchProjectileClientside(ItemDefinition ammo, int projectileCount, float aimCone)
	{
		ItemModProjectile component = ammo.GetComponent<ItemModProjectile>();
		if (component == null)
		{
			UnityEngine.Debug.Log("Ammo doesn't have a Projectile module!");
			return;
		}
		ProjectileShoot projectileShoot = new ProjectileShoot();
		projectileShoot.projectiles = new List<ProjectileShoot.Projectile>();
		projectileShoot.ammoType = ammo.itemid;
		for (int i = 0; i < projectileCount; i++)
		{
			lastProjectileID++;
			Vector3 position = base.ownerPlayer.eyes.position;
			Vector3 vector = base.ownerPlayer.eyes.Forward();
			if (aimCone > 0f)
			{
				Quaternion rotation = base.ownerPlayer.eyes.rotation;
				rotation = Quaternion.Euler(UnityEngine.Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f), UnityEngine.Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f), UnityEngine.Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f)) * rotation;
				vector = rotation * Vector3.forward;
				if (ConsoleGlobal.developer > 0)
				{
					DDraw.Arrow(position, position + vector * 3f, 0.1f, Color.white, 20f);
				}
			}
			Vector3 vector2 = vector * (projectileVelocity + UnityEngine.Random.Range(0f - projectileVelocityRandom, projectileVelocityRandom));
			Projectile projectile = CreateProjectile(component.projectileObject.targetObject, position, vector, vector2);
			int seed = UnityEngine.Random.Range(0, 255);
			if (projectile != null)
			{
				projectile.seed = seed;
				projectile.owner = base.ownerPlayer;
				projectile.sourceWeapon = net.ID;
				projectile.projectileID = lastProjectileID;
			}
			ProjectileShoot.Projectile projectile2 = new ProjectileShoot.Projectile();
			projectile2.projectileID = lastProjectileID;
			projectile2.startPos = position;
			projectile2.startVel = vector2;
			projectile2.seed = seed;
			projectileShoot.projectiles.Add(projectile2);
		}
		ServerRPC("CLProject", projectileShoot.ToProtoBytes());
	}

	private Projectile CreateProjectile(GameObject prefabSource, Vector3 pos, Vector3 forward, Vector3 velocity)
	{
		GameObject gameObject = GameManager.client.CreatePrefab(prefabSource, pos, Quaternion.LookRotation(forward));
		if (gameObject == null)
		{
			return null;
		}
		Projectile component = gameObject.GetComponent<Projectile>();
		component.InitializeVelocity(velocity);
		return component;
	}

	protected virtual void UpdateAmmoDisplay()
	{
		Item ownerItem = GetOwnerItem();
		if (ownerItem != null)
		{
			if (primaryMagazine.capacity == 1)
			{
				ownerItem.amountTextOverride = $"{primaryMagazine.contents}";
			}
			else
			{
				ownerItem.amountTextOverride = $"{primaryMagazine.contents}/{primaryMagazine.capacity}";
			}
			GlobalMessages.onInventoryChanged.Call();
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseProjectile != null && info.msg.baseProjectile.primaryMagazine != null)
		{
			primaryMagazine.Load(info.msg.baseProjectile.primaryMagazine);
		}
		UpdateAmmoDisplay();
	}
}
