// DecompilerFi decompiler from Assembly-CSharp.dll class: IronSights
using UnityEngine;

public class IronSights : MonoBehaviour
{
	public bool Enabled;

	public float fieldOfViewOffset = -20f;

	public Vector3 positionOffset;

	public Vector3 rotationOffset;

	public float introSpeed = 1f;

	public AnimationCurve introCurve = new AnimationCurve();

	public float outroSpeed = 1f;

	public AnimationCurve outroCurve = new AnimationCurve();

	private float delta;

	private float realDelta;

	internal Animator animator;

	internal int param_ironsightstrength = Animator.StringToHash("ironsightstrength");

	internal int param_ironsightsEnabled = Animator.StringToHash("ironsightsEnabled");

	public void OnEnable()
	{
		animator = GetComponentInChildren<Animator>();
	}

	public void Update()
	{
		if (Enabled)
		{
			realDelta = Mathf.MoveTowards(realDelta, 1f, Time.deltaTime * introSpeed);
			delta = introCurve.Evaluate(realDelta);
			animator.SetFloat(param_ironsightsEnabled, 1f, 0.1f, Time.smoothDeltaTime);
		}
		else
		{
			realDelta = Mathf.MoveTowards(realDelta, 0f, Time.deltaTime * outroSpeed);
			delta = outroCurve.Evaluate(realDelta);
			animator.SetFloat(param_ironsightsEnabled, 0f, 0.15f, Time.smoothDeltaTime);
		}
		if ((bool)animator)
		{
			delta *= animator.GetFloat(param_ironsightstrength);
		}
	}

	public float GetFOVOffset(float fFOV)
	{
		return Mathf.Lerp(fFOV, 75f + fieldOfViewOffset, delta);
	}

	public Vector3 GetEyeOffset()
	{
		return positionOffset * 0.01f * delta;
	}

	public Quaternion GetEyeRotation()
	{
		return Quaternion.Euler(rotationOffset * delta);
	}
}
