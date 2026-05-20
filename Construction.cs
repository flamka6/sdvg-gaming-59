// DecompilerFi decompiler from Assembly-CSharp.dll class: Construction
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class Construction : PrefabAttribute, IPrefabNeedsWarming
{
	public struct Target
	{
		public bool valid;

		public Ray ray;

		public BuildingBlock construction;

		public Socket_Base socket;

		public bool onTerrain;

		public Vector3 position;

		public Vector3 normal;

		public BasePlayer player;

		public Quaternion GetWorldRotation(bool female)
		{
			Quaternion rhs = socket.rotation;
			if (socket.male && socket.female && female)
			{
				rhs = socket.rotation * Quaternion.Euler(180f, 0f, 180f);
			}
			return construction.transform.rotation * rhs;
		}

		public Vector3 GetWorldPosition()
		{
			return construction.transform.localToWorldMatrix.MultiplyPoint3x4(socket.position);
		}
	}

	public class Placement
	{
		public Vector3 position;

		public Quaternion rotation;
	}

	public class Grade
	{
		public BuildingGrade grade;

		public float maxHealth;

		public List<ItemAmount> costToBuild;

		public PhysicMaterial physicMaterial => grade.physicMaterial;

		public ProtectionProperties damageProtecton => grade.damageProtecton;
	}

	public static string lastPlacementError;

	public BaseEntity.Menu.Option info;

	public bool canRotate;

	public Vector3 rotationAmount;

	[Range(0f, 3f)]
	public float healthMultiplier = 1f;

	[Range(0f, 3f)]
	public float costMultiplier = 1f;

	[NonSerialized]
	private Socket_Base[] allSockets;

	[NonSerialized]
	public ConstructionGrade defaultGrade;

	[NonSerialized]
	public StabilityPinPoint[] stabilityPoints;

	[NonSerialized]
	private ConstructionSkin[] skinsCached;

	[NonSerialized]
	public ConstructionGrade[] grades;

	[NonSerialized]
	public Deployable deployable;

	public static bool UpdatePlacement(Transform transform, Construction common, Target target)
	{
		if (!target.valid)
		{
			return false;
		}
		if (!target.player.CanBuild())
		{
			lastPlacementError = "Player doesn't have permission";
			return false;
		}
		Socket_Base[] array = common.FindMaleSockets(target);
		if (array == null)
		{
			lastPlacementError = "Couldn't find male socket on " + common.fullName;
			return false;
		}
		Socket_Base[] array2 = array;
		foreach (Socket_Base socket_Base in array2)
		{
			Placement placement = null;
			if (target.socket != null)
			{
			}
			if (placement == null)
			{
				placement = socket_Base.DoPlacement(target);
			}
			if (placement == null)
			{
				continue;
			}
			if (!socket_Base.CheckSocketMods(placement))
			{
				transform.position = placement.position;
				transform.rotation = placement.rotation;
				continue;
			}
			if (!TestPlacingThroughWall(ref placement, transform, common, target))
			{
				transform.position = placement.position;
				transform.rotation = placement.rotation;
				continue;
			}
			if (Vector3.Distance(placement.position, target.player.transform.position) > 10f)
			{
				transform.position = placement.position;
				transform.rotation = placement.rotation;
				lastPlacementError = "Too far away";
				continue;
			}
			transform.position = placement.position;
			transform.rotation = placement.rotation;
			return true;
		}
		return false;
	}

	private static bool TestPlacingThroughWall(ref Placement placement, Transform transform, Construction common, Target target)
	{
		Vector3 vector = placement.position - target.ray.origin;
		if (!Physics.Raycast(target.ray.origin, vector.normalized, out RaycastHit hitInfo, vector.magnitude, CollisionSettings.PlayerBuildings()))
		{
			return true;
		}
		BuildingBlock buildingBlock = hitInfo.collider.gameObject.ToBaseEntity() as BuildingBlock;
		if (buildingBlock != null && target.construction == buildingBlock)
		{
			return true;
		}
		float num = vector.magnitude - hitInfo.distance;
		if (num < 0.2f)
		{
			return true;
		}
		lastPlacementError = "object in placement path";
		if (UnityEngine.Input.GetKey(KeyCode.KeypadDivide))
		{
			DDraw.Line(hitInfo.point, target.ray.origin, Color.red, 0.1f);
			DDraw.Text(hitInfo.collider.gameObject.name, hitInfo.point, Color.red, 0.1f);
			DDraw.Text(num.ToString("0.00"), hitInfo.point + Vector3.up * 0.5f, Color.red, 0.1f);
		}
		transform.position = hitInfo.point;
		transform.rotation = placement.rotation;
		return false;
	}

	protected override Type GetIndexedType()
	{
		return typeof(Construction);
	}

	public Socket_Base[] FindMaleSockets(Target target)
	{
		List<Socket_Base> list = new List<Socket_Base>();
		Socket_Base[] array = allSockets;
		foreach (Socket_Base socket_Base in array)
		{
			if (socket_Base.male && socket_Base.TestTarget(target))
			{
				list.Add(socket_Base);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list.ToArray();
	}

	public ConstructionSkin[] GetSkins()
	{
		if (skinsCached == null)
		{
			skinsCached = (from x in GameManifest.Get().prefabProperties
				where x.type == GameManifest.PrefabProperties.Type.ConstructionSkin && x.dependant == prefabID
				select GameManager.client.FindPrefab(x.name).GetComponent<ConstructionSkin>()).ToArray();
		}
		return skinsCached;
	}

	public GameObject CreateGuideSkin()
	{
		if ((bool)deployable)
		{
			GameObject gameObject = new GameObject();
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = deployable.guideMesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
			return gameObject;
		}
		ConstructionSkin[] skins = GetSkins();
		foreach (ConstructionSkin item in from x in skins
			orderby x.buildingGrade
			select x)
		{
			if (!(item == null))
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(item.gameObject);
				gameObject2.SetActive(value: true);
				return gameObject2;
			}
		}
		return null;
	}

	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside);
		deployable = GetComponent<Deployable>();
		allSockets = GetComponentsInChildren<Socket_Base>(includeInactive: true);
		stabilityPoints = GetComponentsInChildren<StabilityPinPoint>(includeInactive: true);
		ConstructionGrade[] components = rootObj.GetComponents<ConstructionGrade>();
		grades = new ConstructionGrade[5];
		ConstructionGrade[] array = components;
		foreach (ConstructionGrade constructionGrade in array)
		{
			constructionGrade.construction = this;
			grades[(int)constructionGrade.gradeBase.type] = constructionGrade;
		}
		int num = 0;
		while (true)
		{
			if (num < grades.Length)
			{
				if (!(grades[num] == null))
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		defaultGrade = grades[num];
	}
}
