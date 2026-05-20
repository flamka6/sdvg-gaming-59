// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseOven
[EntityMenuHost]
public class BaseOven : StorageContainer
{
	public enum TemperatureType
	{
		Normal,
		Warming,
		Cooking,
		Smelting
	}

	public TemperatureType temperature;

	public Menu.Option switchOnMenu;

	public Menu.Option switchOffMenu;

	public ItemAmount[] startupContents;

	public bool allowByproductCreation = true;

	[Menu("switchOnMenu")]
	[Menu.ShowIf("SwitchOn_ShowIf")]
	public void SwitchOn(BasePlayer player)
	{
		ServerRPC("SVSwitch", true);
	}

	public bool SwitchOn_ShowIf(BasePlayer player)
	{
		return !IsOn();
	}

	[Menu("switchOffMenu")]
	[Menu.ShowIf("SwitchOff_ShowIf")]
	public void SwitchOff(BasePlayer player)
	{
		ServerRPC("SVSwitch", false);
	}

	public bool SwitchOff_ShowIf(BasePlayer player)
	{
		return IsOn();
	}
}
