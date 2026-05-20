// DecompilerFi decompiler from Assembly-CSharp.dll class: LifeInfographicStat
using Facepunch;
using ProtoBuf;
using UnityEngine;
using UnityEngine.UI;

public class LifeInfographicStat : MonoBehaviour
{
	public enum DataType
	{
		None,
		AliveTime_Short,
		SleepingTime_Short,
		KillerName,
		KillerWeapon,
		AliveTime_Long
	}

	public DataType dataSource;

	private string GetText()
	{
		LifeInfographic componentInParent = GetComponentInParent<LifeInfographic>();
		if ((bool)componentInParent && componentInParent.life != null)
		{
			PlayerLifeStory life = componentInParent.life;
			switch (dataSource)
			{
			case DataType.AliveTime_Short:
				return Number.FormatSeconds((int)life.secondsAlive);
			case DataType.AliveTime_Long:
				return Number.FormatSecondsLong((int)life.secondsAlive);
			case DataType.SleepingTime_Short:
				return Number.FormatSeconds((int)life.secondsSleeping);
			case DataType.KillerName:
				return life.deathInfo.attackerName;
			case DataType.KillerWeapon:
				return life.deathInfo.inflictorName;
			}
		}
		return dataSource.ToString();
	}

	private void OnEnable()
	{
		InfographicUpdated();
	}

	private void InfographicUpdated()
	{
		Text component = GetComponent<Text>();
		if ((bool)component)
		{
			component.text = GetText();
		}
	}

	private void OnValidate()
	{
		InfographicUpdated();
	}
}
