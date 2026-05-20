// DecompilerFi decompiler from Assembly-CSharp.dll class: TimeWarning
using System;
using System.Diagnostics;
using UnityEngine;

public class TimeWarning : IDisposable
{
	internal Stopwatch stopwatch;

	internal string warningName;

	internal double warningMS;

	public TimeWarning(string name, float maxSeconds = 0.1f)
	{
		warningName = name;
		warningMS = maxSeconds * 1000f;
		stopwatch = Stopwatch.StartNew();
	}

	public TimeWarning(string name, long maxMilliseconds)
	{
		warningName = name;
		warningMS = maxMilliseconds;
		stopwatch = Stopwatch.StartNew();
	}

	void IDisposable.Dispose()
	{
		if (!(stopwatch.Elapsed.TotalMilliseconds < warningMS))
		{
			UnityEngine.Debug.LogWarning("TimeWarning: " + warningName + " took " + stopwatch.Elapsed.TotalSeconds.ToString("0.00") + " seconds (" + stopwatch.Elapsed.TotalMilliseconds.ToString("0") + "ms)");
		}
	}
}
