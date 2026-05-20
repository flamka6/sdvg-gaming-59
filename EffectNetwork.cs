// DecompilerFi decompiler from Assembly-CSharp.dll class: EffectNetwork
using Network;

public static class EffectNetwork
{
	public static Effect effectReceived = new Effect();

	public static void OnReceivedEffect(Message msg)
	{
		effectReceived = Effect.Deserialize(msg.read.BytesWithSize(), effectReceived);
		if (effectReceived.NetworkConstruct() && (!BasePlayer.LocalPlayer || BasePlayer.LocalPlayer.userID != effectReceived.source || !client.prediction))
		{
			EffectLibrary.Run(effectReceived);
		}
	}
}
