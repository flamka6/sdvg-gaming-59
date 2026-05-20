// DecompilerFi decompiler from Assembly-CSharp.dll class: Hammer
using GameMenu;

public class Hammer : BaseMelee
{
	private BuildingBlock GetBuildingBlock()
	{
		return base.ownerPlayer.lookingAtEntity as BuildingBlock;
	}

	public override void Frame()
	{
		base.Frame();
		BuildingBlock buildingBlock = GetBuildingBlock();
		if (buildingBlock != null)
		{
			buildingBlock.DrawHighlight();
		}
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (base.ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_SECONDARY) && (base.ownerPlayer.CanBuild() || base.ownerPlayer.IsAdmin()))
		{
			OpenContextMenu();
		}
	}

	private void OpenContextMenu()
	{
		BuildingBlock buildingBlock = GetBuildingBlock();
		if (!(buildingBlock == null))
		{
			Option[] buildMenu = buildingBlock.GetBuildMenu(base.ownerPlayer);
			if (buildMenu.Length != 0)
			{
				ContextMenuUI.Open(buildMenu, ContextMenuUI.MenuType.RightClick);
			}
		}
	}

	public override bool CanHit(HitTest info)
	{
		if (info.HitEntity == null)
		{
			return false;
		}
		if (info.HitEntity is BasePlayer)
		{
			return false;
		}
		return info.HitEntity is BaseCombatEntity;
	}

	public override void DoAttackShared(HitInfo info)
	{
		BaseCombatEntity x = info.HitEntity as BaseCombatEntity;
		if (x != null)
		{
		}
		if (base.isServer)
		{
			Effect.server.ImpactEffect(info);
		}
		else
		{
			Effect.client.ImpactEffect(info);
		}
	}
}
