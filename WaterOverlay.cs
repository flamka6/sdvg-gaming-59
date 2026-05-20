// DecompilerFi decompiler from Assembly-CSharp.dll class: WaterOverlay
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class WaterOverlay : MonoBehaviour
{
	private Camera cam;

	protected void Awake()
	{
		cam = GetComponent<Camera>();
	}

	protected void Update()
	{
		bool flag = WaterLevel.Test(base.transform.position);
		if (cam.enabled != flag)
		{
			cam.enabled = flag;
		}
	}
}
