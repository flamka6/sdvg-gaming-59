// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModConsumable
using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemModConsumable : MonoBehaviour
{
	[Serializable]
	public struct ConsumableEffect
	{
		public MetabolismAttribute.Type type;

		public float amount;

		public float time;
	}

	public List<ConsumableEffect> effects = new List<ConsumableEffect>();
}
