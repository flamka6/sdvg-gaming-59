// DecompilerFi decompiler from Assembly-CSharp.dll class: GameMenu.Util
using UnityEngine;

namespace GameMenu
{
	public static class Util
	{
		public static Info GetInfo(GameObject obj, BasePlayer player)
		{
			IProvider provider = obj.GetComponentInParent<IProvider>();
			if (provider == null)
			{
				BaseEntity baseEntity = obj.ToBaseEntity();
				if (baseEntity == null)
				{
					return null;
				}
				provider = baseEntity.GetComponent<IProvider>();
				if (provider == null)
				{
					return null;
				}
			}
			return provider.GetMenuInformation(obj, player);
		}
	}
}
