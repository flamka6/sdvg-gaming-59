// DecompilerFi decompiler from Assembly-CSharp.dll class: ScreenFov
using UnityEngine;

public class ScreenFov : BaseScreenShake
{
	public AnimationCurve FovAdjustment;

	public override void Run(float delta, Camera cam, BaseViewModel viewmodel)
	{
		cam.fieldOfView += FovAdjustment.Evaluate(delta);
	}
}
