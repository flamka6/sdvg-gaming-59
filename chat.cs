// DecompilerFi decompiler from Assembly-CSharp.dll class: chat
[Factory("chat")]
public class chat : ConsoleSystem
{
	private const float textRange = 50f;

	private const float textVolumeBoost = 0.2f;

	[Help("Enable or disable chat displaying", "")]
	[Client]
	[Admin]
	public static bool enabled = true;

	[Client]
	public static void add(Arg arg)
	{
		if (enabled)
		{
			ulong uInt = arg.GetUInt64(0);
			string @string = arg.GetString(1, string.Empty);
			float @float = arg.GetFloat(2, 1f);
			if (!(@string == string.Empty) && !(@float <= 0f))
			{
				UIChat.Add(uInt, @string, @float);
			}
		}
	}

	[Client]
	public static void open()
	{
		UIChat.Open();
	}
}
