// DecompilerFi decompiler from Assembly-CSharp.dll class: TriggerTemperature
using UnityEngine;

public class TriggerTemperature : TriggerBase
{
	public float Temperature = 50f;

	public float triggerSize;

	private void OnValidate()
	{
		float radius = GetComponent<SphereCollider>().radius;
		Vector3 localScale = base.transform.localScale;
		triggerSize = radius * localScale.y;
	}
}
