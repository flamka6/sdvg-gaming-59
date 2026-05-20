// DecompilerFi decompiler from Assembly-CSharp.dll class: Gibbable
using UnityEngine;

public class Gibbable : MonoBehaviour
{
	public GameObject gibSource;

	public GameObject materialSource;

	public bool copyMaterialBlock = true;

	public PhysicMaterial physicsMaterial;

	[Tooltip("If enabled, gibs will spawn even though we've hit a gib limit")]
	public bool important;

	private void OnValidate()
	{
		if (physicsMaterial == null)
		{
			physicsMaterial = Resources.Load<PhysicMaterial>("PhysicMaterials/Wood");
		}
	}

	public void CreateGibs()
	{
		if (gibSource == null)
		{
			UnityEngine.Debug.LogWarning("Missing gibs! " + base.gameObject);
		}
		else
		{
			if (!important && Gib.gibCount > effects.maxgibs)
			{
				return;
			}
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			MeshRenderer meshRenderer = (!(materialSource != null)) ? GetComponent<MeshRenderer>() : materialSource.GetComponent<MeshRenderer>();
			if ((bool)meshRenderer)
			{
				meshRenderer.GetPropertyBlock(materialPropertyBlock);
			}
			MeshRenderer[] componentsInChildren = gibSource.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (MeshRenderer meshRenderer2 in componentsInChildren)
			{
				MeshFilter component = meshRenderer2.GetComponent<MeshFilter>();
				Gib gib = Gib.Create(component.sharedMesh, (!(meshRenderer != null)) ? meshRenderer2.sharedMaterials : meshRenderer.sharedMaterials, base.transform.localToWorldMatrix.MultiplyPoint(meshRenderer2.transform.localPosition), base.transform.rotation * meshRenderer2.transform.localRotation);
				gib.CreatePhysics(physicsMaterial);
				if (copyMaterialBlock)
				{
					gib.meshRenderer.SetPropertyBlock(materialPropertyBlock);
				}
			}
		}
	}
}
