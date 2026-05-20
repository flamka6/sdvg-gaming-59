// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleGlobal
using Facepunch;
using Rust;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Factory("global")]
public class ConsoleGlobal : ConsoleSystem
{
	[Admin]
	[Client]
	public static int developer;

	[Client]
	[Admin]
	public static bool safemode;

	[Admin]
	[Client]
	public static bool debugmode;

	[Client]
	[Saved]
	public static bool censornudity = true;

	[Client]
	[Admin]
	public static int perf;

	[Help("Leave the game", "")]
	[Client]
	[Admin]
	public static void quit(Arg args)
	{
		Run.Client.Normal("writecfg");
		UnityEngine.Debug.Log("Quitting");
		Rust.Application.Quit();
	}

	[Client]
	public static void writecfg(Arg arg)
	{
		string contents = ConsoleSystem.SaveToConfigString(bServer: false);
		if (!Directory.Exists("cfg"))
		{
			Directory.CreateDirectory("cfg");
		}
		File.WriteAllText("cfg/client.cfg", contents);
		arg.ReplyWith("Config Saved");
	}

	[Client]
	public static void readcfg(Arg arg)
	{
		if (File.Exists("cfg/client.cfg"))
		{
			string strFile = File.ReadAllText("cfg/client.cfg");
			Run.Client.File(default(RunOptions), strFile);
			arg.ReplyWith("Config Loaded");
		}
	}

	[Help("Print out performance data", "")]
	[Client]
	public static void clperf(Arg arg)
	{
		string empty = string.Empty;
		empty = empty + "\nCondModel Vectors: ".PadLeft(20) + BuildingBlock.conditionalModelNeighbourQueue.queueLength.ToString("N0");
		arg.ReplyWith(empty);
	}

	[Admin]
	[Client]
	public static void objects(Arg args)
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType<UnityEngine.Object>();
		string text = string.Empty;
		Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
		Dictionary<Type, int> dictionary2 = new Dictionary<Type, int>();
		UnityEngine.Object[] array2 = array;
		foreach (UnityEngine.Object @object in array2)
		{
			int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(@object);
			if (dictionary.ContainsKey(@object.GetType()))
			{
				Dictionary<Type, int> dictionary3;
				Dictionary<Type, int> dictionary4 = dictionary3 = dictionary;
				Type type;
				Type key = type = @object.GetType();
				int num = dictionary3[type];
				dictionary4[key] = num + 1;
			}
			else
			{
				dictionary.Add(@object.GetType(), 1);
			}
			if (dictionary2.ContainsKey(@object.GetType()))
			{
				Dictionary<Type, int> dictionary5;
				Dictionary<Type, int> dictionary6 = dictionary5 = dictionary2;
				Type type;
				Type key2 = type = @object.GetType();
				int num = dictionary5[type];
				dictionary6[key2] = num + runtimeMemorySize;
			}
			else
			{
				dictionary2.Add(@object.GetType(), runtimeMemorySize);
			}
		}
		IOrderedEnumerable<KeyValuePair<Type, int>> orderedEnumerable = from x in dictionary2
			orderby x.Value descending
			select x;
		foreach (KeyValuePair<Type, int> item in orderedEnumerable)
		{
			string text2 = text;
			text = text2 + dictionary[item.Key].ToString().PadLeft(10) + " " + Number.FormatMemory(item.Value).PadLeft(15) + "\t" + item.Key + "\n";
		}
		args.ReplyWith(text);
	}

	[Admin]
	[Client]
	public static void textures(Arg args)
	{
		Texture[] array = UnityEngine.Object.FindObjectsOfType<Texture>();
		string text = string.Empty;
		Texture[] array2 = array;
		foreach (Texture texture in array2)
		{
			string text2 = Number.FormatMemory(UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(texture));
			string text3 = text;
			text = text3 + texture.ToString().PadRight(30) + texture.name.PadRight(30) + text2 + "\n";
		}
		args.ReplyWith(text);
	}

	[Admin]
	[Client]
	public static void colliders(Arg args)
	{
		int num = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
			where x.enabled
			select x).Count();
		int num2 = (from x in UnityEngine.Object.FindObjectsOfType<Collider>()
			where !x.enabled
			select x).Count();
		string strValue = num + " colliders enabled, " + num2 + " disabled";
		args.ReplyWith(strValue);
	}

	[Client]
	[Admin]
	public static void error(Arg args)
	{
		GameObject gameObject = null;
		gameObject.transform.position = Vector3.zero;
	}

	[Client]
	[Admin]
	public static void queue(Arg args)
	{
		string empty = string.Empty;
		empty = empty + "conditionalModelNeighbour:\t" + BuildingBlock.conditionalModelNeighbourQueue.Info() + "\n";
		args.ReplyWith(empty);
	}
}
