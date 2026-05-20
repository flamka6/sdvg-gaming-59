// DecompilerFi decompiler from Assembly-CSharp.dll class: ObjectRotation
using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
	public Camera cam;

	private void Update()
	{
		if (!Input.GetButton("SPRINT"))
		{
			if (Input.GetButton("FIRE_SECONDARY"))
			{
				float num = 3f;
				Vector3 eulerAngles = base.transform.rotation.eulerAngles;
				int index;
				int index2 = index = 0;
				float num2 = eulerAngles[index];
				num2 = (eulerAngles[0] = (eulerAngles[index2] = num2 + UnityEngine.Input.GetAxis("Mouse Y") * 1f * num));
				int index3 = index = 1;
				num2 = eulerAngles[index];
				num2 = (eulerAngles[1] = (eulerAngles[index3] = num2 + UnityEngine.Input.GetAxis("Mouse X") * num * -1f));
				eulerAngles[2] = 0f;
				base.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
		else if (Input.GetButton("FIRE_SECONDARY"))
		{
			float d = 0.01f;
			Vector3 zero = Vector3.zero;
			zero += Vector3.right * UnityEngine.Input.GetAxis("Mouse X") * 1f * d;
			zero += Vector3.up * UnityEngine.Input.GetAxis("Mouse Y") * 1f * d;
			base.transform.position += cam.transform.rotation * zero;
		}
		float num7 = UnityEngine.Input.GetAxis("Mouse ScrollWheel") * -0.1f;
		cam.fieldOfView = Mathf.Clamp(cam.fieldOfView + num7, 10f, 90f);
	}
}
