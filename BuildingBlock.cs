// DecompilerFi decompiler from Assembly-CSharp.dll class: BuildingBlock
using GameMenu;
using Network;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildingBlock : BaseCombatEntity
{
	public class ConditionalModelsNeighboursQueue : ObjectWorkQueue<Vector3>
	{
		protected override void RunJob(Vector3 position)
		{
			if (MainCamera.Distance(position) > 100f)
			{
				return;
			}
			Collider[] array = Physics.OverlapSphere(position, 4f, LayerMask.GetMask("Construction"));
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				BuildingBlock buildingBlock = collider.gameObject.ToBaseEntity() as BuildingBlock;
				if (!(buildingBlock == null))
				{
					conditionalModelUpdateQueue.Add(buildingBlock);
				}
			}
		}
	}

	public class ConditionalModelsUpdateQueue : ObjectWorkQueue<BuildingBlock>
	{
		internal float lastSort;

		protected override void RunJob(BuildingBlock b)
		{
			b.UpdateConditionalModels();
		}

		protected override bool ShouldAdd(BuildingBlock bb)
		{
			if (bb == null)
			{
				return false;
			}
			if (!bb.isNearToCamera)
			{
				return false;
			}
			if (bb.currentSkin == null)
			{
				return false;
			}
			return true;
		}

		protected override void SortQueue()
		{
			if (queue.Count >= 10 && !(Time.realtimeSinceStartup - lastSort > 2f))
			{
				lastSort = Time.realtimeSinceStartup;
				queue = new Queue<BuildingBlock>(from x in queue
					orderby MainCamera.Distance(x)
					select x);
			}
		}
	}

	internal List<GameObject> handles;

	internal GameObject[] createdConditionals;

	public static ConditionalModelsNeighboursQueue conditionalModelNeighbourQueue = new ConditionalModelsNeighboursQueue();

	public static ConditionalModelsUpdateQueue conditionalModelUpdateQueue = new ConditionalModelsUpdateQueue();

	public BuildingGrade.Enum grade;

	protected ConstructionSkin currentSkin;

	private float cachedStability = -1f;

	[NonSerialized]
	public Construction blockDefinition;

	[NonSerialized]
	public ConstructionCollision constructionCollision;

	public ConstructionGrade currentGrade
	{
		get
		{
			ConstructionGrade constructionGrade = GetGrade(grade);
			if (constructionGrade != null)
			{
				return constructionGrade;
			}
			for (int i = 0; i < blockDefinition.grades.Length; i++)
			{
				if (blockDefinition.grades[i] != null)
				{
					return blockDefinition.grades[i];
				}
			}
			UnityEngine.Debug.LogWarning("currentGrade returning NULL");
			return null;
		}
	}

	public override void ClientInit(Entity info)
	{
		blockDefinition = PrefabAttribute.client.Find<Construction>(prefabID);
		base.ClientInit(info);
		UpdateSkin();
	}

	internal override void DoClientDestroy()
	{
		base.DoClientDestroy();
		conditionalModelNeighbourQueue.Add(base.transform.position);
	}

	internal void OnSkinChanged()
	{
		conditionalModelNeighbourQueue.Add(base.transform.position);
		conditionalModelUpdateQueue.Add(this);
	}

	public void OnPlayerVisionStart()
	{
		CreateHandles();
	}

	public void OnPlayerVisionEnd()
	{
		DestroyHandles();
	}

	public void CreateHandles()
	{
		DestroyHandles();
		Socket_Base[] array = PrefabAttribute.client.FindAll<Socket_Base>(prefabID);
		foreach (Socket_Base socket_Base in array)
		{
			if (socket_Base.female)
			{
				GameObject gameObject = GameManager.client.CreatePrefab("socket_handle");
				gameObject.transform.parent = base.transform;
				gameObject.SendMessage("InitSocket", socket_Base);
				if (ConsoleGlobal.developer >= 2)
				{
					DDraw.Box(gameObject.transform.position, 0.2f, Color.green);
					DDraw.Line(gameObject.transform.position, base.transform.position, Color.green, 1f);
				}
				if (handles == null)
				{
					handles = new List<GameObject>();
				}
				handles.Add(gameObject);
			}
		}
	}

	public void DestroyHandles()
	{
		if (handles != null)
		{
			foreach (GameObject handle in handles)
			{
				if (ConsoleGlobal.developer >= 2)
				{
					DDraw.Box(handle.transform.position, 0.1f, Color.red);
					DDraw.Line(handle.transform.position, base.transform.position, Color.red, 1f);
				}
				UnityEngine.Object.Destroy(handle);
			}
		}
		handles = null;
	}

	public override void PostNetworkUpdate()
	{
		UpdateSkin();
		base.PostNetworkUpdate();
	}

	public Option[] GetBuildMenu(BasePlayer player)
	{
		List<Option> options = new List<Option>();
		GradeChangingOptions(ref options, player);
		RotationOptions(ref options, player);
		DemolishOptions(ref options, player);
		return options.ToArray();
	}

	public override bool DisplayHealthInfo()
	{
		return true;
	}

	[RPC_Client]
	private void UpdateConditionalModels(RPCMessage msg)
	{
		conditionalModelNeighbourQueue.Add(base.transform.position);
		conditionalModelUpdateQueue.Add(this);
	}

	public override void DoDestroyEffects(DestroyMode mode, Message msg)
	{
		if (mode == DestroyMode.Gib)
		{
			if (currentSkin != null && constructionCollision != null)
			{
				base.gameObject.CustomGib(currentSkin.gameObject, constructionCollision.gameObject);
			}
			else if (constructionCollision == null)
			{
				UnityEngine.Debug.LogWarning("Couldn't create block gib - construction collision is missing!");
			}
		}
	}

	public override float Stability()
	{
		if (cachedStability < 0f)
		{
			return -1f;
		}
		return Mathf.Clamp01(cachedStability);
	}

	public override bool ShouldLerp()
	{
		return false;
	}

	public override bool NeedsCrosshair()
	{
		return false;
	}

	private void UpdateConditionalModels()
	{
		if (isNearToCamera && !(currentSkin == null))
		{
			ConditionalModel[] conditionals = PrefabAttribute.client.FindAll<ConditionalModel>(currentSkin.prefabID);
			createdConditionals = ConditionalModel.Run(currentSkin.gameObject, conditionals, createdConditionals);
		}
	}

	public override void NearToCameraEnter()
	{
		base.NearToCameraEnter();
		conditionalModelUpdateQueue.Add(this);
	}

	public override void NearToCameraLeave()
	{
		base.NearToCameraLeave();
		if (createdConditionals != null)
		{
			GameObject[] array = createdConditionals;
			foreach (GameObject obj in array)
			{
				UnityEngine.Object.Destroy(obj);
			}
			createdConditionals = null;
		}
	}

	private void DemolishOptions(ref List<Option> options, BasePlayer player)
	{
		if (blockDefinition.grades != null && player.IsAdmin())
		{
			Option item = default(Option);
			item.title = "demolish_immediate";
			item.icon = "demolish_immediate";
			item.desc = "demolish_immediate_desc";
			item.disabled = false;
			item.function = delegate
			{
				ServerRPC("DoImmediateDemolish");
			};
			item.order = 1;
			options.Add(item);
		}
	}

	private ConstructionGrade GetGrade(BuildingGrade.Enum iGrade)
	{
		if ((int)grade >= blockDefinition.grades.Length)
		{
			UnityEngine.Debug.LogWarning("Grade out of range " + base.gameObject + " " + grade + " / " + blockDefinition.grades.Length);
			return blockDefinition.defaultGrade;
		}
		return blockDefinition.grades[(int)iGrade];
	}

	private bool CanChangeToGrade(BuildingGrade.Enum iGrade, BasePlayer player)
	{
		if (iGrade == grade)
		{
			return false;
		}
		if ((int)iGrade >= blockDefinition.grades.Length)
		{
			return false;
		}
		if (iGrade < BuildingGrade.Enum.Twigs)
		{
			return false;
		}
		if (player.HasPlayerFlag(BasePlayer.PlayerFlags.InBuildingPrivilege))
		{
			if (!player.HasPlayerFlag(BasePlayer.PlayerFlags.HasBuildingPrivilege))
			{
				return false;
			}
			return true;
		}
		if (iGrade < grade)
		{
			return false;
		}
		return true;
	}

	private bool CanAffordUpgrade(BuildingGrade.Enum iGrade, BasePlayer player)
	{
		ConstructionGrade constructionGrade = GetGrade(iGrade);
		foreach (ItemAmount item in constructionGrade.costToBuild)
		{
			if ((float)player.inventory.GetAmount(item.itemid) < item.amount)
			{
				return false;
			}
		}
		return true;
	}

	public void SetGrade(BuildingGrade.Enum iGradeID)
	{
		if (blockDefinition.grades == null || (int)iGradeID >= blockDefinition.grades.Length)
		{
			UnityEngine.Debug.LogWarning("Tried to set to undefined grade! " + blockDefinition.fullName, base.gameObject);
			return;
		}
		grade = iGradeID;
		grade = currentGrade.gradeBase.type;
		baseProtection = currentGrade.gradeBase.damageProtecton;
		if ((bool)constructionCollision)
		{
			constructionCollision.SetGrade(currentGrade);
		}
	}

	private void UpgradeToGrade(BuildingGrade.Enum i, BasePlayer player)
	{
		if (CanChangeToGrade(i, player))
		{
			ServerRPC("DoUpgradeToGrade", (int)i);
		}
	}

	private void GradeChangingOptions(ref List<Option> options, BasePlayer player)
	{
		if (blockDefinition.grades == null)
		{
			return;
		}
		for (int i = 0; i < blockDefinition.grades.Length; i++)
		{
			ConstructionGrade constructionGrade = blockDefinition.grades[i];
			if (!(constructionGrade == null) && i > (int)grade)
			{
				BuildingGrade.Enum iNewGrade = (BuildingGrade.Enum)i;
				Option item = default(Option);
				item.title = constructionGrade.gradeBase.upgradeMenu.name.token;
				item.desc = constructionGrade.gradeBase.upgradeMenu.description.token;
				item.iconSprite = constructionGrade.gradeBase.upgradeMenu.icon;
				item.order = constructionGrade.gradeBase.upgradeMenu.order;
				item.disabled = (!CanChangeToGrade(iNewGrade, player) || !CanAffordUpgrade(iNewGrade, player));
				item.function = delegate
				{
					UpgradeToGrade(iNewGrade, player);
				};
				options.Add(item);
			}
		}
	}

	private void UpdateSkin()
	{
		if (!(currentSkin != null) || currentSkin.buildingGrade != grade)
		{
			if (currentSkin != null)
			{
				UnityEngine.Object.Destroy(currentSkin.gameObject);
				currentSkin = null;
			}
			ConstructionSkin[] skins = blockDefinition.GetSkins();
			ConstructionSkin[] array = (from x in skins
				where x.buildingGrade == grade
				select x).ToArray();
			ConstructionSkin constructionSkin = null;
			if (array.Length > 0)
			{
				constructionSkin = array[(long)net.ID % (long)array.Length];
			}
			if (constructionSkin == null)
			{
				constructionSkin = skins.FirstOrDefault();
			}
			if (!(constructionSkin == null))
			{
				constructionSkin.gameObject.SetActive(value: false);
				GameObject gameObject = base.gameObject.InstantiateChild(constructionSkin.gameObject);
				currentSkin = gameObject.GetComponent<ConstructionSkin>();
				Model component = currentSkin.GetComponent<Model>();
				SetModel(component);
				gameObject.SetActive(value: true);
				OnSkinChanged();
			}
		}
	}

	public override float MaxHealth()
	{
		return currentGrade.maxHealth;
	}

	private void OnBlockHealthChanged(float newHealth)
	{
		if (!(currentSkin == null))
		{
			currentSkin.UpdateHealthOverlay(Mathf.Clamp01(newHealth / MaxHealth()));
		}
	}

	public void DrawHighlight()
	{
		if (!(currentSkin == null))
		{
			ConstructionRenderer[] componentsInChildren = currentSkin.GetComponentsInChildren<ConstructionRenderer>();
			ConstructionRenderer[] array = componentsInChildren;
			foreach (ConstructionRenderer constructionRenderer in array)
			{
				constructionRenderer.Highlight();
			}
		}
	}

	private bool CanRotate(BasePlayer player)
	{
		if (blockDefinition.grades == null)
		{
			return false;
		}
		if (!blockDefinition.canRotate)
		{
			return false;
		}
		if (player.HasPlayerFlag(BasePlayer.PlayerFlags.InBuildingPrivilege))
		{
			if (!player.HasPlayerFlag(BasePlayer.PlayerFlags.HasBuildingPrivilege))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void Rotation(BasePlayer player)
	{
		if (CanRotate(player))
		{
			ServerRPC("DoRotation");
		}
	}

	private void RotationOptions(ref List<Option> options, BasePlayer player)
	{
		if (blockDefinition.grades != null)
		{
			Option item = default(Option);
			item.title = "rotate";
			item.disabled = !CanRotate(player);
			item.icon = "rotate";
			item.desc = "rotate_building_desc";
			item.function = delegate
			{
				Rotation(player);
			};
			item.order = 101;
			options.Add(item);
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		Load(info.msg.buildingBlock);
		UpdateLayer();
	}

	internal void Load(ProtoBuf.BuildingBlock data)
	{
		if (data != null)
		{
			if (base.isClient && base.health != data.health)
			{
				OnBlockHealthChanged(data.health);
			}
			SetGrade((BuildingGrade.Enum)data.grade);
			base.health = data.health;
			cachedStability = data.stability;
		}
	}

	public override void InitShared()
	{
		constructionCollision = GetComponentInChildren<ConstructionCollision>();
	}

	public override void PostInitShared()
	{
		baseProtection = currentGrade.gradeBase.damageProtecton;
		grade = currentGrade.gradeBase.type;
		base.PostInitShared();
	}

	public override void Awake()
	{
		base.Awake();
	}

	protected void UpdateLayer()
	{
		int num = LayerMask.NameToLayer("Construction");
		if (base.gameObject.layer != num)
		{
			base.gameObject.layer = num;
			DontBecomeSolidWithPlayerInside.Register(base.gameObject);
		}
		if ((bool)constructionCollision)
		{
			constructionCollision.UpdateLayer(IsOpen());
		}
	}
}
