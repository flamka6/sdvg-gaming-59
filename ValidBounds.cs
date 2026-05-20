// DecompilerFi decompiler from Assembly-CSharp.dll class: ValidBounds
using UnityEngine;

public class ValidBounds : SingletonComponent<ValidBounds>
{
	public Bounds worldBounds;

	private void OnEnable()
	{
		base.gameObject.SetHierarchyGroup("Server");
	}

	public static bool Test(Vector3 vPos)
	{
		if (!SingletonComponent<ValidBounds>.Instance)
		{
			return true;
		}
		return SingletonComponent<ValidBounds>.Instance.IsInside(ref vPos);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireCube(worldBounds.center, worldBounds.size);
	}

	internal bool IsInside(ref Vector3 vPos)
	{
		return worldBounds.Contains(vPos);
	}
}
