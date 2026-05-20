// DecompilerFi decompiler from Assembly-CSharp.dll class: Socket_Specific
using UnityEngine;

public class Socket_Specific : Socket_Base
{
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.2f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", allowScaling: false);
	}

	public override bool TestTarget(Construction.Target target)
	{
		if (!base.TestTarget(target))
		{
			return false;
		}
		Socket_Specific_Female socket_Specific_Female = target.socket as Socket_Specific_Female;
		if (socket_Specific_Female == null)
		{
			return false;
		}
		return socket_Specific_Female.CanAccept(this);
	}

	public override Construction.Placement DoPlacement(Construction.Target target)
	{
		Quaternion rhs = target.socket.rotation;
		if (target.socket.male && target.socket.female)
		{
			rhs = target.socket.rotation * Quaternion.Euler(180f, 0f, 180f);
		}
		Vector3 a = target.construction.transform.localToWorldMatrix.MultiplyPoint3x4(target.socket.position);
		Quaternion lhs = target.construction.transform.rotation * rhs;
		Construction.Placement placement = new Construction.Placement();
		Quaternion rotation = lhs * Quaternion.Inverse(base.rotation);
		Vector3 b = rotation * position;
		placement.position = a - b;
		placement.rotation = rotation;
		return placement;
	}
}
