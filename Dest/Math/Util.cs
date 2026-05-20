// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.Util
using System.Collections.Generic;

namespace Dest.Math
{
	public static class Util
	{
		public static void Shuffle<T>(this IList<T> collection)
		{
			Rand instance = Rand.Instance;
			int num = collection.Count;
			while (num > 1)
			{
				num--;
				int index = instance.NextInt(num + 1);
				T value = collection[index];
				collection[index] = collection[num];
				collection[num] = value;
			}
		}

		public static void Shuffle<T>(this IList<T> collection, Rand rand)
		{
			int num = collection.Count;
			while (num > 1)
			{
				num--;
				int index = rand.NextInt(num + 1);
				T value = collection[index];
				collection[index] = collection[num];
				collection[num] = value;
			}
		}

		public static void Shuffle<T>(this T[] collection)
		{
			Rand instance = Rand.Instance;
			int num = collection.Length;
			while (num > 1)
			{
				num--;
				int num2 = instance.NextInt(num + 1);
				T val = collection[num2];
				collection[num2] = collection[num];
				collection[num] = val;
			}
		}

		public static void Shuffle<T>(this T[] collection, Rand rand)
		{
			int num = collection.Length;
			while (num > 1)
			{
				num--;
				int num2 = rand.NextInt(num + 1);
				T val = collection[num2];
				collection[num2] = collection[num];
				collection[num] = val;
			}
		}
	}
}
