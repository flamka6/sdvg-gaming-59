// DecompilerFi decompiler from Assembly-CSharp.dll class: Planner
using ProtoBuf;
using System;
using System.Linq;
using UnityEngine;

public class Planner : HeldEntity
{
	public class Guide
	{
		public GameObject guideObject;

		public Construction.Target lastValidPlacement;

		private Construction component;

		public bool IsValid()
		{
			return guideObject != null;
		}

		private void UpdateComponent(Construction c)
		{
			if ((bool)guideObject)
			{
				UnityEngine.Object.Destroy(guideObject);
				guideObject = null;
			}
			component = c;
			if (!(component == null))
			{
				guideObject = component.CreateGuideSkin();
				if (guideObject == null)
				{
					UnityEngine.Debug.Log("Couldn't create guide skin for component " + component.fullName);
					return;
				}
				guideObject.SetLayerRecursive(LayerMask.NameToLayer("Guide"));
				BecomeInvalid();
				lastValidPlacement.valid = false;
			}
		}

		public void Update(ref Construction.Target placement, Construction currentComponent)
		{
			if (guideObject == null || component == null || currentComponent == null || currentComponent.fullName != component.fullName)
			{
				UpdateComponent(currentComponent);
			}
			if (guideObject == null)
			{
				return;
			}
			Vector3 position = guideObject.transform.position;
			Quaternion rotation = guideObject.transform.rotation;
			Vector3 direction = placement.ray.direction;
			direction.y = 0f;
			direction.Normalize();
			guideObject.transform.position = placement.ray.origin + placement.ray.direction * 4f;
			guideObject.transform.rotation = Quaternion.LookRotation(direction);
			bool flag = Construction.UpdatePlacement(guideObject.transform, component, placement);
			if (UnityEngine.Input.GetKey(KeyCode.KeypadDivide))
			{
				UnityEngine.Debug.Log("Planner.Guide update: " + Construction.lastPlacementError);
			}
			if ((bool)MainCamera.mainCamera)
			{
				guideObject.transform.position = guideObject.transform.position + (MainCamera.position - guideObject.transform.position).normalized * 0.05f;
			}
			if (flag)
			{
				if (!lastValidPlacement.valid)
				{
					BecomeValid();
				}
				lastValidPlacement = placement;
			}
			else if (lastValidPlacement.valid)
			{
				if (Vector3.Distance(position, guideObject.transform.position) < 0.25f)
				{
					guideObject.transform.position = position;
					guideObject.transform.rotation = rotation;
				}
				else
				{
					lastValidPlacement.valid = false;
					BecomeInvalid();
				}
			}
		}

		public void BecomeValid()
		{
			MaterialReplacement.ReplaceRecursive(guideObject, Resources.Load<Material>("materials/guide_good"));
		}

		public void BecomeInvalid()
		{
			MaterialReplacement.ReplaceRecursive(guideObject, Resources.Load<Material>("materials/guide_bad"));
		}

		public void Shutdown()
		{
			if (guideObject != null)
			{
				UnityEngine.Object.Destroy(guideObject);
				guideObject = null;
			}
		}
	}

	internal Guide guide = new Guide();

	public BaseEntity[] buildableList;

	[NonSerialized]
	public Construction currentConstruction;

	public bool isTypeDeployable => GetModDeployable() != null;

	private void UpdateGuide()
	{
		if (currentConstruction == null)
		{
			CloseGuide();
			return;
		}
		Construction.Target placement = default(Construction.Target);
		placement.ray = base.ownerPlayer.eyes.Ray();
		placement.player = base.ownerPlayer;
		FillPlacement(ref placement, currentConstruction);
		guide.Update(ref placement, currentConstruction);
	}

	private void CloseGuide()
	{
		guide.Shutdown();
	}

	internal void FillPlacement(ref Construction.Target target, Construction component)
	{
		FindAppropriateHandle(ref target, component);
		if (!target.valid)
		{
			FindTerrainPlacement(ref target, component);
			if (!target.valid)
			{
			}
		}
	}

	internal void FindTerrainPlacement(ref Construction.Target target, Construction component)
	{
		RaycastHit hitInfo = default(RaycastHit);
		if (Physics.SphereCast(target.ray, 0.05f, out hitInfo, 4f, LayerMask.GetMask("Terrain", "World", "Construction")))
		{
			target.position = target.ray.origin + target.ray.direction * hitInfo.distance;
			target.normal = hitInfo.normal;
		}
		else
		{
			target.position = target.ray.origin + target.ray.direction * 4f;
			target.normal = Vector3.up;
		}
		target.onTerrain = true;
		target.valid = true;
	}

