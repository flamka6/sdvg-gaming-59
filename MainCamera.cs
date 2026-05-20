// DecompilerFi decompiler from Assembly-CSharp.dll class: MainCamera
using Rust;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class MainCamera : SingletonComponent<MainCamera>
{
	public struct DepthOfFieldSettings
	{
		public bool wants;

		public float focalDistance;

		public float focalSize;
	}

	public static Camera mainCamera;

	[ArrayIndexIsEnumRanged(enumType = typeof(Layer), min = 0f, max = 2500f)]
	public float[] distances = new float[32];

	public DepthOfField dof;

	public static DepthOfFieldSettings depthOfField;

	public static bool isValid => mainCamera != null && mainCamera.enabled;

	public static Vector3 position => mainCamera.transform.position;

	public static Quaternion rotation => mainCamera.transform.rotation;

	protected override void Awake()
	{
		base.Awake();
		mainCamera = GetComponent<Camera>();
	}

	private void OnEnable()
	{
		mainCamera.layerCullDistances = distances;
		mainCamera.layerCullSpherical = true;
	}

	public void CullDistanceMultiply(float mul)
	{
		float[] array = new float[32];
		for (int i = 0; i < 32; i++)
		{
			array[i] = distances[i] * mul;
		}
		mainCamera.layerCullDistances = distances;
		mainCamera.layerCullSpherical = true;
	}

	private void OnPreRender()
	{
		if ((bool)dof)
		{
			if (depthOfField.wants)
			{
				dof.enabled = true;
				dof.focalLength = depthOfField.focalDistance;
				dof.focalSize = depthOfField.focalSize;
			}
			else
			{
				dof.enabled = false;
			}
		}
		depthOfField.wants = false;
	}

	private void OnPostRender()
	{
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKeyDown(KeyCode.F8))
		{
			mainCamera.enabled = !mainCamera.enabled;
		}
	}

	private void OnPreCull()
	{
		mainCamera.nearClipPlane = GetIdealNearClipPlane();
	}

	private float GetIdealNearClipPlane()
	{
		if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.currentViewMode == BasePlayer.CameraMode.Eyes)
		{
			return 0.01f;
		}
		if (BaseViewModel.ActiveModel == null)
		{
			return 0.2f;
		}
		return 0.1f;
	}

	public static void SetShouldRender(bool should)
	{
		if (!(mainCamera == null))
		{
			mainCamera.enabled = should;
		}
	}

	public static float Distance(Vector3 pos)
	{
		if (mainCamera == null)
		{
			return 4096f;
		}
		return Vector3.Distance(mainCamera.transform.position, pos);
	}

	public static float Distance(BaseEntity ent)
	{
		if (mainCamera == null)
		{
			return 4096f;
		}
		if (!ent.IsValid())
		{
			return 4096f;
		}
		return Vector3.Distance(mainCamera.transform.position, ent.transform.position);
	}
}
