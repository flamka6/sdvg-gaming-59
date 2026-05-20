// DecompilerFi decompiler from Assembly-CSharp.dll class: ErrorLogger
using Facepunch;
using UnityEngine;

public static class ErrorLogger
{
	public static void Install()
	{
		Output.OnMessage += CaptureLog;
	}

	internal static void CaptureLog(string error, string stacktrace, LogType type)
	{
		if (type == LogType.Error || type == LogType.Exception)
		{
			MiniRaven miniRaven = new MiniRaven("8e56924bcc2645039359140b3f0082c0", "426610cabd404bc4b123660ae720bc78", "app.getsentry.com", "42403");
			miniRaven.ReportException(error, stacktrace);
		}
	}
}
