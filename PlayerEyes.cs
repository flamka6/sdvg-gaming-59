// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerEyes
using System;
using UnityEngine;

public class PlayerEyes : MonoBehaviour
{
	protected BasePlayer Owner;

	public Transform source;

	public Vector3 duckOffset;

	public Vector3 thirdPersonOffset = new Vector3(0f, 0.5f, 2f);

	public Vector3 deathCameraOffset = new Vector3(0f, 0f, 1.5f);

	public Vector3 thirdPersonSleepingOffset = new Vector3(0.43f, 1.25f, 0.7f);

	[NonSerialized]
	public Vector3 position;

	[NonSerialized]
	public Quaternion rotation;

	[NonSerialized]
	public Quaternion rotationLook;

	internal Vector3 viewOffset = Vector3.zero;

	internal float rotateVar;

	public bool canUpdateViewAngles
	{
		get
		{
			if (Owner.IsSpectating())
			{
				return true;
			}
			if (Owner.IsDead())
			{
				return false;
			}
			if (Owner.IsSleeping())
			{
				return false;
			}
			return true;
		}
	}

	private void Awake()
	{
		Owner = GetComponent<BasePlayer>();
	}

	private void OnDisable()
	{
		Owner = null;
	}

	public Vector3 EyeOffset()
	{
		return position - Owner.transform.position;
	}

	public void FrameUpdate(Camera cam, bool ducked)
	{
		position = source.position;
		if (canUpdateViewAngles)
		{
			rotation = Owner.input.ClientAngles();
		}
		Vector3 zero = Vector3.zero;
		if (ducked)
		{
			zero = duckOffset;
		}
		viewOffset = Vector3.Lerp(viewOffset, zero, Time.deltaTime * 10f);
		position += viewOffset;
		UpdateCamera(cam);
	}

	private void DeathCamera(Camera cam)
	{
		if (!(cam == null))
		{
			cam.fieldOfView = Mathf.Clamp(graphics.fov, 60f, 90f);
			cam.transform.position = Vector3.Lerp(cam.transform.position, position - rotation * deathCameraOffset, 0.33f);
			cam.transform.rotation = rotation;
		}
	}

	private void UpdateCamera(Camera cam)
	{
		if (!(cam == null))
		{
			cam.fieldOfView = Mathf.Clamp(graphics.fov, 60f, 90f);
			float to = 0f;
			if (Owner.input.state.IsDown(BUTTON.LOOK_ALT))
			{
				to = 140f;
			}
			rotateVar = Mathf.Lerp(rotateVar, to, Time.smoothDeltaTime * 20f);
			switch (Owner.currentViewMode)
			{
			case BasePlayer.CameraMode.FirstPerson:
				DoFirstPersonCamera(cam);
				break;
			case BasePlayer.CameraMode.Eyes:
				DoInEyeCamera(cam);
				break;
			case BasePlayer.CameraMode.ThirdPerson:
				DoThirdPersonCamera(cam);
				break;
			}
		}
	}

	private void DoFirstPersonCamera(Camera cam)
	{
		Quaternion lhs = rotation;
		if (rotateVar > 0f)
		{
			lhs *= Quaternion.Euler(0f, rotateVar, 0f);
		}
		cam.transform.position = position;
		cam.transform.rotation = lhs;
		rotationLook = lhs;
		ApplyCameraMoves(cam);
		MainCamera component = cam.GetComponent<MainCamera>();
		if ((bool)component)
		{
			LocalPlayer.ModifyCamera();
		}
	}

	private void DoInEyeCamera(Camera cam)
	{
		Transform eyeTransform = Owner.GetEyeTransform();
		if ((bool)eyeTransform)
		{
			cam.transform.position = eyeTransform.position;
			cam.transform.rotation = eyeTransform.rotation;
			rotationLook = eyeTransform.rotation;
		}
		else
		{
			DoFirstPersonCamera(cam);
		}
	}

	private void DoThirdPersonCamera(Camera cam)
	{
		if (Owner.IsSleeping())
		{
			cam.transform.position = position - rotation * thirdPersonSleepingOffset;
			cam.transform.rotation = rotation;
			rotationLook = Owner.transform.rotation;
			return;
		}
		cam.transform.position = position - rotation * thirdPersonOffset;
		cam.transform.rotation = rotation;
		float to = 0f;
		if (Owner.input.state.IsDown(BUTTON.LOOK_ALT))
		{
			to = 140f;
		}
		rotateVar = Mathf.Lerp(rotateVar, to, Time.smoothDeltaTime * 5f);
		rotationLook = rotation;
		if (rotateVar > 0f)
		{
			rotationLook *= Quaternion.Euler(0f, rotateVar, 0f);
		}
	}

	private void ApplyCameraMoves(Camera cam)
	{
		BaseScreenShake.Apply(cam, BaseViewModel.ActiveModel);
	}

	public Ray Ray()
	{
		return new Ray(position, Forward());
	}

	public Vector3 Forward()
	{
		return rotation * Vector3.forward;
	}

	public Vector3 Right()
	{
		return rotation * Vector3.right;
	}

	public Vector3 Up()
	{
		return rotation * Vector3.up;
	}
}
