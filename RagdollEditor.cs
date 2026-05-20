// DecompilerFi decompiler from Assembly-CSharp.dll class: RagdollEditor
using UnityEngine;

public class RagdollEditor : SingletonComponent<RagdollEditor>
{
	private Vector3 view = default(Vector3);

	private Rigidbody grabbedRigid;

	private Vector3 grabPos;

	private Vector3 grabOffset;

	private void OnGUI()
	{
		GUI.Box(new Rect((float)Screen.width * 0.5f - 2f, (float)Screen.height * 0.5f - 2f, 4f, 4f), string.Empty);
	}

	protected override void Awake()
	{
		base.Awake();
	}

	private void Update()
	{
		Camera.main.fieldOfView = 75f;
		if (Input.GetButton("FIRE_SECONDARY"))
		{
			view.y += UnityEngine.Input.GetAxis("Mouse X") * 3f;
			view.x -= UnityEngine.Input.GetAxis("Mouse Y") * 3f;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		Camera.main.transform.rotation = Quaternion.Euler(view);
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
		Camera.main.transform.position += base.transform.rotation * vector * 0.05f;
		if (Input.GetButtonDown("FIRE_PRIMARY"))
		{
			StartGrab();
		}
		if (Input.GetButtonUp("FIRE_PRIMARY"))
		{
			StopGrab();
		}
	}

	private void FixedUpdate()
	{
		if (Input.GetButton("FIRE_PRIMARY"))
		{
			UpdateGrab();
		}
	}

	private void StartGrab()
	{
		if (Physics.Raycast(base.transform.position, base.transform.forward, out RaycastHit hitInfo, 100f))
		{
			grabbedRigid = hitInfo.collider.GetComponent<Rigidbody>();
			if (!(grabbedRigid == null))
			{
				grabPos = grabbedRigid.transform.worldToLocalMatrix.MultiplyPoint(hitInfo.point);
				grabOffset = base.transform.worldToLocalMatrix.MultiplyPoint(hitInfo.point);
			}
		}
	}

	private void UpdateGrab()
	{
		if (!(grabbedRigid == null))
		{
			Vector3 a = base.transform.TransformPoint(grabOffset);
			Vector3 vector = grabbedRigid.transform.TransformPoint(grabPos);
			Vector3 vector2 = a - vector;
			grabbedRigid.AddForceAtPosition(vector2 * 100f, vector, ForceMode.Acceleration);
			DDraw.Line(vector, vector + vector2, Color.green, 0.01f);
		}
	}

	private void StopGrab()
	{
		grabbedRigid = null;
	}
}
