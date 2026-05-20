// DecompilerFi decompiler from Assembly-CSharp.dll class: audioCon
using UnityEngine;

[Factory("audio")]
public class audioCon : ConsoleSystem
{
	[Help("Volume", "")]
	[Saved]
	[Client]
	public static float master = 1f;

	[Saved]
	[Help("Volume", "")]
	[Client]
	public static float music = 1f;

	[Saved]
	[Help("Volume", "")]
	[Client]
	public static float game = 1f;

	[Help("Volume", "")]
	[Client]
	[Saved]
	public static float voice = 1f;

	[Help("Volume", "")]
	[Saved]
	[Client]
	public static int speakers
	{
		get
		{
			return (int)UnityEngine.AudioSettings.speakerMode;
		}
		set
		{
			AudioConfiguration configuration = UnityEngine.AudioSettings.GetConfiguration();
			configuration.speakerMode = (AudioSpeakerMode)value;
			UnityEngine.AudioSettings.Reset(configuration);
		}
	}
}
