// DecompilerFi decompiler from Assembly-CSharp.dll class: Timing
using System.Diagnostics;

public struct Timing
{
	private Stopwatch sw;

	private string name;

	public Timing(string name)
	{
		sw = Stopwatch.StartNew();
		this.name = name;
	}

	public static Timing Start(string name)
	{
		return new Timing(name);
	}

	public void End()
	{
	}
}
