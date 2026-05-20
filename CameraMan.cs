// DecompilerFi decompiler from Assembly-CSharp.dll class: CameraMan
using System.Linq;
using UnityEngine;

public class CameraMan : SingletonComponent<CameraMan>
{
	private float startFOV;

	private GameObject Menu;

	private Vector3 view = default(Vector3);

	private Vector3 velocity = default(Vector3);

	private float zoom = 0.5f;

	private int playerJumpOffset = 50000;

	private void Start()
	{
		base.transform.position = Camera.main.transform.position;
		base.transform.rotation = Camera.main.transform.rotation;
	}

	private void OnEnable()
	{
		BasePlayer.LocalPlayer.Frozen = true;
		startFOV = Camera.main.fieldOfView;
		view.z = 0f;
		if (!Menu)
		{
			Menu = GameObject.Find("HTML Camera");
		}
		if ((bool)Menu)
		{
			Camera component = Menu.GetComponent<Camera>();
			if ((bool)component)
			{
				component.enabled = false;
			}
		}
		base.transform.position = Camera.main.transform.position;
		base.transform.rotation = Camera.main.transform.rotation;
	}

	private void OnDisable()
	{
		if ((bool)BasePlayer.LocalPlayer)
		{
			BasePlayer.LocalPlayer.Frozen = false;
		}
		if ((bool)Camera.main)
		{
			Camera.main.fieldOfView = startFOV;
		}
		if ((bool)Menu)
		{
			Camera component = Menu.GetComponent<Camera>();
			if ((bool)component)
			{
				component.enabled = true;
			}
		}
	}

	private void Update()
	{
		if (!(Camera.main == null))
		{
			if (Input.GetButtonDown("JUMP"))
			{
				playerJumpOffset++;
				SwitchToPlayer();
			}
			if (Input.GetButtonDown("DUCK"))
			{
				playerJumpOffset--;
				SwitchToPlayer();
			}
			DoControls();
		}
	}

	private void SwitchToPlayer()
	{
		BasePlayer[] source = Object.FindObjectsOfType<BasePlayer>();
		source = (from x in source
			where !x.IsSleeping()
			select x).ToArray();
		if (source.Length != 0)
		{
			BasePlayer basePlayer = source[playerJumpOffset % source.Length];
			base.transform.position = basePlayer.transform.position + Vector3.up * 2f + basePlayer.transform.forward * 3f;
			base.transform.LookAt(basePlayer.transform.position + Vector3.up * 1.5f);
			view = base.transform.rotation.eulerAngles;
			DDraw.ScreenText("Viewing: " + basePlayer.displayName, 0, 0, Color.white, 3f);
		}
	}

	private void DoControls()
	{
		if (Input.GetButton("FIRE_SECONDARY"))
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
		base.transform.position += velocity;
		Camera.main.transform.position = base.transform.position;
		Camera.main.transform.rotation = base.transform.rotation;
		Camera.main.fieldOfView = Mathf.Lerp(1f, 120f, zoom);
	}
}
