// DecompilerFi decompiler from Assembly-CSharp.dll class: ConVar
using UnityEngine;

public class ConVar
{
	public static string GetString(string strName, string strDefault = "")
	{
		ConsoleSystem.Command command = ConsoleSystem.Index.Find(strName);
		if (command == null)
		{
			return strDefault;
		}
		return command.GetString();
	}

	public static float GetFloat(string strName, float strDefault = 0f)
	{
		string @string = GetString(strName, string.Empty);
		if (@string.Length == 0)
		{
			return strDefault;
		}
		return @string.ToFloat();
	}

	public static int GetInt(string strName, int strDefault = 0)
	{
		return (int)GetFloat(strName, strDefault);
	}

	public static bool GetBool(string strName, bool strDefault = false)
	{
		string @string = GetString(strName, (!strDefault) ? bool.FalseString : bool.TrueString);
		return @string.ToBool();
	}
}
