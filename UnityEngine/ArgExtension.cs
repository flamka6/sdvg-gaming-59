// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.ArgExtension
namespace UnityEngine
{
	public static class ArgExtension
	{
		public static BasePlayer Player(this ConsoleSystem.Arg arg)
		{
			if (arg.connection == null)
			{
				return null;
			}
			return arg.connection.player as BasePlayer;
		}
	}
}
