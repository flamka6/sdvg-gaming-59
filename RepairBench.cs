// DecompilerFi decompiler from Assembly-CSharp.dll class: RepairBench
public class RepairBench : StorageContainer
{
	public float maxConditionLostOnRepair = 0.2f;

	public void TryRepair()
	{
		ServerRPC("RepairItem");
	}

	public float GetRepairFraction(Item itemToRepair)
	{
		return 1f - itemToRepair.condition / itemToRepair.maxCondition;
	}

	public float RepairCostFraction(Item itemToRepair)
	{
		return GetRepairFraction(itemToRepair) * 0.5f;
	}
}
