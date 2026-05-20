// DecompilerFi decompiler from Assembly-CSharp.dll class: ColorMapper
using System.Collections.Generic;
using UnityEngine;

public abstract class ColorMapper : MonoBehaviour
{
	public abstract void Map(IList<Vector3> points, Vector3 planeNormal, out Color32[] colorsA, out Color32[] colorsB);
}
