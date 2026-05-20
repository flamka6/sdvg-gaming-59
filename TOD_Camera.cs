// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_Camera
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[AddComponentMenu("Time of Day/Camera Main Script")]
public class TOD_Camera : MonoBehaviour
{
	public TOD_Sky sky;

	public bool DomePosToCamera = true;

	public Vector3 DomePosOffset = Vector3.zero;

	public bool DomeScaleToFarClip = true;

	public float DomeScaleFactor = 0.95f;

	private Camera cameraComponent;

	private Transform cameraTransform;

	public bool HDR => (bool)cameraComponent && cameraComponent.allowHDR;

	protected void OnValidate()
	{
		DomeScaleFactor = Mathf.Clamp(DomeScaleFactor, 0.01f, 1f);
	}

	protected void OnEnable()
	{
		cameraComponent = GetComponent<Camera>();
		cameraTransform = GetComponent<Transform>();
		if (!sky)
		{
			sky = (UnityEngine.Object.FindObjectOfType(typeof(TOD_Sky)) as TOD_Sky);
		}
	}

	protected void Update()
	{
		if ((bool)sky && sky.Initialized)
		{
			sky.Components.Camera = this;
			if (cameraComponent.clearFlags != CameraClearFlags.Color)
			{
				cameraComponent.clearFlags = CameraClearFlags.Color;
			}
			if (cameraComponent.backgroundColor != Color.clear)
			{
				cameraComponent.backgroundColor = Color.clear;
			}
			RenderSettings.skybox = sky.Resources.SkyboxMaterial;
		}
	}

	protected void OnPreCull()
	{
		if ((bool)sky && sky.Initialized)
		{
			if (DomeScaleToFarClip)
			{
				DoDomeScaleToFarClip();
			}
			if (DomePosToCamera)
			{
				DoDomePosToCamera();
			}
		}
	}

	public void DoDomeScaleToFarClip()
	{
		float num = DomeScaleFactor * cameraComponent.farClipPlane;
		Vector3 localScale = new Vector3(num, num, num);
		sky.Components.DomeTransform.localScale = localScale;
	}

	public void DoDomePosToCamera()
	{
		Vector3 position = cameraTransform.position + cameraTransform.rotation * DomePosOffset;
		sky.Components.DomeTransform.position = position;
	}
}
