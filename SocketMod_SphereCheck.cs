// DecompilerFi decompiler from Assembly-CSharp.dll class: SocketMod_SphereCheck
using UnityEngine;

public class SocketMod_SphereCheck : SocketMod
{
	public float sphereRadius = 1f;

	public LayerMask layerMask;

	public bool wantsCollide;

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(1f, 0f, 0f, 0.7f);
		Gizmos.DrawSphere(Vector3.zero, sphereRadius);
	}

	public override bool DoCheck(Construction.Placement place)
	{
		Vector3 vector = place.position + place.rotation * worldPosition;
		if (wantsCollide == Physics.CheckSphere(vector, sphereRadius, layerMask.value))
		{
			return true;
		}
		Construction.lastPlacementError = "Failed Check: Sphere Test";
		if (UnityEngine.Input.GetKeyDown(KeyCode.KeypadDivide))
		{
			UnityEngine.Debug.Log("Sphere Radius: " + sphereRadius);
			DDraw.Sphere(vector, sphereRadius, Color.red, 20f);
			DDraw.Text(hierachyName, vector, Color.white, 20f);
			Collider[] array = Physics.OverlapSphere(vector, sphereRadius, layerMask.value);
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				DDraw.Line(vector, collider.transform.position, Color.green, 20f);
				DDraw.Text(collider.name, collider.transform.position, Color.white, 20f);
			}
		}
		return false;
	}
}
