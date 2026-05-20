// DecompilerFi decompiler from Assembly-CSharp.dll class: DDrawConsole
using UnityEngine;

[Factory("ddraw")]
public class DDrawConsole : ConsoleSystem
{
	[Client]
	public static void line(Arg arg)
	{
		float @float = arg.GetFloat(0);
		Color color = arg.GetColor(1, Color.white);
		Vector3 vector = arg.GetVector3(2, Vector3.zero);
		Vector3 vector2 = arg.GetVector3(3, Vector3.zero);
		DDraw.Line(vector, vector2, color, @float);
	}

	[Client]
	public static void arrow(Arg arg)
	{
		float @float = arg.GetFloat(0);
		Color color = arg.GetColor(1, Color.white);
		Vector3 vector = arg.GetVector3(2, Vector3.zero);
		Vector3 vector2 = arg.GetVector3(3, Vector3.zero);
		float float2 = arg.GetFloat(4);
		DDraw.Arrow(vector, vector2, float2, color, @float);
	}

	[Client]
	public static void sphere(Arg arg)
	{
		float @float = arg.GetFloat(0);
		Color color = arg.GetColor(1, Color.white);
		Vector3 vector = arg.GetVector3(2, Vector3.zero);
		float float2 = arg.GetFloat(3);
		DDraw.Sphere(vector, float2, color, @float);
	}

	[Client]
	public static void text(Arg arg)
	{
		float @float = arg.GetFloat(0);
		Color color = arg.GetColor(1, Color.white);
		Vector3 vector = arg.GetVector3(2, Vector3.zero);
		string @string = arg.GetString(3, string.Empty);
		DDraw.Text(@string, vector, color, @float);
	}

	[Client]
	public static void box(Arg arg)
	{
		float @float = arg.GetFloat(0);
		Color color = arg.GetColor(1, Color.white);
		Vector3 vector = arg.GetVector3(2, Vector3.zero);
		float float2 = arg.GetFloat(3, 0.1f);
		DDraw.Box(vector, float2, color, @float);
	}
}
