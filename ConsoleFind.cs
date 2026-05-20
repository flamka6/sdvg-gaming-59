// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleFind
using System.Collections.Generic;

[Factory("global")]
internal class ConsoleFind : ConsoleSystem
{
	[Client]
	[User]
	[Admin]
	[Help("Search for a command", "string Name")]
	public static void find(Arg arg)
	{
		if (arg.HasArgs())
		{
			string str = arg.GetString(0, string.Empty);
			List<Command> all = Index.GetAll();
			List<Command> list = all.FindAll((Command x) => x.description.Contains(str) || x.namefull.Contains(str) || x.arguments.Contains(str));
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (Command item in list)
			{
				if (item.isCommand)
				{
					string arg2 = $"{item.namefull}( {item.arguments} )";
					text2 += $" {arg2} {item.description}\n";
				}
				else
				{
					text += $" {item.namefull.PadRight(24)} {item.description} ({item.GetString()})\n";
				}
			}
			arg.ReplyWith("Variables:\n" + text + "\nCommands:\n" + text2);
		}
	}
}
