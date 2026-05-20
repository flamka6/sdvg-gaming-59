// DecompilerFi decompiler from Assembly-CSharp.dll class: note
[Factory("note")]
public class note : ConsoleSystem
{
	[Client]
	public static void craft_add(Arg args)
	{
		int @int = args.GetInt(0);
		int int2 = args.GetInt(1);
		ItemDefinition itemDefinition = ItemManager.FindItemDefinition(int2);
		if (!(itemDefinition == null))
		{
			itemDefinition.CreateTask(@int);
		}
	}

	[Client]
	public static void craft_start(Arg args)
	{
		int @int = args.GetInt(0);
		float @float = args.GetFloat(1);
		ItemDefinition.Task.Find(@int)?.Start(@float);
	}

	[Client]
	public static void craft_done(Arg args)
	{
		int @int = args.GetInt(0);
		bool success = args.GetInt(1) == 1;
		ItemDefinition.Task.Find(@int)?.Finish(success);
	}

	[Client]
	public static void inv(Arg args)
	{
		int @int = args.GetInt(0);
		int int2 = args.GetInt(1);
		bool @bool = args.GetBool(2);
		ItemDefinition itemDefinition = ItemManager.FindItemDefinition(@int);
		if (!(itemDefinition == null))
		{
			NoticeArea.ItemPickUp(itemDefinition, int2, @bool);
		}
	}
}
