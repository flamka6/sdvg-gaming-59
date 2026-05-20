// DecompilerFi decompiler from Assembly-CSharp.dll class: Gib
using System;
using UnityEngine;

public class Gib : MonoBehaviour
{
	public static int gibCount;

	[NonSerialized]
	public MeshFilter meshFilter;

	[NonSerialized]
	public MeshRenderer meshRenderer;

	private void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, 5f + UnityEngine.Random.Range(0f, 5f));
	}

	private void OnEnable()
	{
		gibCount++;
	}

	private void OnDisable()
	{
		gibCount--;
	}

	public static Gib Create(Mesh mesh, Material[] materials, Vector3 position, Quaternion rotation)
	{
		GameObject gameObject = new GameObject("GIB");
		gameObject.layer = LayerMask.NameToLayer("Debris");
		gameObject.transform.position = position;
		gameObject.transform.rotation = rotation;
		Gib gib = gameObject.AddComponent<Gib>();
		gib.meshFilter = gameObject.AddComponent<MeshFilter>();
		gib.meshFilter.sharedMesh = mesh;
		gib.meshRenderer = gameObject.AddComponent<MeshRenderer>();
		gib.meshRenderer.sharedMaterials = materials;
		return gib;
	}

	public void CreatePhysics(PhysicMaterial physicsMaterial)
	{
		MeshCollider meshCollider = base.gameObject.AddComponent<MeshCollider>();
		meshCollider.sharedMesh = meshFilter.sharedMesh;
		meshCollider.convex = true;
		Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = true;
		rigidbody.mass = meshCollider.bounds.size.magnitude;
		rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		rigidbody.velocity = Vector3Ex.Range(-1f, 1f);
		rigidbody.angularVelocity = Vector3Ex.Range(-10f, 10f);
		rigidbody.WakeUp();
		if (UnityEngine.Random.Range(0, 100) < 10)
		{
			GibSpecialFX gibSpecialFX = base.gameObject.AddComponent<GibSpecialFX>();
			gibSpecialFX.Setup(physicsMaterial);
		}
	}
}
