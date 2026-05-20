// DecompilerFi decompiler from Assembly-CSharp.dll class: Rust.DamageTypeList
using System.Collections.Generic;

namespace Rust
{
	public class DamageTypeList
	{
		public float[] types = new float[20];

		public void Set(DamageType index, float amount)
		{
			types[(int)index] = amount;
		}

		public float Get(DamageType index)
		{
			return types[(int)index];
		}

		public void Add(DamageType index, float amount)
		{
			Set(index, Get(index) + amount);
		}

		public void Scale(DamageType index, float amount)
		{
			Set(index, Get(index) * amount);
		}

		public bool Has(DamageType index)
		{
			return Get(index) > 0f;
		}

		public float Total()
		{
			float num = 0f;
			float[] array = types;
			foreach (float num2 in array)
			{
				num += num2;
			}
			return num;
		}

		public void Add(List<DamageTypeEntry> entries)
		{
			foreach (DamageTypeEntry entry in entries)
			{
				Add(entry.type, entry.amount);
			}
		}

		public void ScaleAll(float amount)
		{
			for (int i = 0; i < types.Length; i++)
			{
				Scale((DamageType)i, amount);
			}
		}

		public DamageType GetMajorityDamageType()
		{
			int result = 0;
			float num = 0f;
			for (int i = 0; i < types.Length; i++)
			{
				if (!(types[i] < num))
				{
					result = i;
					num = types[i];
				}
			}
			return (DamageType)result;
		}

		public bool IsMeleeType()
		{
			DamageType majorityDamageType = GetMajorityDamageType();
			return majorityDamageType == DamageType.Blunt || majorityDamageType == DamageType.Slash || majorityDamageType == DamageType.Stab;
		}

		public bool IsBleedCausing()
		{
			DamageType majorityDamageType = GetMajorityDamageType();
			return majorityDamageType == DamageType.Bite || majorityDamageType == DamageType.Slash || majorityDamageType == DamageType.Stab || majorityDamageType == DamageType.Bullet;
		}
	}
}
