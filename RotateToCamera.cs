// DecompilerFi decompiler from Assembly-CSharp.dll class: RotateToCamera
using UnityEngine;

public class RotateToCamera : MonoBehaviour
{
	public float maxDistance = 30f;

	internal bool isEnabled;

	private void OnEnable()
	{
		InvokeRepeating("DoCheck", 1f, UnityEngine.Random.Range(0.9f, 1.1f));
	}

	private void DoCheck()
	{
		float num = MainCamera.Distance(base.transform.position);
		isEnabled = (num < maxDistance);
	}

	private void LateUpdate()
	{
		if (isEnabled && MainCamera.isValid)
		{
			base.transform.LookAt(MainCamera.mainCamera.transform);
		}
	}
}
