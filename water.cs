// DecompilerFi decompiler from Assembly-CSharp.dll class: water
using UnityEngine;

[Factory("water")]
public class water : ConsoleSystem
{
	[Saved]
	[Client]
	public static int quality = 2;
}
public class Water : MonoBehaviour
{
	public Material material;

	public bool isOcean;

	public bool screenSpace;

	private Transform originalParent;

	private float prevWaterLevel = float.MaxValue;

	private void Start()
	{
		screenSpace = isOcean;
		if (isOcean)
		{
			if (material.shader.name != "Nature/Water")
			{
				UnityEngine.Debug.LogWarning("[Water] Ocean mesh must use the Nature/Water shader.");
				isOcean = false;
			}
			originalParent = base.transform.parent;
			EnableScreenSpace(reparenting: true);
		}
	}

	private void OnDisable()
	{
		if (isOcean && screenSpace)
		{
			DisableScreenSpace(reparenting: false);
		}
	}

	private void EnableScreenSpace(bool reparenting)
	{
		if (MainCamera.isValid)
		{
			if (base.transform.parent != MainCamera.mainCamera.transform)
			{
				base.transform.name = "ScreenSpace-WaterMesh";
				base.transform.parent = MainCamera.mainCamera.transform;
				base.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
				base.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
				base.transform.localPosition = new Vector3(0f, 0f, 0.25f);
			}
			material.EnableKeyword("_WATER_SCREENSPACE");
		}
	}

	private void DisableScreenSpace(bool reparenting)
	{
		if (reparenting && base.transform.parent != originalParent)
		{
			base.transform.name = "WaterMesh";
			base.transform.parent = originalParent;
			base.transform.localScale = new Vector3(10000f, 1f, 10000f);
			base.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			base.transform.localPosition = new Vector3(0f, 0f, 0f);
		}
		material.DisableKeyword("_WATER_SCREENSPACE");
	}

	private void Update()
	{
		if (isOcean)
		{
			Vector3 position = originalParent.transform.position;
			float y = position.y;
			if (y != prevWaterLevel)
			{
				Shader.SetGlobalFloat("_OceanWaterLevel", y);
				prevWaterLevel = y;
			}
		}
	}
}
