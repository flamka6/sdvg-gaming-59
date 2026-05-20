// DecompilerFi decompiler from Assembly-CSharp.dll class: Rust.Steam.SteamGroups
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Rust.Steam
{
	public static class SteamGroups
	{
		public class Group
		{
			public ulong steamid;
		}

		public static List<Group> groupList = new List<Group>();

		public static void Init()
		{
			groupList.Clear();
			int num = SteamGroup_GetCount();
			for (int i = 0; i < num; i++)
			{
				Group group = new Group();
				group.steamid = SteamGroup_GetSteamID(i);
				groupList.Add(group);
			}
		}

		public static bool MemberOf(ulong iGroupID)
		{
			return groupList.Any((Group item) => item.steamid == iGroupID);
		}

		[DllImport("librust")]
		private static extern int SteamGroup_GetCount();

		[DllImport("librust")]
		private static extern ulong SteamGroup_GetSteamID(int iCount);
	}
}
