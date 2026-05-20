// DecompilerFi decompiler from Assembly-CSharp.dll class: CameraTool
using Steamworks;
using UnityEngine;

public class CameraTool : HeldEntity
{
	public GameObjectRef screenshotEffect;

	public float cameraFOV;

	public float focalDistance;

	internal float focalDistanceSmooth;

	public override void EditViewAngles()
	{
		if (base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_SECONDARY))
		{
			cameraFOV += base.ownerPlayer.input.viewDelta.y * -0.3f;
			cameraFOV = Mathf.Clamp(cameraFOV, -30f, 10f);
			base.ownerPlayer.input.viewDelta = Vector2.zero;
		}
	}

	public override void Frame()
	{
		base.Frame();
		if (!base.ownerPlayer.input.state.IsDown(BUTTON.FIRE_THIRD))
		{
			focalDistance = Mathf.SmoothDamp(focalDistance, MainCamera.Distance(BasePlayer.LocalPlayer.lookingAtPoint), ref focalDistanceSmooth, 0.2f);
		}
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			SteamScreenshots.TriggerScreenshot();
		}
	}

	public override void ModifyCamera()
	{
		MainCamera.mainCamera.fieldOfView += cameraFOV;
		MainCamera.depthOfField.wants = true;
		MainCamera.depthOfField.focalDistance = focalDistance;
		MainCamera.depthOfField.focalSize = 0.05f;
	}
}
