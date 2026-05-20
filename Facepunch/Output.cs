// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.Output
using System;
using UnityEngine;

namespace Facepunch
{
	public static class Output
	{
		public static bool installed;

		public static event Action<string, string, LogType> OnMessage;

		public static void Install()
		{
			if (!installed)
			{
				Application.logMessageReceived += LogHandler;
				installed = true;
			}
		}

		internal static void LogHandler(string log, string stacktrace, LogType type)
		{
			if (Output.OnMessage != null && !log.StartsWith("Skipped frame because GfxDevice") && !log.Contains("HandleD3DDeviceLost") && !log.Contains("ResetD3DDevice") && !log.Contains("dev->Reset") && !log.Contains("D3Dwindow device not lost anymore") && !log.Contains("group < 0xfff"))
			{
				Output.OnMessage(log, stacktrace, type);
			}
		}
	}
}
