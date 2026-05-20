// DecompilerFi decompiler from Assembly-CSharp.dll class: ConstructionRenderer
using UnityEngine;

public class ConstructionRenderer : MonoBehaviour
{
	internal MeshFilter meshFilter;

	internal MeshRenderer meshRenderer;

	internal MaterialPropertyBlock materialBlock;

	internal float cachedHealthDelta = 1f;

	private void OnEnable()
	{
		meshFilter = GetComponent<MeshFilter>();
		meshRenderer = GetComponent<MeshRenderer>();
	}

	private void OnValidate()
	{
		if (GetComponent<MeshFilter>() == null)
		{
			UnityEngine.Debug.LogWarning("ConstructionRenderer without a MeshFilter!", base.gameObject);
		}
		if (GetComponent<MeshRenderer>() == null)
		{
			UnityEngine.Debug.LogWarning("ConstructionRenderer without a MeshRenderer!", base.gameObject);
		}
	}

	public void Highlight()
	{
		if (!(meshFilter == null) && !(meshFilter.sharedMesh == null))
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetFloat("_AlphaTestRef", 0.4f + Mathf.Sin(Time.time) * 0.3f);
			Vector3 b = Vector3.zero;
			Material material = Resources.Load<Material>("materials/guide_highlight");
			if (MainCamera.isValid)
			{
				b = (MainCamera.position - base.transform.position).normalized * 0.002f;
			}
			for (int i = 0; i < meshFilter.sharedMesh.subMeshCount; i++)
			{
				Graphics.DrawMesh(meshFilter.sharedMesh, base.transform.position + b, base.transform.rotation, material, base.gameObject.layer, null, i, materialPropertyBlock, castShadows: false, receiveShadows: true);
			}
		}
	}

	public void UpdateHealthOverlay(float delta)
	{
		UpdateMaterial(delta);
	}

	private void UpdateMaterial(float HealthDelta)
	{
		if (cachedHealthDelta == HealthDelta || meshRenderer == null)
		{
			return;
		}
		cachedHealthDelta = HealthDelta;
		if (cachedHealthDelta >= 0.95f)
		{
			meshRenderer.SetPropertyBlock(null);
			return;
		}
		if (materialBlock == null)
		{
			materialBlock = new MaterialPropertyBlock();
		}
		materialBlock.SetColor("_Color", new Color(1f * cachedHealthDelta, 1f * cachedHealthDelta, 1f * cachedHealthDelta, 1f));
		meshRenderer.SetPropertyBlock(materialBlock);
	}
}
