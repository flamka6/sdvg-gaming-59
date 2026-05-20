// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.List
using System.Collections.Generic;

namespace Facepunch
{
	public static class List
	{
		public static void CategorizeDifferences<T>(List<T> a, List<T> b, out List<T> added, out List<T> removed, out List<T> remained)
		{
			added = null;
			removed = null;
			remained = null;
			if (a != null && a.Count == 0)
			{
				a = null;
			}
			if (b != null && b.Count == 0)
			{
				b = null;
			}
			if (a == null && b == null)
			{
				return;
			}
			if (a == null)
			{
				added = new List<T>(b);
				return;
			}
			if (b == null)
			{
				removed = new List<T>(a);
				return;
			}
			added = new List<T>(b);
			removed = new List<T>(a);
			foreach (T item in b)
			{
				if (a.Contains(item))
				{
					if (remained == null)
					{
						remained = new List<T>();
					}
					remained.Add(item);
					added.Remove(item);
					removed.Remove(item);
				}
			}
			if (added.Count == 0)
			{
				added = null;
			}
			if (removed.Count == 0)
			{
				removed = null;
			}
		}
	}
}
