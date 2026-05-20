// DecompilerFi decompiler from Assembly-CSharp.dll class: UvMapper
using System.Collections.Generic;
using UnityEngine;

public abstract class UvMapper : MonoBehaviour
{
	public abstract void Map(IList<Vector3> points, Vector3 planeNormal, out Vector4[] tangentsA, out Vector4[] tangentsB, out Vector2[] uvsA, out Vector2[] uvsB);
}
