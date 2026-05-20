// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerMetabolism
using ProtoBuf;
using UnityEngine;

public class PlayerMetabolism : BaseMetabolism<BasePlayer>
{
	public MetabolismAttribute temperature = new MetabolismAttribute();

	public MetabolismAttribute poison = new MetabolismAttribute();

	public MetabolismAttribute radiation_level = new MetabolismAttribute();

	public MetabolismAttribute radiation_poison = new MetabolismAttribute();

	public MetabolismAttribute wetness = new MetabolismAttribute();

	public MetabolismAttribute dirtyness = new MetabolismAttribute();

	public MetabolismAttribute oxygen = new MetabolismAttribute();

	public MetabolismAttribute bleeding = new MetabolismAttribute();

	public MetabolismAttribute comfort = new MetabolismAttribute();

	public MetabolismAttribute pending_health = new MetabolismAttribute();

	public bool isDirty;

	private float lastConsumeTime;

	public override void Reset()
	{
		base.Reset();
		poison.Reset();
		radiation_level.Reset();
		radiation_poison.Reset();
		temperature.Reset();
		oxygen.Reset();
		bleeding.Reset();
		wetness.Reset();
		dirtyness.Reset();
		comfort.Reset();
		pending_health.Reset();
		lastConsumeTime = float.NegativeInfinity;
		isDirty = true;
	}

	public bool CanConsume()
	{
		return Time.time - lastConsumeTime > 1f;
	}

	public void MarkConsumption()
	{
		lastConsumeTime = Time.time;
	}

	public void ClientInit(BasePlayer owner)
	{
		Reset();
		base.owner = owner;
	}

	[BaseEntity.RPC_Client]
	public void UpdateMetabolism(BaseEntity.RPCMessage packet)
	{
		ProtoBuf.PlayerMetabolism s = ProtoBuf.PlayerMetabolism.Deserialize(packet.read.BytesWithSize());
		Load(s);
	}

	public ProtoBuf.PlayerMetabolism Save()
	{
		ProtoBuf.PlayerMetabolism playerMetabolism = new ProtoBuf.PlayerMetabolism();
		playerMetabolism.calories = calories.value;
		playerMetabolism.hydration = hydration.value;
		playerMetabolism.heartrate = heartrate.value;
		playerMetabolism.temperature = temperature.value;
		playerMetabolism.radiation_level = radiation_level.value;
		playerMetabolism.radiation_poisoning = radiation_poison.value;
		playerMetabolism.wetness = wetness.value;
		playerMetabolism.dirtyness = dirtyness.value;
		playerMetabolism.oxygen = oxygen.value;
		playerMetabolism.bleeding = bleeding.value;
		playerMetabolism.comfort = comfort.value;
		playerMetabolism.pending_health = pending_health.value;
		if ((bool)owner)
		{
			playerMetabolism.health = owner.Health();
		}
		return playerMetabolism;
	}

	public void Load(ProtoBuf.PlayerMetabolism s)
	{
		calories.value = s.calories;
		hydration.value = s.hydration;
		heartrate.value = s.heartrate;
		temperature.value = s.temperature;
		radiation_level.value = s.radiation_level;
		radiation_poison.value = s.radiation_poisoning;
		wetness.value = s.wetness;
		dirtyness.value = s.dirtyness;
		oxygen.value = s.oxygen;
		bleeding.value = s.bleeding;
		comfort.value = s.comfort;
		pending_health.value = s.pending_health;
		if ((bool)owner)
		{
			owner.health = s.health;
		}
	}

	public override MetabolismAttribute FindAttribute(MetabolismAttribute.Type type)
	{
		switch (type)
		{
		case MetabolismAttribute.Type.Poison:
			return poison;
		case MetabolismAttribute.Type.Bleeding:
			return bleeding;
		case MetabolismAttribute.Type.Radiation:
			return radiation_poison;
		case MetabolismAttribute.Type.HealthOverTime:
			return pending_health;
		default:
			return base.FindAttribute(type);
		}
	}
}
