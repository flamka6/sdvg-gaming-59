// DecompilerFi decompiler from Assembly-CSharp.dll class: decor
[Factory("decor")]
public class decor : ConsoleSystem
{
	private static float m_quality = 100f;

	[Client]
	[Saved]
	public static float quality
	{
		get
		{
			return m_quality;
		}
		set
		{
			if (m_quality != value)
			{
				m_quality = value;
				if (m_quality != 0f)
				{
					DecorSpawn.RefreshAll();
				}
				else
				{
					DecorSpawn.RemoveAll();
				}
			}
		}
	}
}
