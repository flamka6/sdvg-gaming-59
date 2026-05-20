// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewmodelBob
using UnityEngine;

public class ViewmodelBob : MonoBehaviour
{
	public struct BobSettings
	{
		public float bobSpeed;

		public float bobAmount;

		public float offsetLateral;

		public float bobRotate;

		public float effectAmount;
	}

	internal float bobSpeedWalk = 9f;

	internal float bobSpeedRun = 13f;

	internal float bobAmountWalk = 0.01f;

	internal float bobAmountRun = 0.02f;

	internal float leftOffsetRun = 0.04f;

	internal float bobAmountRotateYaw = 3f;

	internal float bobAmountRotateRoll = 4f;

	internal Vector3 lastPosition = Vector3.zero;

	internal Vector3 velocity = Vector3.zero;

	internal Vector3 bobOffset = Vector3.zero;

	internal float bobRotateYaw;

	internal float bobRotateRoll;

	internal float bobCycle;

	internal BobSettings smoothedBob = default(BobSettings);

	private void Start()
	{
	}

	private bool ShouldLower(BasePlayer player)
	{
		return !player.CanAttack();
	}

	private BobSettings WorkoutBobSettings(Vector3 vPosition, float fov, bool isRunning, bool OnGround, bool isAiming)
	{
		if (lastPosition == Vector3.zero)
		{
			lastPosition = vPosition;
		}
		velocity = Vector3.Lerp(velocity, lastPosition - vPosition, 0.9f);
		lastPosition = vPosition;
		BobSettings result = default(BobSettings);
		result.effectAmount = Mathf.InverseLerp(30f, 70f, fov);
		result.offsetLateral = 0f;
		if (!OnGround)
		{
			result.bobSpeed = bobSpeedWalk;
			result.bobAmount = bobAmountWalk;
			result.bobRotate = 1f;
			result.effectAmount = 0f;
			return result;
		}
		if (velocity.magnitude <= 0.01f)
		{
			result.bobSpeed = bobSpeedWalk;
			result.bobAmount = bobAmountWalk;
			result.bobRotate = 1f;
			result.effectAmount = 0f;
			return result;
		}
		if (isRunning)
		{
			result.bobSpeed = bobSpeedRun;
			result.bobAmount = bobAmountRun;
			result.offsetLateral = leftOffsetRun;
			result.bobRotate = 1.25f;
			return result;
		}
		if (isAiming)
		{
			result.bobSpeed = bobSpeedWalk;
			result.bobAmount = bobAmountWalk;
			result.bobRotate = 1f;
			result.effectAmount = 0.1f;
			return result;
		}
		result.bobSpeed = bobSpeedWalk;
		result.bobAmount = bobAmountWalk;
		result.bobRotate = 1f;
		return result;
	}

	public void Apply(BaseViewModel viewModel, float fov)
	{
		if (base.enabled)
		{
			Transform transform = viewModel.transform;
			bool isAiming = (bool)viewModel.ironSights && viewModel.ironSights.Enabled;
			bool isRunning = false;
			bool onGround = true;
			BasePlayer localPlayer = BasePlayer.LocalPlayer;
			if (localPlayer != null)
			{
				isRunning = localPlayer.IsRunning();
				onGround = localPlayer.IsOnGround();
			}
			BobSettings bobSettings = WorkoutBobSettings(transform.position, fov, isRunning, onGround, isAiming);
			float num = 5f;
			smoothedBob.bobAmount = Mathf.Lerp(smoothedBob.bobAmount, bobSettings.bobAmount, Time.deltaTime * num);
			smoothedBob.bobRotate = Mathf.Lerp(smoothedBob.bobRotate, bobSettings.bobRotate, Time.deltaTime * num);
			smoothedBob.bobSpeed = Mathf.Lerp(smoothedBob.bobSpeed, bobSettings.bobSpeed, Time.deltaTime * num);
			smoothedBob.effectAmount = Mathf.Lerp(smoothedBob.effectAmount, bobSettings.effectAmount, Time.deltaTime * num);
			smoothedBob.offsetLateral = Mathf.Lerp(smoothedBob.offsetLateral, bobSettings.offsetLateral, Time.deltaTime * num);
			bobCycle += Time.deltaTime * smoothedBob.bobSpeed;
			ApplySettings(smoothedBob, transform);
		}
	}

	private void ApplySettings(BobSettings settings, Transform viewmodelTransform)
	{
		float num = Mathf.Sin(bobCycle * 2f) * settings.bobAmount;
		float d = num * 1.2f;
		float num2 = Mathf.Sin(bobCycle + 0.5f) * settings.bobAmount * 4f;
		num2 -= settings.offsetLateral;
		Vector3 to = base.transform.up * num + base.transform.right * num2 + base.transform.forward * d;
		bobOffset = Vector3.Lerp(bobOffset, to, Time.deltaTime * 3f);
		viewmodelTransform.position += bobOffset * settings.effectAmount;
		float num3 = Mathf.Sin(bobCycle + 0.5f) * bobAmountRotateYaw;
		bobRotateYaw = Mathf.Lerp(bobRotateYaw, num3 * settings.bobRotate, Time.deltaTime * 8f);
		viewmodelTransform.RotateAround(base.transform.position, base.transform.up, bobRotateYaw * settings.effectAmount);
		float num4 = Mathf.Sin(bobCycle + 0.6f) * bobAmountRotateRoll;
		bobRotateRoll = Mathf.Lerp(bobRotateRoll, num4 * settings.bobRotate, Time.deltaTime * 8f);
		viewmodelTransform.RotateAround(base.transform.position, base.transform.forward, bobRotateRoll * settings.effectAmount);
	}
}