	internal bool FindAppropriateHandle(ref Construction.Target target, Construction component)
	{
		BasePlayer player = target.player;
		Ray ray = target.ray;
		IOrderedEnumerable<RaycastHit> orderedEnumerable = from h in Physics.SphereCastAll(ray, 0.33f, 10f, LayerMask.GetMask("Construction Socket"))
			orderby h.distance descending
			select h;
		BuildSocketMenuProvider buildSocketMenuProvider = null;
		foreach (RaycastHit item in orderedEnumerable)
		{
			if (!(item.distance < 1f) && !(Vector3.Dot(ray.direction, item.normal) > -0.2f))
			{
				BuildSocketMenuProvider component2 = item.collider.gameObject.GetComponent<BuildSocketMenuProvider>();
				if (!(component2 == null))
				{
					Socket_Base[] array = component.FindMaleSockets(component2.target);
					if (array != null)
					{
						buildSocketMenuProvider = component2;
					}
				}
			}
		}
		if (buildSocketMenuProvider == null)
		{
			target.valid = false;
			return false;
		}
		target = buildSocketMenuProvider.target;
		target.ray = ray;
		target.valid = true;
		target.player = player;
		return true;
	}

	public ItemModDeployable GetModDeployable()
	{
		return GetOwnerItemDefinition().GetComponent<ItemModDeployable>();
	}

	public Deployable GetDeployable()
	{
		ItemModDeployable modDeployable = GetModDeployable();
		if (modDeployable == null)
		{
			return null;
		}
		return modDeployable.entityPrefab.targetObject.GetComponent<Deployable>();
	}

	public override void Frame()
	{
		base.Frame();
		UpdateGuide();
	}

	public override void OnDeploy()
	{
		base.OnDeploy();
		if (base.ownerPlayer != null)
		{
			base.ownerPlayer.constructVision = true;
		}
		if (isTypeDeployable)
		{
			Deployable deployable = GetDeployable();
			if ((bool)deployable)
			{
				buildableList = new BaseEntity[1]
				{
					deployable.gameObject.GetComponent<BaseEntity>()
				};
			}
		}
		if (currentConstruction == null)
		{
			SetDefaultPlan();
		}
	}

	public override void OnHolstered()
	{
		base.OnHolstered();
		CloseGuide();
		if (base.ownerPlayer != null)
		{
			base.ownerPlayer.constructVision = false;
		}
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			DoBuild();
		}
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY))
		{
			OpenComponentMenu();
		}
	}

	private void OpenComponentMenu()
	{
		if (isTypeDeployable)
		{
			return;
		}
		ContextMenuUI.Start(ContextMenuUI.MenuType.RightClick);
		BaseEntity[] array = buildableList;
		foreach (BaseEntity baseEntity in array)
		{
			BaseEntity baseEntity2 = baseEntity;
			Construction construction = PrefabAttribute.client.Find<Construction>(baseEntity2.prefabID);
			if (construction == null)
			{
				UnityEngine.Debug.Log("Missing Construction Prefab or something: " + baseEntity2.prefabID);
			}
			else
			{
				ContextMenuUI.AddOption(construction.info.name.token, construction.info.description.token, construction.info.icon, delegate
				{
					SwitchConstruction(construction);
				}, construction.info.order, disabled: false, construction == currentConstruction);
			}
		}
		ContextMenuUI.End();
	}

	private void SwitchConstruction(Construction c)
	{
		UnityEngine.Debug.Log("Switching Construction: " + c.fullName);
		currentConstruction = c;
		UpdateGuide();
	}

	private void DoBuild()
	{
		if (currentConstruction == null)
		{
			return;
		}
		if (!base.ownerPlayer.CanBuild())
		{
			base.ownerPlayer.ChatMessage("Building is blocked!");
		}
		else
		{
			if (!guide.IsValid() || !guide.lastValidPlacement.valid)
			{
				return;
			}
			CreateBuilding createBuilding = new CreateBuilding();
			if (guide.lastValidPlacement.construction != null && guide.lastValidPlacement.construction.gameObject != null)
			{
				createBuilding.entity = guide.lastValidPlacement.construction.gameObject.ToBaseEntity().net.ID;
			}
			if (guide.lastValidPlacement.socket != null)
			{
				createBuilding.socket = StringPool.Get(guide.lastValidPlacement.socket.socketName);
				if (createBuilding.socket == 0)
				{
					UnityEngine.Debug.Log("Socket name not pooled! " + guide.lastValidPlacement.socket.socketName);
					return;
				}
			}
			createBuilding.blockID = currentConstruction.prefabID;
			createBuilding.ray = guide.lastValidPlacement.ray;
			createBuilding.onterrain = guide.lastValidPlacement.onTerrain;
			createBuilding.position = guide.lastValidPlacement.position;
			createBuilding.normal = guide.lastValidPlacement.normal;
			ServerRPC("DoPlace", createBuilding.ToProtoBytes());
		}
	}

	private void SetDefaultPlan()
	{
		currentConstruction = PrefabAttribute.client.Find<Construction>(buildableList[0].prefabID);
	}

	public bool CanAffordToPlace(Construction component)
	{
		if (isTypeDeployable)
		{
			return true;
		}
		foreach (ItemAmount item in component.defaultGrade.costToBuild)
		{
			if ((float)base.ownerPlayer.inventory.GetAmount(item.itemDef.itemid) < item.amount)
			{
				return false;
			}
		}
		return true;
	}
}
