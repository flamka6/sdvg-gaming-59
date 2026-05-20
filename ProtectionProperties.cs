// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtectionProperties
using Rust;
using UnityEngine;

public class ProtectionProperties : ScriptableObject
{
	public float density = 1f;

	[ArrayIndexIsEnumRanged(enumType = typeof(DamageType), min = -4f, max = 1f)]
	public float[] amounts = new float[20];

	public void OnValidate()
	{
		if (amounts.Length < 20)
		{
			float[] array = new float[20];
			for (int i = 0; i < amounts.Length && i < array.Length; i++)
			{
				array[i] = amounts[i];
			}
			amounts = array;
		}
	}

	public void Clear()
	{
		for (int i = 0; i < amounts.Length; i++)
		{
			amounts[i] = 0f;
		}
	}

	public void Add(DamageType index, float amount)
	{
		amounts[(int)index] += amount;
	}

	public void Add(ProtectionProperties other, float scale)
	{
		for (int i = 0; i < Mathf.Min(other.amounts.Length, amounts.Length); i++)
		{
			amounts[i] += other.amounts[i] * scale;
		}
	}

	public void Scale(DamageTypeList damageList)
	{
		for (int i = 0; i < amounts.Length; i++)
		{
			if (amounts[i] != 0f)
			{
				damageList.Scale((DamageType)i, 1f - amounts[i]);
			}
		}
	}
}
