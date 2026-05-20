// DecompilerFi decompiler from Assembly-CSharp.dll class: Socket_Free
using UnityEngine;

public class Socket_Free : Socket_Base
{
	public Vector3 idealPlacementNormal = Vector3.up;

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 1f);
		GizmosUtil.DrawWireCircleZ(Vector3.forward * 0f, 0.2f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", allowScaling: false);
	}

	public override bool TestTarget(Construction.Target target)
	{
		return target.onTerrain;
	}

	public override Construction.Placement DoPlacement(Construction.Target target)
	{
		Vector3 normalized = (target.position - target.ray.origin).normalized;
		float t = Mathf.Abs(Vector3.Dot(normalized, target.normal));
		normalized = Vector3.Lerp(normalized, idealPlacementNormal, t);
		Quaternion rotation = Quaternion.LookRotation(target.normal, normalized) * Quaternion.Inverse(base.rotation);
		Vector3 position = target.position;
		position -= rotation * base.position;
		Construction.Placement placement = new Construction.Placement();
		placement.rotation = rotation;
		placement.position = position;
		return placement;
	}
}
