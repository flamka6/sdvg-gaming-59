// DecompilerFi decompiler from Assembly-CSharp.dll class: LocalPositionAnimation
using UnityEngine;

[ExecuteInEditMode]
public class LocalPositionAnimation : MonoBehaviour
{
	public Vector3 centerPosition;

	public float scaleX = 1f;

	public float timeScaleX = 1f;

	public AnimationCurve movementX = new AnimationCurve();

	public float scaleY = 1f;

	public float timeScaleY = 1f;

	public AnimationCurve movementY = new AnimationCurve();

	public float scaleZ = 1f;

	public float timeScaleZ = 1f;

	public AnimationCurve movementZ = new AnimationCurve();

	private void Update()
	{
		float num = Time.time;
		if (!Application.isPlaying)
		{
			num = Time.realtimeSinceStartup;
		}
		float x = movementX.Evaluate(num * timeScaleX % 1f) * scaleX;
		float y = movementY.Evaluate(num * timeScaleY % 1f) * scaleY;
		float z = movementZ.Evaluate(num * timeScaleZ % 1f) * scaleZ;
		base.transform.localPosition = centerPosition + new Vector3(x, y, z);
	}
}
