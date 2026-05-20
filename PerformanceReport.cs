// DecompilerFi decompiler from Assembly-CSharp.dll class: PerformanceReport
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Cloud.Analytics;

public class PerformanceReport : MonoBehaviour
{
	internal float frameCount;

	internal Stopwatch lastFrameReset = new Stopwatch();

	private void Start()
	{
		InvokeRepeating("RunReport", 300f, 300f);
		Invoke("StatsReset", 180f);
		frameCount = 0f;
		lastFrameReset.Reset();
		lastFrameReset.Start();
	}

	private void Update()
	{
		frameCount += 1f;
	}

	private string OperatingSystem()
	{
		return "windows";
	}

	private string Architecture()
	{
		if (IntPtr.Size == 4)
		{
			return "_x86";
		}
		return "_x64";
	}

	private void StatsReset()
	{
		lastFrameReset.Reset();
		lastFrameReset.Start();
		frameCount = 0f;
	}

	private void RunReport()
	{
		UnityEngine.Debug.Log("Reporting Performance Data " + base.gameObject.name);
		float num = (float)((double)frameCount / lastFrameReset.Elapsed.TotalSeconds);
		StatsReset();
		try
		{
			UnityAnalytics.CustomEvent("perf", new Dictionary<string, object>
			{
				{
					"framerate",
					(int)num
				}
			});
			UnityAnalytics.CustomEvent("timings", new Dictionary<string, object>
			{
				{
					"framerate",
					Performance.frameRate
				},
				{
					"cycle",
					Performance.AverageCycle(512)
				},
				{
					"rendering",
					Performance.AverageRendering(512)
				},
				{
					"logic",
					Performance.AverageLogic(512)
				},
				{
					"l_phys",
					Performance.AveragePhysics(512)
				},
				{
					"l_anim",
					Performance.AverageAnimation(512)
				},
				{
					"l_upda",
					Performance.AverageUpdate(512)
				},
				{
					"l_late",
					Performance.AverageLateUpdate(512)
				},
				{
					"l_skin",
					Performance.AverageSkinningAndAudio(512)
				}
			});
			UnityAnalytics.CustomEvent("cameras", new Dictionary<string, object>
			{
				{
					"main_totl",
					CameraProfiler.Get(CameraProfiler.Category.Main).profileTotal.Average(512)
				},
				{
					"main_cull",
					CameraProfiler.Get(CameraProfiler.Category.Main).profileCull.Average(512)
				},
				{
					"main_rndr",
					CameraProfiler.Get(CameraProfiler.Category.Main).profileRender.Average(512)
				},
				{
					"main_efcs",
					CameraProfiler.Get(CameraProfiler.Category.Main).profileImageEffects.Average(512)
				},
				{
					"efcs_totl",
					CameraProfiler.Get(CameraProfiler.Category.Effect).profileTotal.Average(512)
				},
				{
					"efcs_cull",
					CameraProfiler.Get(CameraProfiler.Category.Effect).profileCull.Average(512)
				},
				{
					"efcs_rndr",
					CameraProfiler.Get(CameraProfiler.Category.Effect).profileRender.Average(512)
				},
				{
					"efcs_efcs",
					CameraProfiler.Get(CameraProfiler.Category.Effect).profileImageEffects.Average(512)
				}
			});
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning("UnityAnalytics Error: " + ex.Message);
		}
	}
}
