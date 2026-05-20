// DecompilerFi decompiler from Assembly-CSharp.dll class: grass
[Factory("grass")]
public class grass : ConsoleSystem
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
					GrassSpawn.RefreshAll();
				}
				else
				{
					GrassSpawn.RemoveAll();
				}
			}
		}
	}
}
