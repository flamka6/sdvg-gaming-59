// DecompilerFi decompiler from Assembly-CSharp.dll class: SocketMod_AreaCheck
using UnityEngine;

public class SocketMod_AreaCheck : SocketMod
{
	public bool wantsInside = true;

	public LayerMask layerMask;

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		bool flag = true;
		if (!wantsInside)
		{
			flag = !flag;
		}
		Gizmos.color = ((!flag) ? Color.red : Color.green);
		Gizmos.DrawSphere(Vector3.zero, 0.1f);
	}

	public static bool IsInArea(Vector3 vPoint, LayerMask layerMask)
	{
		Collider[] array = Physics.OverlapSphere(vPoint, 0.05f, layerMask.value);
		if (array == null || array.Length == 0)
		{
			return false;
		}
		return true;
	}

	public override bool DoCheck(Construction.Placement place)
	{
		Vector3 vector = place.position + place.rotation * worldPosition;
		if (IsInArea(vector, layerMask) == wantsInside)
		{
			return true;
		}
		Construction.lastPlacementError = "Failed Check: IsInArea";
		if (UnityEngine.Input.GetKey(KeyCode.KeypadDivide))
		{
			DDraw.Sphere(vector, 0.1f, Color.red, 0.1f);
			DDraw.Text(Construction.lastPlacementError, vector, Color.white, 0.1f);
		}
		return false;
	}
}
