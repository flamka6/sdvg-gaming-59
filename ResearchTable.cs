// DecompilerFi decompiler from Assembly-CSharp.dll class: ResearchTable
using System;
using UnityEngine;

public class ResearchTable : StorageContainer
{
	[NonSerialized]
	private BasePlayer user;

	[NonSerialized]
	public float researchFinishedTime;

	public float researchCostFraction = 1f;

	public float researchDuration = 10f;

	public int requiredPaper = 10;

	public void TryResearch()
	{
		ServerRPC("DoResearch");
	}

	public bool IsResearching()
	{
		return HasFlag(Flags.On);
	}

	public float GetSuccessChance(Item item)
	{
		float num = 0.3f;
		if (!item.hasCondition)
		{
			return num;
		}
		float num2 = item.maxCondition / item.info.condition.max;
		return num * num2 * item.conditionNormalized;
	}

	public bool IsItemResearchable(Item item)
	{
		if (item.isBlueprint)
		{
			return false;
		}
		ItemBlueprint itemBlueprint = ItemManager.FindBlueprint(item.info);
		if (itemBlueprint == null || !itemBlueprint.isResearchable || itemBlueprint.defaultBlueprint)
		{
			return false;
		}
		return true;
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.researchTable != null)
		{
			researchFinishedTime = Time.realtimeSinceStartup + info.msg.researchTable.researchTimeLeft;
		}
	}
}
