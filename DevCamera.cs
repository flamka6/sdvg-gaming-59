// DecompilerFi decompiler from Assembly-CSharp.dll class: DevCamera
using UnityEngine;

public class DevCamera : MonoBehaviour
{
	public float movementScale = 1f;

	private Vector3 view = default(Vector3);

	private Vector3 velocity = default(Vector3);

	private float zoom = 0.5f;

	private void Start()
	{
		base.transform.position = Camera.main.transform.position;
		view = Camera.main.transform.rotation.eulerAngles;
	}

	private void Update()
	{
		if (Input.GetButton("FIRE_SECONDARY"))
		{
			DoFreeMovement();
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	private void DoFreeMovement()
	{
		if (Input.GetButton("FIRE_PRIMARY"))
		{
			zoom = Mathf.Clamp(zoom + UnityEngine.Input.GetAxis("Mouse Y") * -0.033f, 0.01f, 1f);
		}
		else if (Input.GetButton("DUCK"))
		{
			view.z += UnityEngine.Input.GetAxis("Mouse X") * 1.5f;
		}
		else
		{
			view.y += UnityEngine.Input.GetAxis("Mouse X") * 3f * zoom;
			view.x -= UnityEngine.Input.GetAxis("Mouse Y") * 3f * zoom;
		}
		base.transform.rotation = Quaternion.Euler(view);
		Vector3 vector = Vector3.zero;
		if (Input.GetButton("FORWARD"))
		{
			vector += Vector3.forward;
		}
		if (Input.GetButton("BACKWARD"))
		{
			vector += Vector3.back;
		}
		if (Input.GetButton("LEFT"))
		{
			vector += Vector3.left;
		}
		if (Input.GetButton("RIGHT"))
		{
			vector += Vector3.right;
		}
		vector.Normalize();
		if (Input.GetButton("SPRINT"))
		{
			vector *= 3f;
		}
		velocity += base.transform.rotation * vector * 0.05f;
		velocity = Vector3.Lerp(velocity, Vector3.zero, 0.2f);
		base.transform.position += velocity * movementScale;
		Camera.main.transform.position = base.transform.position;
		Camera.main.transform.rotation = base.transform.rotation;
		Camera.main.fieldOfView = Mathf.Lerp(1f, 120f, zoom);
	}
}
