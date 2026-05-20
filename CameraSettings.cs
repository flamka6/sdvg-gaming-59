// DecompilerFi decompiler from Assembly-CSharp.dll class: CameraSettings
using UnityEngine;

public class CameraSettings : MonoBehaviour
{
	private Camera cam;

	private void OnEnable()
	{
		cam = GetComponent<Camera>();
	}

	private void Update()
	{
		cam.farClipPlane = Mathf.Clamp(graphics.drawdistance, 500f, 2500f);
	}
}
