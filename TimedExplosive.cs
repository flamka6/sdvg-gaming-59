// DecompilerFi decompiler from Assembly-CSharp.dll class: TimedExplosive
using Rust;
using System;
using System.Collections.Generic;

public class TimedExplosive : BaseEntity
{
	public float timerAmountMin = 10f;

	public float timerAmountMax = 20f;

	public float minExplosionRadius;

	public float explosionRadius = 10f;

	public bool canStick;

	public GameObjectRef explosionEffect;

	public GameObjectRef stickEffect;

	public GameObjectRef bounceEffect;

	public List<DamageTypeEntry> damageTypes = new List<DamageTypeEntry>();

	[NonSerialized]
	private float lastBounceTime;
}
