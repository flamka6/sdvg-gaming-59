// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Visibility.Provider
using System.Collections.Generic;
using UnityEngine;

namespace Network.Visibility
{
	public interface Provider
	{
		void OnGroupAdded(Group group);

		bool IsInside(Group group, ref Vector3 vPos);

		Group GetGroup(ref Vector3 vPos);

		List<Group> GetVisibleFrom(Group group);
	}
}
