// DecompilerFi decompiler from Assembly-CSharp.dll class: GroundWatch
using UnityEngine;

public class GroundWatch : MonoBehaviour, IServerComponent
{
	public static LayerMask layerMask = LayerMask.GetMask("World", "Terrain", "Construction");

	public Vector3 groundPosition = Vector3.zero;
}
