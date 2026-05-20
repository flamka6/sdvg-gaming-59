// DecompilerFi decompiler from Assembly-CSharp.dll class: DrawSkeleton
using UnityEngine;

public class DrawSkeleton : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		DrawTransform(base.transform);
	}

	private void DrawTransform(Transform t)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			Gizmos.DrawLine(t.position, t.GetChild(i).position);
			DrawTransform(t.GetChild(i));
		}
	}
}
