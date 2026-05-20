// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerVoiceRecorder
using Steamworks;
using System.Linq;
using UnityEngine;

public class PlayerVoiceRecorder : MonoBehaviour
{
	internal static byte[] readBuffer = new byte[16384];

	internal static byte[] readBufferUncompressed = new byte[16384];

	private bool isRecording;

	public void Init()
	{
	}

	public void ClientFrame(BasePlayer player)
	{
		if (isRecording)
		{
			uint nUncompressedVoiceDesiredSampleRate = 44100u;
			uint nBytesWritten = 0u;
			uint nUncompressBytesWritten = 0u;
			EVoiceResult voice = SteamUser.GetVoice(bWantCompressed: true, readBuffer, (uint)readBuffer.Length, out nBytesWritten, bWantUncompressed: true, readBufferUncompressed, (uint)readBufferUncompressed.Length, out nUncompressBytesWritten, nUncompressedVoiceDesiredSampleRate);
			switch (voice)
			{
			case EVoiceResult.k_EVoiceResultNoData:
				break;
			case EVoiceResult.k_EVoiceResultOK:
			{
				byte[] data = readBuffer.Take((int)nBytesWritten).ToArray();
				player.P2PBroadcast(100f, P2PMessages.Type.VOICE, data);
				break;
			}
			case EVoiceResult.k_EVoiceResultNotRecording:
				isRecording = false;
				break;
			default:
				UnityEngine.Debug.Log("GetVoice: " + voice);
				break;
			}
		}
	}

	public void ClientInput(InputState state)
	{
		bool flag = state.IsDown(BUTTON.VOICECHAT);
		if (isRecording && !flag)
		{
			StopRecording();
		}
		if (!isRecording && flag)
		{
			StartRecording();
		}
	}

	public void StopRecording()
	{
		SteamUser.StopVoiceRecording();
	}

	public void StartRecording()
	{
		isRecording = true;
		SteamUser.StartVoiceRecording();
	}
}
