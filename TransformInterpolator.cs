// DecompilerFi decompiler from Assembly-CSharp.dll class: TransformInterpolator
using System.Collections.Generic;
using UnityEngine;

internal class TransformInterpolator
{
	public struct Entry
	{
		public float time;

		public Vector3 pos;

		public Quaternion rot;
	}

	private List<Entry> list = new List<Entry>();

	public Entry lastEntry;

	private float averageTimeSpace = 0.1f;

	public void Add(Entry e)
	{
		if (lastEntry.time > 0f)
		{
			float num = e.time - lastEntry.time;
			if (num < 1f && num > 0.1f)
			{
				averageTimeSpace = (averageTimeSpace + num) / 2f;
			}
			else
			{
				lastEntry.time = e.time - averageTimeSpace;
				list.Add(lastEntry);
			}
		}
		lastEntry = e;
		list.Add(e);
	}

	public void Cull(float beforeTime)
	{
		list.RemoveAll((Entry x) => x.time < beforeTime);
	}

	public float AverageTimeSpace()
	{
		return Mathf.Clamp(averageTimeSpace, 0.1f, 0.5f);
	}

	public Entry Query(float nowTime)
	{
		if (list.Count == 0)
		{
			return lastEntry;
		}
		Entry result = default(Entry);
		foreach (Entry item in list)
		{
			Entry current = item;
			if (current.time > nowTime)
			{
				if (result.time == 0f)
				{
					return current;
				}
				float t = Mathf.InverseLerp(result.time, current.time, nowTime);
				Entry result2 = default(Entry);
				result2.time = nowTime;
				result2.pos = Vector3.Lerp(result.pos, current.pos, t);
				result2.rot = Quaternion.Lerp(result.rot, current.rot, t);
				return result2;
			}
			result = current;
		}
		return result;
	}

	public void DebugDraw(float length, float nowTime, float spacing)
	{
		Entry entry = default(Entry);
		foreach (Entry item in list)
		{
			Entry current = item;
			if (entry.time != 0f)
			{
				DDraw.Line(entry.pos, current.pos, Color.white, length);
			}
			DDraw.Box(current.pos, 0.05f, Color.yellow, length);
			entry = current;
		}
		Entry entry2 = Query(nowTime);
		DDraw.Box(entry2.pos, 0.1f, Color.red, length);
		DDraw.Text(spacing.ToString("0.00"), entry2.pos, Color.white, length);
	}
}
