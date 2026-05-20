// DecompilerFi decompiler from Assembly-CSharp.dll class: DeployGuide
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public class DeployGuide : MonoBehaviour
{
	public static DeployGuide current;

	private bool hidden;

	[NonSerialized]
	public bool isGoodPlacement;

	[NonSerialized]
	private MeshRenderer meshRenderer;

	[NonSerialized]
	private MeshFilter meshFilter;

	public static void HideFor(float seconds)
	{
		if (!(current == null))
		{
			current.hidden = true;
			current.Invoke("UnHide", seconds);
		}
	}

	private void UnHide()
	{
		hidden = false;
	}

	public static void Start(Deployable deployable)
	{
		End();
		if (!(deployable == null))
		{
			current = Create(deployable);
		}
	}

	public static void End()
	{
		if ((bool)current)
		{
			UnityEngine.Object.Destroy(current.gameObject);
			current = null;
		}
	}

	public static void Place(Vector3 pos, [Optional] Quaternion rot)
	{
		if ((bool)current)
		{
			current.transform.position = pos;
			current.transform.rotation = rot;
		}
	}

	public static DeployGuide Create(Deployable source)
	{
		GameObject gameObject = new GameObject("Deploy Guide");
		DeployGuide deployGuide = gameObject.AddComponent<DeployGuide>();
		deployGuide.Setup(source);
		return deployGuide;
	}

	public void Setup(Deployable source)
	{
		if ((bool)source)
		{
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = source.guideMesh;
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
		}
		isGoodPlacement = false;
		SetGood();
	}

	public void SetGood()
	{
		if (!isGoodPlacement)
		{
			isGoodPlacement = true;
			meshRenderer.sharedMaterial = Resources.Load<Material>("materials/guide_good");
			meshRenderer.sharedMaterials = new Material[5]
			{
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial
			};
		}
	}

	public void SetBad()
	{
		if (isGoodPlacement)
		{
			isGoodPlacement = false;
			meshRenderer.sharedMaterial = Resources.Load<Material>("materials/guide_bad");
			meshRenderer.sharedMaterials = new Material[5]
			{
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial,
				meshRenderer.sharedMaterial
			};
		}
	}

	public static bool Update()
	{
		if (!current)
		{
			return true;
		}
		if (current.hidden)
		{
			current.meshRenderer.enabled = false;
			return true;
		}
		return false;
	}

	public static void SetValid(bool valid)
	{
		if ((bool)current)
		{
			if (valid)
			{
				current.SetGood();
			}
			else
			{
				current.SetBad();
			}
		}
	}
}
