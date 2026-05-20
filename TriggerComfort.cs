// DecompilerFi decompiler from Assembly-CSharp.dll class: TriggerComfort
using System.Collections.Generic;
using UnityEngine;

public class TriggerComfort : TriggerBase
{
	private List<BasePlayer> _players = new List<BasePlayer>();

	private float _targetComfort;

	public float triggerSize;

	public float baseComfort = 0.5f;

	public float minComfortRange = 2.5f;

	private float perPlayerComfortBonus = 0.25f;

	private float bonusComfort;

	private void OnValidate()
	{
		float radius = GetComponent<SphereCollider>().radius;
		Vector3 localScale = base.transform.localScale;
		triggerSize = radius * localScale.y;
	}
}
