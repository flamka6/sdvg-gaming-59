// DecompilerFi decompiler from Assembly-CSharp.dll class: TriggerHurtEx
using Rust;
using System.Collections.Generic;
using UnityEngine;

public class TriggerHurtEx : TriggerBase, IServerComponent
{
	public enum HurtType
	{
		Simple,
		IncludeBleedingAndScreenShake
	}

	public float repeatRate = 0.1f;

	[Header("On Enter")]
	public List<DamageTypeEntry> damageOnEnter;

	public GameObjectRef effectOnEnter;

	public HurtType hurtTypeOnEnter;

	[Header("On Timer (damage per second)")]
	public List<DamageTypeEntry> damageOnTimer;

	public GameObjectRef effectOnTimer;

	public HurtType hurtTypeOnTimer;

	[Header("On Move (damage per meter)")]
	public List<DamageTypeEntry> damageOnMove;

	public GameObjectRef effectOnMove;

	public HurtType hurtTypeOnMove;

	[Header("On Leave")]
	public List<DamageTypeEntry> damageOnLeave;

	public GameObjectRef effectOnLeave;

	public HurtType hurtTypeOnLeave;
}
