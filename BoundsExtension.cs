// DecompilerFi decompiler from Assembly-CSharp.dll class: BoundsExtension
using UnityEngine;

public static class BoundsExtension
{
	public static Bounds XZ3D(this Bounds bounds)
	{
		return new Bounds(bounds.center.XZ3D(), bounds.size.XZ3D());
	}
}
