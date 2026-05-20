// DecompilerFi decompiler from Assembly-CSharp.dll class: MiniRaven
using JSON;
using Rust;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public class MiniRaven
{
	internal string publicKey;

	internal string secretKey;

	internal string host;

	internal string projectID;

	internal JSON.Object json;

	internal static float timerStart;

	internal static int reportSent;

	public MiniRaven(string in_publicKey, string in_secretKey, string in_host, string in_projectID)
	{
		publicKey = in_publicKey;
		secretKey = in_secretKey;
		host = in_host;
		projectID = in_projectID;
	}

	public void ReportException(string exception, string stacktrace)
	{
		if (timerStart < Time.realtimeSinceStartup - 60f)
		{
			timerStart = Time.realtimeSinceStartup;
			reportSent = 0;
		}
		if (reportSent >= 5 || exception.StartsWith("Trying to reload asset from disk that is not") || exception.StartsWith("Canvas element contains more than 65535 vertices") || exception.Contains("Oxide") || exception.Contains("IronPython") || stacktrace.Contains("IronPython") || exception.Contains("<RI.Hid>") || stacktrace.Contains("RectTransform.set_anchorMin") || stacktrace.Contains("Oxide"))
		{
			return;
		}
		stacktrace = CleanupStackTrace(stacktrace);
		exception = CleanString(exception);
		stacktrace = CleanString(stacktrace);
		if (!stacktrace.Contains("Oxide") && !stacktrace.Contains("NLua") && !stacktrace.Contains("pluton", CompareOptions.IgnoreCase) && !exception.Contains("pluton", CompareOptions.IgnoreCase))
		{
			reportSent++;
			json = new JSON.Object();
			AddTags();
			AddStackTrace(stacktrace.Split('\n'));
			string text = exception + "\n" + stacktrace;
			if (exception.Contains("Could not allocate memory") || exception.Contains("OutOfMemoryException"))
			{
				text = "Could not allocate memory";
				stacktrace = string.Empty;
			}
			if (exception.Contains("Cannot create FMOD::Sound"))
			{
				text = "Cannot create FMOD::Sound instance for resource [...]";
				stacktrace = string.Empty;
			}
			if (exception.Contains("Mismatched serialization in the builtin class"))
			{
				text = "Mismatched serialization in the builtin class [...]";
				stacktrace = string.Empty;
			}
			if (exception.Contains("ZlibException: Bad CRC32"))
			{
				text = "ZlibException: Bad CRC32";
				stacktrace = string.Empty;
			}
			if (exception.Contains("Unknown wire type:") || exception.Contains("InvalidDataException: Invalid field id: ") || stacktrace.Contains("SilentOrbit.ProtocolBuffers.ProtocolParser"))
			{
				text = "SilentOrbit.ProtocolBuffers.ProtocolParser error";
				stacktrace = string.Empty;
			}
			if (exception.Contains("Default audio device was changed, but the audio system failed to initialize it"))
			{
				text = "Default audio device was changed, but the audio system failed to initialize it";
				stacktrace = string.Empty;
			}
			json.Add("event_id", new Value(Guid.NewGuid().ToString()));
			json.Add("message", new Value(JsonString(text.Substring(0, Mathf.Min(text.Length, 256)))));
			json.Add("platform", "csharp");
			string s = json.ToString();
			WWW wWW = new WWW("https://" + host + "/api/" + projectID + "/store/", Encoding.ASCII.GetBytes(s), GetHeaders());
		}
	}

	private Dictionary<string, string> GetHeaders()
	{
		string text = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("X-Sentry-Auth", "Sentry sentry_version=5, sentry_client=MiniRaven/1.0, sentry_timestamp=" + text + ", sentry_key=" + publicKey + ", sentry_secret=" + secretKey);
		return dictionary;
	}

	private void AddTags()
	{
		JSON.Object @object = new JSON.Object();
		@object.Add("os", new Value(GetOS()));
		@object.Add("os-exact", new Value(JsonString(SystemInfo.operatingSystem)));
		@object.Add("memory", new Value(Mathf.RoundToInt(SystemInfo.systemMemorySize / 1024).ToString() + "gb"));
		@object.Add("cpu-brand", new Value(JsonString(GetCpuBrand())));
		@object.Add("cpu-exact", JsonString(SystemInfo.processorType));
		@object.Add("gpu-brand", new Value(JsonString(GetGpuBrand())));
		@object.Add("gpu-exact", JsonString(SystemInfo.graphicsDeviceName));
		@object.Add("gpu-memory", new Value(Mathf.RoundToInt(SystemInfo.graphicsMemorySize / 1024).ToString() + "gb"));
		@object.Add("architecture", GetArch());
		@object.Add("level", JsonString(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name));
		@object.Add("qualitylevel", QualitySettings.GetQualityLevel());
		@object.Add("protocol", Protocol.printable);
		@object.Add("quitting", (!Rust.Application.isQuitting) ? "no" : "yes");
		json.Add("tags", @object);
	}

	private static string JsonString(string str)
	{
		str = str.Replace("\\", "/");
		str = str.Replace("\n", "\\n");
		str = str.Replace("\r", "\\r");
		str = str.Replace("\t", "   ");
		return str;
	}

	private void AddStackTrace(string[] lines)
	{
		JSON.Object @object = new JSON.Object();
		for (int i = 0; i < Mathf.Min(lines.Length, 40); i++)
		{
			lines[i] = lines[i].Trim('\n', '\r', ' ');
			if (lines[i].Length > 0)
			{
				@object.Add("line_" + i.ToString("00"), new Value(JsonString(lines[i])));
			}
		}
		json.Add("extra", @object);
	}

	private string GetGpuBrand()
	{
		string text = SystemInfo.graphicsDeviceName.ToLower();
		if (text.Contains("nvidia"))
		{
			return "nvidia";
		}
		if (text.Contains("amd"))
		{
			return "amd";
		}
		if (text.Contains("intel"))
		{
			return "intel";
		}
		return "other";
	}

	private string GetCpuBrand()
	{
		string text = SystemInfo.processorType.ToLower();
		if (text.Contains("intel"))
		{
			if (text.Contains("i5"))
			{
				return "Intel I5";
			}
			if (text.Contains("i7"))
			{
				return "Intel I7";
			}
			return "Intel";
		}
		if (text.Contains("amd"))
		{
			return "AMD";
		}
		return "Unknown";
	}

	public static string GetOS()
	{
		return "windows";
	}

	public static string GetArch()
	{
		if (IntPtr.Size == 4)
		{
			return "x86";
		}
		return "x64";
	}

	internal static string CleanString(string str)
	{
		string oldValue = UnityEngine.Application.dataPath.ToLower();
		str = str.Replace(oldValue, "<DataPath>", StringComparison.CurrentCultureIgnoreCase);
		string fullPath = Path.GetFullPath(".");
		fullPath = fullPath.ToLower();
		str = str.Replace(fullPath, "<ProgramPath>", StringComparison.CurrentCultureIgnoreCase);
		return str;
	}

	internal static string CleanupStackTrace(string str)
	{
		if (str.Length > 4)
		{
			return str;
		}
		string text = StackTraceUtility.ExtractStackTrace();
		if (text.Length > 4)
		{
			return text.Trim();
		}
		string stackTrace = Environment.StackTrace;
		return stackTrace.Trim();
	}
}
