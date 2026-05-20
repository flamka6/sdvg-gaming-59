// DecompilerFi decompiler from Assembly-CSharp.dll class: ChangeSignText
using System;
using UnityEngine;

public class ChangeSignText : UIDialog
{
	public Action<Texture2D> onUpdateTexture;

	public GameObject objectContainer;

	public void Setup(MeshPaintableSource source)
	{
		source.Init();
		objectContainer.transform.DestroyAllChildren(immediate: true);
		GameObject gameObject = UnityEngine.Object.Instantiate(source.sourceObject);
		gameObject.transform.SetParent(objectContainer.transform, worldPositionStays: false);
		gameObject.transform.localPosition = source.localPosition;
		gameObject.transform.localEulerAngles = source.localRotation;
		gameObject.layer = objectContainer.layer;
		if ((bool)gameObject.GetComponent<Collider>())
		{
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
		}
		if ((bool)gameObject.GetComponent<MeshPaintableSource>())
		{
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<MeshPaintableSource>());
		}
		MeshPaintable meshPaintable = gameObject.AddComponent<MeshPaintable>();
		meshPaintable.replacementTextureName = source.replacementTextureName;
		meshPaintable.textureWidth = source.texture.width;
		meshPaintable.textureHeight = source.texture.height;
		meshPaintable.Init();
		meshPaintable.targetTexture.SetPixels32(source.texture.GetPixels32());
		meshPaintable.targetTexture.Apply();
		MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
		meshCollider.sharedMesh = source.collisionMesh;
		Camera componentInChildren = GetComponentInChildren<Camera>();
		componentInChildren.fieldOfView = source.cameraFOV;
		Vector3 localPosition = objectContainer.transform.localPosition;
		localPosition.z = source.cameraDistance;
		objectContainer.transform.localPosition = localPosition;
	}

	public void UpdateSign()
	{
		MeshPaintable componentInChildren = GetComponentInChildren<MeshPaintable>();
		if ((bool)componentInChildren && (bool)componentInChildren.targetTexture && componentInChildren.hasChanges)
		{
			if (onUpdateTexture != null)
			{
				onUpdateTexture(componentInChildren.targetTexture);
			}
			componentInChildren.hasChanges = false;
		}
	}

	public override void OpenDialog()
	{
	}

	public void Cancel()
	{
		CloseDialog();
	}
}
