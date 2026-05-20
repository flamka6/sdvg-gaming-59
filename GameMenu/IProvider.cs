// DecompilerFi decompiler from Assembly-CSharp.dll class: GameMenu.IProvider
using UnityEngine;

namespace GameMenu
{
	public interface IProvider
	{
		Info GetMenuInformation(GameObject primaryObject, BasePlayer player);

		Option[] GetMenuItems(BasePlayer player);
	}
}
