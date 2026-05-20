// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.EnumerableEx
using System.Collections.Generic;

namespace UnityEngine
{
	public static class EnumerableEx
	{
		public static T PickRandom<T>(this List<T> source)
		{
			return source[Random.Range(0, source.Count)];
		}
	}
}
