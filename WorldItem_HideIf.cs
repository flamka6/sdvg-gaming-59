// DecompilerFi decompiler from Assembly-CSharp.dll class: WorldItem_HideIf
using System;
using UnityEngine;

[Obsolete]
public class WorldItem_HideIf : EntityComponent<BaseEntity>
{
	public bool ifOwnedByLocalPlayer;

	public bool ifInFirstPersonMode;

	public Material overrideMaterial;

	public GameObject[] disableGameObjects;

	protected bool lastHidden;

	public void Update()
	{
		if (!(base.baseEntity == null))
		{
			try
			{
				Item item = base.baseEntity.GetItem();
				if (item == null)
				{
					bool flag = ShouldHide();
					if (lastHidden != flag)
					{
						lastHidden = flag;
						if (flag)
						{
							MaterialReplacement.ReplaceRecursive(base.gameObject, overrideMaterial);
						}
						else
						{
							MaterialReplacement.Reset(base.gameObject);
						}
						if (disableGameObjects != null)
						{
							GameObject[] array = disableGameObjects;
							foreach (GameObject gameObject in array)
							{
								gameObject.SetActive(!flag);
							}
						}
					}
				}
			}
			finally
			{
			}
		}
	}

	public bool ShouldHide()
	{
		BaseEntity parentEntity = base.baseEntity.GetParentEntity();
		BasePlayer basePlayer = (!parentEntity) ? null : parentEntity.ToPlayer();
		if (ifOwnedByLocalPlayer)
		{
			if (basePlayer == null)
			{
				return false;
			}
			if (!basePlayer.IsLocalPlayer())
			{
				return false;
			}
		}
		if (ifInFirstPersonMode)
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return false;
			}
			if (BasePlayer.LocalPlayer.currentViewMode != 0)
			{
				return false;
			}
		}
		return true;
	}
}
