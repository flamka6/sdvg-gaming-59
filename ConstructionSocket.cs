// DecompilerFi decompiler from Assembly-CSharp.dll class: ConstructionSocket
using UnityEngine;

public class ConstructionSocket : Socket_Base
{
	public enum Type
	{
		Ground,
		Foundation,
		Floor,
		Terrain,
		Doorway,
		Wall,
		Block,
		Support,
		Misc,
		Stairs
	}

	public Type socketType;

	public int rotationDegrees;

	public int rotationOffset;

	public bool restrictPlacementAngle;

	public float faceAngle;

	public float angleAllowed = 150f;

	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.6f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", allowScaling: false);
	}

	private void OnDrawGizmosSelected()
	{
		if (female)
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawWireCube(selectCenter, selectSize);
		}
	}

	public override bool TestTarget(Construction.Target target)
	{
		if (!base.TestTarget(target))
		{
			return false;
		}
		ConstructionSocket constructionSocket = target.socket as ConstructionSocket;
		if (constructionSocket == null)
		{
			return false;
		}
		if (constructionSocket.socketType != socketType)
		{
			return false;
		}
		return true;
	}

	public bool TestRestrictedAngles(Vector3 suggestedPos, Quaternion suggestedAng, Construction.Target target)
	{
		if (restrictPlacementAngle)
		{
			Quaternion lhs = Quaternion.Euler(0f, faceAngle, 0f);
			Quaternion rotation = lhs * suggestedAng;
			Vector3 a = target.ray.direction.XZ3D();
			float num = a.DotDegrees(rotation * Vector3.forward);
			if (num > angleAllowed * 0.5f)
			{
				return false;
			}
			if (num < angleAllowed * -0.5f)
			{
				return false;
			}
		}
		return true;
	}

	public override Construction.Placement DoPlacement(Construction.Target target)
	{
		Vector3 worldPosition = target.GetWorldPosition();
		Quaternion worldRotation = target.GetWorldRotation(female: true);
		if (rotationDegrees > 0)
		{
			Construction.Placement placement = new Construction.Placement();
			for (int i = 0; i < 360; i += rotationDegrees)
			{
				Quaternion rotation = worldRotation * Quaternion.Inverse(base.rotation);
				Vector3 direction = target.ray.direction;
				Vector3 vector = rotation * Vector3.up;
				direction -= Vector3.Dot(direction, vector) * vector;
				direction.Normalize();
				Quaternion quaternion = Quaternion.LookRotation(direction, rotation * Vector3.up);
				if (rotationOffset != 0)
				{
					quaternion *= Quaternion.Euler(0f, rotationOffset, 0f);
				}
				Vector3 eulerAngles = (Quaternion.Inverse(worldRotation) * quaternion).eulerAngles;
				eulerAngles.x = eulerAngles.x.SnapTo(rotationDegrees) + (float)i;
				quaternion = Quaternion.Euler(eulerAngles);
				Vector3 lhs = quaternion * Vector3.up;
				float num = Mathf.Abs(Vector3.Dot(lhs, new Vector3(0f, 0f, -1f)));
				if (!(num < 0.98f))
				{
					quaternion = (placement.rotation = worldRotation * quaternion);
					Vector3 b = placement.rotation * position;
					placement.position = worldPosition - b;
					if (CheckSocketMods(placement))
					{
						return placement;
					}
				}
			}
		}
		Construction.Placement placement2 = new Construction.Placement();
		Quaternion rotation2 = worldRotation * Quaternion.Inverse(base.rotation);
		Vector3 b2 = rotation2 * position;
		placement2.position = worldPosition - b2;
		placement2.rotation = rotation2;
		if (!TestRestrictedAngles(worldPosition, worldRotation, target))
		{
			return null;
		}
		return placement2;
	}
}
