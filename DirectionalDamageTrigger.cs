// DecompilerFi decompiler from Assembly-CSharp.dll class: DirectionalDamageTrigger
using Rust;
using System.Collections.Generic;

public class DirectionalDamageTrigger : TriggerBase
{
	public float repeatRate = 1f;

	public List<DamageTypeEntry> damageType;

	public GameObjectRef attackEffect;
}
