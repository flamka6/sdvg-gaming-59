// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewmodelSway
using UnityEngine;

public class ViewmodelSway : MonoBehaviour
{
	public float positionalSwaySpeed = 1f;

	public float positionalSwayAmount = 1f;

	internal Vector3 lastPosition = Vector3.zero;

	internal Vector3 smoothedVelocity = Vector3.zero;

	public float rotationSwaySpeed = 1f;

	public float rotationSwayAmount = 1f;

	internal Vector3 lastRotation = Vector3.zero;

	internal Vector3 smoothedRotation = Vector3.zero;

	public void Apply(Transform viewmodelTransform, bool aiming)
	{
		ApplyPositionalSway(viewmodelTransform, aiming);
		ApplyRotationSway(viewmodelTransform, aiming);
	}

	private void ApplyPositionalSway(Transform viewmodelTransform, bool aiming)
	{
		if (lastPosition == Vector3.zero)
		{
			lastPosition = viewmodelTransform.position;
		}
		smoothedVelocity += viewmodelTransform.worldToLocalMatrix.MultiplyVector(lastPosition - viewmodelTransform.position);
		lastPosition = viewmodelTransform.position;
		smoothedVelocity = Vector3.Lerp(smoothedVelocity, Vector3.zero, Time.deltaTime * 4f * positionalSwaySpeed);
		viewmodelTransform.position += viewmodelTransform.localToWorldMatrix.MultiplyVector(smoothedVelocity * 0.01f * positionalSwayAmount * ((!aiming) ? 1f : 0.15f));
	}

	private void ApplyRotationSway(Transform viewmodelTransform, bool aiming)
	{
		if (lastRotation == Vector3.zero)
		{
			lastRotation = viewmodelTransform.forward;
		}
		smoothedRotation += viewmodelTransform.worldToLocalMatrix.MultiplyVector(lastRotation - viewmodelTransform.forward);
		lastRotation = viewmodelTransform.forward;
		smoothedRotation = Vector3.Lerp(smoothedRotation, Vector3.zero, Time.deltaTime * 10f * rotationSwaySpeed);
		Vector3 forward = viewmodelTransform.forward + viewmodelTransform.localToWorldMatrix.MultiplyVector(smoothedRotation * 0.5f * rotationSwayAmount * ((!aiming) ? 1f : 0.15f));
		Vector3 up = viewmodelTransform.up;
		viewmodelTransform.rotation = Quaternion.LookRotation(forward, up);
	}
}
