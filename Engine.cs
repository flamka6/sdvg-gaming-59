// DecompilerFi decompiler from Assembly-CSharp.dll class: Engine
public static class Engine
{
	public static bool IsServer;

	public static bool IsClient;

	public static bool IsPureClient => !IsServer && IsClient;

	public static bool IsPureServer => IsServer && !IsClient;

	public static bool IsListenServer => IsServer && IsClient;

	public static void UpdateMode(bool bClient, bool bServer)
	{
		IsServer = bServer;
		IsClient = bClient;
	}
}
