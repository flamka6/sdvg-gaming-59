// DecompilerFi decompiler from Assembly-CSharp.dll class: DynamicZNear
using UnityEngine;

public class DynamicZNear : MonoBehaviour
{
	public float minimum = 0.05f;

	public float maximum = 1f;

	private Camera cam;

	protected void Awake()
	{
		cam = GetComponent<Camera>();
	}

	protected void LateUpdate()
	{
		float num = WorkoutZNear();
		if (cam.nearClipPlane != num)
		{
			if (cam.nearClipPlane > num)
			{
				cam.nearClipPlane = num;
			}
			else
			{
				cam.nearClipPlane = Mathf.MoveTowards(cam.nearClipPlane, num, Time.deltaTime * 0.1f);
			}
		}
	}

	private float WorkoutZNear()
	{
		if ((bool)BaseViewModel.ActiveModel && !BaseViewModel.HideViewmodel)
		{
			return minimum;
		}
		float max = maximum;
		max = Mathf.Clamp(ScreenTest(0f, 0f), minimum, max);
		max = Mathf.Clamp(ScreenTest(1f, 0f), minimum, max);
		max = Mathf.Clamp(ScreenTest(1f, 1f), minimum, max);
		max = Mathf.Clamp(ScreenTest(0f, 1f), minimum, max);
		return Mathf.Clamp(ScreenTest(0.5f, 0.5f), minimum, max);
	}

	private float ScreenTest(float x, float y)
	{
		float maxDistance = maximum * 2f;
		Ray ray = cam.ScreenPointToRay(new Vector3((float)Screen.width * x, (float)Screen.height * y));
		ray.origin = base.transform.position;
		if (!Physics.SphereCast(ray, 0.1f, out RaycastHit _, maxDistance))
		{
			return maximum;
		}
		return minimum;
	}
}
