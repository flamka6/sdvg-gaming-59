// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseNPC
using ProtoBuf;
using UnityEngine;

public class BaseNPC : BaseCombatEntity
{
	public enum State
	{
		Normal,
		Sleeping,
		Eating,
		Winded,
		Afraid,
		Angry
	}

	public string modelPrefab;

	public string collisionPrefab;

	public float maxHealth = 100f;

	public NPCSteering steering;

	public NPCLocomotion locomotion;

	public NPCBody body;

	public NPCDiet diet;

	public NPCAttack attack;

	public NPCSleep sleep;

	public NPCRank rank;

	public string corpseEntity = "npc/animals/wolf_corpse";

	private State _state;

	public State state
	{
		get
		{
			return _state;
		}
		set
		{
			dirty = (dirty || _state != value);
			_state = value;
		}
	}

	public bool dirty
	{
		get;
		protected set;
	}

	public override void ClientInit(Entity info)
	{
		base.ClientInit(info);
		GameObject gameObject = GameManager.client.CreatePrefab(modelPrefab);
		model = gameObject.GetComponent<Model>();
		model.transform.parent = base.transform;
		model.transform.localRotation = Quaternion.identity;
		model.transform.localPosition = Vector3.zero;
		GameObject gameObject2 = GameManager.client.CreatePrefab(collisionPrefab);
		BaseEntityChild.Setup(gameObject2, this);
		BaseCollision component = gameObject2.GetComponent<BaseCollision>();
		component.transform.parent = model.transform;
		component.transform.localRotation = Quaternion.identity;
		component.transform.localPosition = Vector3.zero;
		component.Owner = this;
		component.model = model;
		component.Initialize();
	}

	internal override void DoClientDestroy()
	{
		base.DoClientDestroy();
	}

	public override void OnSignal(Signal signal)
	{
		base.OnSignal(signal);
		switch (signal)
		{
		case Signal.DryFire:
		case Signal.Reload:
		case Signal.Deploy:
			break;
		case Signal.Attack:
			model.Trigger("attack");
			break;
		case Signal.Flinch_Head:
		case Signal.Flinch_Chest:
		case Signal.Flinch_Stomache:
			model.Trigger("flinch");
			break;
		}
	}

	public override void PostNetworkUpdate()
	{
		base.PostNetworkUpdate();
		if ((bool)model && (bool)model.animator)
		{
			model.animator.SetFloat("state", (float)state);
		}
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseNPC != null)
		{
			state = (State)info.msg.baseNPC.state;
		}
	}
}
