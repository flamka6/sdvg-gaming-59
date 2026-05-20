// DecompilerFi decompiler from Assembly-CSharp.dll class: GlobalMessages
using System;

public class GlobalMessages
{
	public class Message
	{
		public string name;

		public Action action;

		public void Call()
		{
			if (action != null)
			{
				action();
			}
		}
	}

	public static Message onInventoryChanged = new Message
	{
		name = "onInventoryChanged"
	};
}
