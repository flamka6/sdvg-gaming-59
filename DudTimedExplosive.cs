// DecompilerFi decompiler from Assembly-CSharp.dll class: DudTimedExplosive
using System;
using UnityEngine;

[EntityMenuHost]
public class DudTimedExplosive : TimedExplosive
{
	public GameObjectRef fizzleEffect;

	public GameObject wickSpark;

	public AudioSource wickSound;

	public float dudChance = 0.3f;

	[ItemSelector(ItemCategory.All)]
	public ItemDefinition itemToGive;

	[NonSerialized]
	private float explodeTime;

	private bool IsWickBurning()
	{
		return HasFlag(Flags.On);
	}

	public override void Load(LoadInfo info)
	{
		bool flag = IsWickBurning();
		base.Load(info);
		bool flag2 = IsWickBurning();
		if (info.msg.dudExplosive != null)
		{
			explodeTime = Time.realtimeSinceStartup + info.msg.dudExplosive.fuseTimeLeft;
		}
		if (base.isClient && flag != flag2)
		{
			wickSpark.SetActive(flag2);
			if (flag2)
			{
				wickSound.Play();
			}
			else
			{
				wickSound.Stop();
			}
		}
	}

	public void Update()
	{
		if (!base.isServer && IsWickBurning())
		{
			float num = Mathf.Clamp(explodeTime - Time.realtimeSinceStartup, 0f, 3f);
			float num2 = (1f - num / 3f) * 1f;
			wickSound.pitch = 1f + num2;
		}
	}

	[Menu.ShowIf("Menu_PickupDud_ShowIf")]
	[Menu.Icon("player_loot")]
	[Menu("pickup_dud", "Pick up", "")]
	[Menu.Description("pickup_dud_desc", "Pick up this dud")]
	public void Menu_Pickup(BasePlayer player)
	{
		ServerRPC("RPC_Pickup");
	}

	public bool Menu_PickupDud_ShowIf(BasePlayer player)
	{
		return !IsWickBurning();
	}
}
