// DecompilerFi decompiler from Assembly-CSharp.dll class: SocketMod_TerrainCheck
using UnityEngine;

public class SocketMod_TerrainCheck : SocketMod
{
	public bool wantsInTerrain = true;

	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		bool flag = IsInTerrain(base.transform.position);
		if (!wantsInTerrain)
		{
			flag = !flag;
		}
		Gizmos.color = ((!flag) ? Color.red : Color.green);
		Gizmos.DrawSphere(Vector3.zero, 0.1f);
	}

	public static bool IsInTerrain(Vector3 vPoint)
	{
		Terrain[] activeTerrains = Terrain.activeTerrains;
		foreach (Terrain terrain in activeTerrains)
		{
			float num = terrain.SampleHeight(vPoint);
			Vector3 position = terrain.transform.position;
			float num2 = num + position.y;
			if (num2 > vPoint.y)
			{
				return true;
			}
		}
		if (Physics.Raycast(new Ray(vPoint + Vector3.up * 3f, Vector3.down), 3f, LayerMask.GetMask("World")))
		{
			return true;
		}
		return false;
	}

	public override bool DoCheck(Construction.Placement place)
	{
		Vector3 vector = place.position + place.rotation * worldPosition;
		if (IsInTerrain(vector) == wantsInTerrain)
		{
			return true;
		}
		Construction.lastPlacementError = fullName + ": not in terrain";
		if (UnityEngine.Input.GetKeyDown(KeyCode.KeypadDivide))
		{
			DDraw.Sphere(vector, 0.1f, Color.red, 20f);
			DDraw.Text(Construction.lastPlacementError, vector, Color.white, 20f);
		}
		return false;
	}
}
