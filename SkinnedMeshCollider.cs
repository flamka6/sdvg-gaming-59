// DecompilerFi decompiler from Assembly-CSharp.dll class: SkinnedMeshCollider
using System.Collections.Generic;
using UnityEngine;

public class SkinnedMeshCollider : MonoBehaviour, IEditorEnabled
{
	private Mesh mesh;

	private MeshCollider meshCollider;

	internal static Dictionary<uint, GameManifest.MeshColliderInfo> meshColliderMap;

	public GameManifest.MeshColliderInfo colliderInfo;

	private SkinnedMeshRenderer _skinnedMeshRenderer;

	private float lastBuild;

	public SkinnedMeshRenderer skinnedMeshRenderer
	{
		get
		{
			if (_skinnedMeshRenderer != null)
			{
				return _skinnedMeshRenderer;
			}
			_skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
			if (_skinnedMeshRenderer == null)
			{
				UnityEngine.Debug.LogError("SkinnedMeshCollider has no SkinnedMeshRenderer! " + this, this);
			}
			return _skinnedMeshRenderer;
		}
	}

	private void UpdateMesh()
	{
		skinnedMeshRenderer.BakeMesh(mesh);
		meshCollider.sharedMesh = null;
		meshCollider.sharedMesh = mesh;
		meshCollider.enabled = false;
	}

	internal void Initialize()
	{
		if (!(mesh != null))
		{
			CreateCollider();
			mesh = new Mesh();
			mesh.MarkDynamic();
			mesh.name = "SkinnedMeshCollider";
			skinnedMeshRenderer.BakeMesh(mesh);
		}
	}

	private void CreateCollider()
	{
		Rigidbody rigidbody = GetComponent<Rigidbody>();
		if (!rigidbody)
		{
			rigidbody = base.gameObject.AddComponent<Rigidbody>();
		}
		rigidbody.isKinematic = true;
		rigidbody.useGravity = false;
		meshCollider = GetComponent<MeshCollider>();
		if (!meshCollider)
		{
			meshCollider = base.gameObject.AddComponent<MeshCollider>();
		}
		meshCollider.convex = false;
		meshCollider.enabled = false;
	}

	public static void InitializeParts()
	{
		GameManifest gameManifest = Resources.Load<GameManifest>("manifest");
		meshColliderMap = new Dictionary<uint, GameManifest.MeshColliderInfo>();
		GameManifest.MeshColliderInfo[] meshColliders = gameManifest.meshColliders;
		foreach (GameManifest.MeshColliderInfo meshColliderInfo in meshColliders)
		{
			if (!meshColliderMap.ContainsKey(meshColliderInfo.hash))
			{
				meshColliderMap.Add(meshColliderInfo.hash, meshColliderInfo);
			}
		}
	}

	public static GameManifest.MeshColliderInfo FindColliderInfo(uint partID)
	{
		if (!meshColliderMap.TryGetValue(partID, out GameManifest.MeshColliderInfo value))
		{
			return null;
		}
		return value;
	}

	public static bool ScaleDamage(HitInfo info)
	{
		if (info.HitPart == 0)
		{
			return false;
		}
		if (info.HitBone == 0)
		{
			return false;
		}
		GameManifest.MeshColliderInfo meshColliderInfo = FindColliderInfo(info.HitPart);
		if (meshColliderInfo == null)
		{
			return false;
		}
		meshColliderInfo.protection.Scale(info.damageTypes);
		return true;
	}

	public static void CollectProtection(ProtectionProperties protection, uint partID, float conditionScale)
	{
		GameManifest.MeshColliderInfo meshColliderInfo = FindColliderInfo(partID);
		if (meshColliderInfo != null)
		{
			protection.Add(meshColliderInfo.protection, conditionScale);
		}
	}

	public void Rebuild()
	{
		if (!(Time.realtimeSinceStartup < lastBuild))
		{
			lastBuild = Time.realtimeSinceStartup + UnityEngine.Random.Range(0.1f, 0.25f);
			Initialize();
			UpdateMesh();
		}
	}

	private void OnDisable()
	{
		if (meshCollider != null)
		{
			meshCollider.sharedMesh = null;
			UnityEngine.Object.Destroy(meshCollider);
			meshCollider = null;
		}
		if (mesh != null)
		{
			UnityEngine.Object.DestroyImmediate(mesh, allowDestroyingAssets: true);
			mesh = null;
		}
	}
}
