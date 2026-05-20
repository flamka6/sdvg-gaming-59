// DecompilerFi decompiler from Assembly-CSharp.dll class: BuildingPrivlidge
using ProtoBuf;
using System.Collections.Generic;
using System.Linq;

[EntityMenuHost]
public class BuildingPrivlidge : BaseCombatEntity
{
	public List<PlayerNameID> authorizedPlayers = new List<PlayerNameID>();

	public bool IsAuthed(BasePlayer player)
	{
		return authorizedPlayers.Any((PlayerNameID x) => x.userid == player.userID);
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		authorizedPlayers.Clear();
		if (info.msg.buildingPrivilege != null && info.msg.buildingPrivilege.users != null)
		{
			authorizedPlayers = info.msg.buildingPrivilege.users;
		}
	}

	[Menu("buildingpriv_authorize", "Authorize", "")]
	[Menu.Description("buildingpriv_authorize_desc", "Add yourself to this cupboards list so you can build within its radius.")]
	[Menu.ShowIf("MenuAuthorize_ShowIf")]
	[Menu.Icon("authorize")]
	public void MenuAuthorize(BasePlayer player)
	{
		ServerRPC("AddSelfAuthorize");
	}

	public bool MenuAuthorize_ShowIf(BasePlayer player)
	{
		return !IsAuthed(player);
	}

	[Menu.Description("buildingpriv_deauthorize_desc", "Remove yourself from this cupboards list. You won't be able to build within its radius.")]
	[Menu.Icon("deauthorize")]
	[Menu.ShowIf("MenuDeauthorize_ShowIf")]
	[Menu("buildingpriv_deauthorize", "Deauthorize", "")]
	public void MenuDeauthorize(BasePlayer player)
	{
		ServerRPC("RemoveSelfAuthorize");
	}

	public bool MenuDeauthorize_ShowIf(BasePlayer player)
	{
		return IsAuthed(player);
	}

	[Menu("buildingpriv_clear", "Clear Authorized List", "")]
	[Menu.Description("buildingpriv_clear_desc", "Clear the authorized list, no-one will be able to build in this cupboards radius")]
	[Menu.Icon("clear_list")]
	public void MenuClearList(BasePlayer player)
	{
		ServerRPC("ClearList");
	}
}
