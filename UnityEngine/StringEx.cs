// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.StringEx
using System;
using System.Globalization;

namespace UnityEngine
{
	public static class StringEx
	{
		public static string Replace(this string originalString, string oldValue, string newValue, StringComparison comparisonType)
		{
			int startIndex = 0;
			while (true)
			{
				startIndex = originalString.IndexOf(oldValue, startIndex, comparisonType);
				if (startIndex == -1)
				{
					break;
				}
				originalString = originalString.Substring(0, startIndex) + newValue + originalString.Substring(startIndex + oldValue.Length);
				startIndex += newValue.Length;
			}
			return originalString;
		}

		public static bool Contains(this string haystack, string needle, CompareOptions options)
		{
			return CultureInfo.InvariantCulture.CompareInfo.IndexOf(haystack, needle, options) >= 0;
		}
	}
}
