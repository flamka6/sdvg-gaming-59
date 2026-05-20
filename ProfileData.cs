// DecompilerFi decompiler from Assembly-CSharp.dll class: ProfileData
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class ProfileData
{
	public string name;

	public string description;

	public List<float> history = new List<float>();

	public float last;

	public int lastFrame;

	internal Stopwatch sw = new Stopwatch();

	public ProfileData(string name, string description = "")
	{
		this.name = name;
		this.description = description;
	}

	public void Cycle()
	{
		if (lastFrame != Time.frameCount)
		{
			lastFrame = Time.frameCount;
			history.Add(last);
			if (history.Count > 1024)
			{
				history.RemoveAt(0);
			}
			last = 0f;
		}
	}

	public void Start()
	{
		if (!sw.IsRunning)
		{
			sw.Reset();
			sw.Start();
		}
	}

	public void Stop()
	{
		if (sw.IsRunning)
		{
			sw.Stop();
			float num = (float)sw.Elapsed.TotalMilliseconds;
			last += num;
		}
	}

	public float Average(int count)
	{
		count = Mathf.Min(count, history.Count);
		if (count == 0)
		{
			return 0f;
		}
		return history.GetRange(history.Count - count, count).Average();
	}

	public float Max(int count)
	{
		count = Mathf.Min(count, history.Count);
		if (count == 0)
		{
			return 0f;
		}
		return history.GetRange(history.Count - count, count).Max();
	}

	public float Min(int count)
	{
		count = Mathf.Min(count, history.Count);
		if (count == 0)
		{
			return 0f;
		}
		return history.GetRange(history.Count - count, count).Min();
	}
}
