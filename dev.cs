// DecompilerFi decompiler from Assembly-CSharp.dll class: dev
using Facepunch.Utility;
using UnityEngine;

[Factory("dev")]
public class dev : ConsoleSystem
{
	[Saved]
	[Client]
	public static bool netgraph;

	private static bool enabled => CommandLine.HasSwitch("-dev");

	[Client]
	public static int shaderlod
	{
		get
		{
			return Shader.globalMaximumLOD;
		}
		set
		{
			if (enabled)
			{
				Shader.globalMaximumLOD = value;
			}
		}
	}

	[Client]
	public static void showlayer(Arg arg)
	{
		if (enabled)
		{
			string @string = arg.GetString(0, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				Camera.main.cullingMask |= LayerMask.GetMask(@string);
			}
		}
	}

	[Client]
	public static void hidelayer(Arg arg)
	{
		if (enabled)
		{
			string @string = arg.GetString(0, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				Camera.main.cullingMask &= ~LayerMask.GetMask(@string);
			}
		}
	}

	[Client]
	public static void togglelayer(Arg arg)
	{
		if (enabled)
		{
			string @string = arg.GetString(0, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				Camera.main.cullingMask ^= LayerMask.GetMask(@string);
			}
		}
	}

	[Client]
	public static void culling(Arg arg)
	{
		if (!enabled)
		{
			return;
		}
		string @string = arg.GetString(0, string.Empty);
		float @float = arg.GetFloat(1, -1f);
		if (!(@float < 0f))
		{
			int num = LayerMask.NameToLayer(@string);
			if (num >= 0)
			{
				float[] layerCullDistances = Camera.main.layerCullDistances;
				layerCullDistances[num] = @float;
				Camera.main.layerCullDistances = layerCullDistances;
			}
		}
	}

	[Client]
	public static void sampling(Arg arg)
	{
		if (!enabled)
		{
			return;
		}
		float @float = arg.GetFloat(0, -1f);
		if (!(@float <= 0f))
		{
			Supersampling component = Camera.main.GetComponent<Supersampling>();
			if ((bool)component)
			{
				component.Sampling = @float;
				component.CheckEnabled();
			}
		}
	}
}
