// DecompilerFi decompiler from Assembly-CSharp.dll class: ScreenRotate
using UnityEngine;

public class ScreenRotate : BaseScreenShake
{
	public AnimationCurve Pitch;

	public AnimationCurve Yaw;

	public AnimationCurve Roll;

	public AnimationCurve ViewmodelEffect;

	public override void Run(float delta, Camera cam, BaseViewModel viewmodel)
	{
		Vector3 zero = Vector3.zero;
		zero.x = Pitch.Evaluate(delta);
		zero.y = Yaw.Evaluate(delta);
		zero.z = Roll.Evaluate(delta);
		cam.transform.rotation *= Quaternion.Euler(zero);
		if (viewmodel != null)
		{
			viewmodel.transform.rotation *= Quaternion.Euler(zero * -1f * (1f - ViewmodelEffect.Evaluate(delta)));
		}
	}
}
