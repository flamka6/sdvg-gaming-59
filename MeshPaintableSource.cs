// DecompilerFi decompiler from Assembly-CSharp.dll class: MeshPaintableSource
using System;
using UnityEngine;

public class MeshPaintableSource : MonoBehaviour, IClientComponent
{
	public int texWidth = 256;

	public int texHeight = 128;

	public string replacementTextureName = "_DecalTexture";

	public float cameraFOV = 60f;

	public float cameraDistance = 2f;

	[NonSerialized]
	public Texture2D texture;

	public GameObject sourceObject;

	public Mesh collisionMesh;

	public Vector3 localPosition;

	public Vector3 localRotation;

	public void Init()
	{
		if (!texture)
		{
			texture = new Texture2D(texWidth, texHeight, TextureFormat.ARGB32, mipChain: true);
			texture.name = "MeshPaintableSource_" + base.gameObject.name;
			texture.Clear(Color.clear);
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetTexture(replacementTextureName, texture);
			Renderer[] componentsInChildren = base.transform.root.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}

	public void Free()
	{
		if ((bool)texture)
		{
			UnityEngine.Object.Destroy(texture);
			texture = null;
		}
	}

	public void UpdateFrom(Texture2D input)
	{
		Init();
		texture.SetPixels32(input.GetPixels32());
		texture.Apply(updateMipmaps: true, makeNoLongerReadable: false);
	}

	public void Load(byte[] data)
	{
		Init();
		texture.LoadImage(data);
		texture.Apply(updateMipmaps: true, makeNoLongerReadable: false);
	}
}
