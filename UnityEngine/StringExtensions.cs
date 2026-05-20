// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.StringExtensions
using System;
using System.Text.RegularExpressions;

namespace UnityEngine
{
	public static class StringExtensions
	{
		public static byte[] GetBytes(this string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		public static string GetString(this byte[] bytes)
		{
			char[] array = new char[bytes.Length / 2];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			return new string(array);
		}

		public static string QuoteSafe(this string str)
		{
			str = str.Replace("\"", "\\\"");
			str = str.TrimEnd('\\');
			return "\"" + str + "\"";
		}

		public static string[] SplitQuotesStrings(this string input)
		{
			input = input.Replace("\\\"", "&qute;");
			Regex regex = new Regex("\"([^\"]+)\"|'([^']+)'|\\S+");
			MatchCollection matchCollection = regex.Matches(input);
			string[] array = new string[matchCollection.Count];
			for (int i = 0; i < matchCollection.Count; i++)
			{
				array[i] = matchCollection[i].Groups[0].Value.Trim(' ', '"');
				array[i] = array[i].Replace("&qute;", "\"");
			}
			return array;
		}

		public static decimal ToDecimal(this string str)
		{
			decimal result = 0m;
			decimal.TryParse(str, out result);
			return result;
		}

		public static float ToFloat(this string str)
		{
			return (float)str.ToDecimal();
		}

		public static int ToInt(this string str)
		{
			decimal num = str.ToDecimal();
			return (num <= -2147483648m) ? int.MinValue : ((!(num >= 2147483647m)) ? ((int)num) : int.MaxValue);
		}

		public static bool ToBool(this string str)
		{
			if (str == null)
			{
				return false;
			}
			if (str == "1")
			{
				return true;
			}
			str = str.Trim();
			str = str.ToLower();
			if (str == "true")
			{
				return true;
			}
			if (str == "t")
			{
				return true;
			}
			if (str == "yes")
			{
				return true;
			}
			if (str == "y")
			{
				return true;
			}
			return false;
		}

		public static Vector3 ToVector3(this string str)
		{
			Vector3 result = default(Vector3);
			string[] array = str.Split(',');
			if (array.Length != 3)
			{
				return result;
			}
			result.x = array[0].ToFloat();
			result.y = array[1].ToFloat();
			result.z = array[2].ToFloat();
			return result;
		}

		public static Color ToColor(this string str)
		{
			Color result = new Color(1f, 1f, 1f, 1f);
			string[] array = str.Split(',');
			if (array.Length != 3 && array.Length != 4)
			{
				return result;
			}
			result.r = array[0].ToFloat();
			result.g = array[1].ToFloat();
			result.b = array[2].ToFloat();
			if (array.Length == 4)
			{
				result.a = array[3].ToFloat();
			}
			return result;
		}
	}
}
