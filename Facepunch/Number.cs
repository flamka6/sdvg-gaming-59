// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.Number
using UnityEngine;

namespace Facepunch
{
	public static class Number
	{
		public static string FormatMemory(long i)
		{
			double num = i;
			string str;
			if (i >= 1152921504606846976L)
			{
				str = "eb";
				num = i >> 50;
			}
			else if (i >= 1125899906842624L)
			{
				str = "pb";
				num = i >> 40;
			}
			else if (i >= 1099511627776L)
			{
				str = "tb";
				num = i >> 30;
			}
			else if (i >= 1073741824)
			{
				str = "gb";
				num = i >> 20;
			}
			else if (i >= 1048576)
			{
				str = "mb";
				num = i >> 10;
			}
			else
			{
				if (i < 1024)
				{
					return i.ToString("0b");
				}
				str = "kb";
				num = i;
			}
			return (num / 1024.0).ToString("0.00") + str;
		}

		public static string FormatMemory(ulong i)
		{
			return FormatMemory((long)i);
		}

		public static string FormatMemory(int i)
		{
			return FormatMemory((long)i);
		}

		public static string FormatMemoryShort(long i)
		{
			double num = i;
			string str;
			if (i >= 1152921504606846976L)
			{
				str = "eb";
				num = i >> 50;
			}
			else if (i >= 1125899906842624L)
			{
				str = "pb";
				num = i >> 40;
			}
			else if (i >= 1099511627776L)
			{
				str = "tb";
				num = i >> 30;
			}
			else if (i >= 1073741824)
			{
				str = "gb";
				num = i >> 20;
			}
			else if (i >= 1048576)
			{
				str = "mb";
				num = i >> 10;
			}
			else
			{
				if (i < 1024)
				{
					return i.ToString("0b");
				}
				str = "kb";
				num = i;
			}
			return (num / 1024.0).ToString("0") + str;
		}

		public static string FormatMemoryShort(ulong i)
		{
			return FormatMemoryShort((long)i);
		}

		public static string FormatMemoryShort(int i)
		{
			return FormatMemoryShort((long)i);
		}

		public static string FormatSeconds(int s)
		{
			int num = Mathf.FloorToInt((float)s / 60f);
			int num2 = Mathf.FloorToInt((float)num / 60f);
			int num3 = Mathf.FloorToInt((float)num2 / 24f);
			int num4 = Mathf.FloorToInt((float)num3 / 7f);
			if (s < 60)
			{
				return $"{s}s";
			}
			if (num < 60)
			{
				return string.Format("{1}m{0}s", s % 60, num, num2, num3, num4);
			}
			if (num2 < 48)
			{
				return string.Format("{2}h{1}m{0}s", s % 60, num % 60, num2, num3, num4);
			}
			if (num3 < 7)
			{
				return string.Format("{3}d{2}h{1}m{0}s", s % 60, num % 60, num2 % 24, num3 % 7, num4);
			}
			return string.Format("{4}w{3}d{2}h{1}m{0}s", s % 60, num % 60, num2 % 24, num3 % 7, num4);
		}

		public static string FormatSecondsLong(int s)
		{
			int num = Mathf.FloorToInt((float)s / 60f);
			int num2 = Mathf.FloorToInt((float)num / 60f);
			int num3 = Mathf.FloorToInt((float)num2 / 24f);
			int num4 = Mathf.FloorToInt((float)num3 / 7f);
			if (s < 60)
			{
				return $"{s} seconds";
			}
			if (num < 60)
			{
				return string.Format("{1} minutes, {0} seconds", s % 60, num, num2, num3, num4);
			}
			if (num2 < 48)
			{
				return string.Format("{2} hours and {1} minutes", s % 60, num % 60, num2, num3, num4);
			}
			if (num3 < 7)
			{
				return string.Format("{3} days, {2} hours and {1} minutes", s % 60, num % 60, num2 % 24, num3 % 7, num4);
			}
			return string.Format("{3} days, {2} hours and {1} minutes", s % 60, num % 60, num2 % 24, num3, num4);
		}
	}
}
