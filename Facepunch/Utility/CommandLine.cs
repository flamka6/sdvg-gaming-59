// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.Utility.CommandLine
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facepunch.Utility
{
	public static class CommandLine
	{
		private static bool initialized = false;

		private static string commandline = string.Empty;

		private static Dictionary<string, string> switches = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		public static void Force(string val)
		{
			commandline = val;
			initialized = false;
		}

		private static void Initalize()
		{
			if (initialized)
			{
				return;
			}
			initialized = true;
			if (commandline == string.Empty)
			{
				string[] commandLineArgs = Environment.GetCommandLineArgs();
				string[] array = commandLineArgs;
				foreach (string str in array)
				{
					commandline = commandline + "\"" + str + "\" ";
				}
			}
			if (commandline == string.Empty)
			{
				return;
			}
			string text = string.Empty;
			string[] array2 = commandline.SplitQuotesStrings();
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				if (text2.Length == 0)
				{
					continue;
				}
				if (text2[0] == '-' || text2[0] == '+')
				{
					if (text != string.Empty && !switches.ContainsKey(text))
					{
						switches.Add(text, string.Empty);
					}
					text = text2;
				}
				else if (text != string.Empty)
				{
					if (!switches.ContainsKey(text))
					{
						switches.Add(text, text2);
					}
					text = string.Empty;
				}
			}
			if (text != string.Empty && !switches.ContainsKey(text))
			{
				switches.Add(text, string.Empty);
			}
		}

		public static bool HasSwitch(string strName)
		{
			Initalize();
			return switches.ContainsKey(strName);
		}

		public static string GetSwitch(string strName, string strDefault)
		{
			Initalize();
			string value = string.Empty;
			if (!switches.TryGetValue(strName, out value))
			{
				return strDefault;
			}
			return value;
		}

		public static int GetSwitchInt(string strName, int iDefault)
		{
			Initalize();
			string value = string.Empty;
			if (!switches.TryGetValue(strName, out value))
			{
				return iDefault;
			}
			int result = iDefault;
			if (!int.TryParse(value, out result))
			{
				return iDefault;
			}
			return result;
		}

		public static Dictionary<string, string> GetSwitches()
		{
			Initalize();
			return switches;
		}
	}
}
