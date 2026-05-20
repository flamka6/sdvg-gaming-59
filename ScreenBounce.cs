// DecompilerFi decompiler from Assembly-CSharp.dll class: ScreenBounce
using UnityEngine;

public class ScreenBounce : BaseScreenShake
{
	public AnimationCurve bounceScale;

	public AnimationCurve bounceSpeed;

	public AnimationCurve bounceViewmodel;

	private float bounceTime;

	private Vector3 bounceVelocity = Vector3.zero;

	private void Start()
	{
		bounceTime = Random.Range(0f, 1000f);
	}

	public override void Run(float delta, Camera cam, BaseViewModel viewmodel)
	{
		bounceTime += Time.deltaTime * bounceSpeed.Evaluate(delta);
		float num = bounceScale.Evaluate(delta) * 0.1f;
		bounceVelocity.x = Mathf.Sin(bounceTime * 20f) * num;
		bounceVelocity.y = Mathf.Cos(bounceTime * 25f) * num;
		bounceVelocity.z = 0f;
		Vector3 zero = Vector3.zero;
		zero += bounceVelocity.x * cam.transform.right;
		zero += bounceVelocity.y * cam.transform.up;
		cam.transform.position += zero;
		if ((bool)viewmodel)
		{
			viewmodel.transform.position += zero * -1f * bounceViewmodel.Evaluate(delta);
		}
	}
}
