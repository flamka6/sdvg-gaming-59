// DecompilerFi decompiler from Assembly-CSharp.dll class: StabilityPinPoint
using System;

public class StabilityPinPoint : PrefabAttribute
{
	public float factor = 1f;

	protected override Type GetIndexedType()
	{
		return typeof(StabilityPinPoint);
	}
}
