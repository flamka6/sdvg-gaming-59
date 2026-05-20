// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerVoiceSpeaker
using Steamworks;
using System;
using System.IO;
using UnityEngine;

public class PlayerVoiceSpeaker : EntityComponent<BasePlayer>
{
	public AudioSource mouthSpeaker;

	[NonSerialized]
	public float currentVolume;

	private uint optimalRate;

	private uint bufferSize;

	private float[] buffer;

	private uint dataReceived;

	private uint playbackBuffer;

	private uint dataPosition;

	private bool Initialized;

	private bool stopping;

	private float[] volumeData = new float[32];

	internal float volumeVelocity;

	private static byte[] decompressData = new byte[65536];

	public bool IsSpeaking()
	{
		return (bool)mouthSpeaker && mouthSpeaker.isPlaying;
	}

	private void InitializeSpeaker()
	{
		if (!Initialized)
		{
			Initialized = true;
			optimalRate = 44100u;
			bufferSize = optimalRate * 5;
			buffer = new float[bufferSize];
			mouthSpeaker.clip = AudioClip.Create("VoiceData", 256, 1, (int)optimalRate, stream: true, OnAudioRead, null);
			mouthSpeaker.loop = true;
		}
	}

	public void ClientFrame(BasePlayer player)
	{
		if (!Initialized)
		{
			return;
		}
		if (playbackBuffer == 0)
		{
			if (!stopping)
			{
				stopping = true;
				Invoke("StopPlayback", 1f);
			}
		}
		else if (stopping)
		{
			CancelInvoke("StopPlayback");
			stopping = false;
		}
		if (!mouthSpeaker.isPlaying)
		{
			if (playbackBuffer != 0)
			{
				StartPlaying();
			}
			currentVolume = Mathf.SmoothDamp(currentVolume, 0f, ref volumeVelocity, 0.05f);
		}
		else
		{
			mouthSpeaker.GetOutputData(volumeData, 0);
			float num = 0f;
			float[] array = volumeData;
			foreach (float num2 in array)
			{
				num += num2 * num2;
			}
			num = Mathf.Sqrt(num / (float)volumeData.Length);
			num = Mathf.Clamp01(num * 10f);
			num = Mathf.Clamp01(num * 3f - 1f);
			currentVolume = Mathf.SmoothDamp(currentVolume, num, ref volumeVelocity, 0.03f);
		}
		UI_Voice.Volume(player.userID, currentVolume);
	}

	private void OnDisable()
	{
		StopPlayback();
	}

	private void StopPlayback()
	{
		currentVolume = 0f;
		volumeVelocity = 0f;
		if ((bool)mouthSpeaker)
		{
			mouthSpeaker.Stop();
		}
		if ((bool)base.baseEntity)
		{
			UI_Voice.Stopped(base.baseEntity.userID);
		}
	}

	private void StartPlaying()
	{
		mouthSpeaker.Play();
		if (base.baseEntity.IsLocalPlayer() && !voice.loopback)
		{
			mouthSpeaker.volume = 0f;
		}
		else
		{
			mouthSpeaker.volume = 1f;
		}
		UI_Voice.Started(base.baseEntity.userID, base.baseEntity.displayName);
	}

	private void OnAudioRead(float[] data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = 0f;
			if (playbackBuffer != 0)
			{
				dataPosition++;
				playbackBuffer--;
				data[i] = buffer[dataPosition % bufferSize];
			}
		}
	}

	public void Receive(BinaryReader data)
	{
		InitializeSpeaker();
		if (Initialized)
		{
			uint nBytesWritten = 0u;
			byte[] array = data.ReadBytes((int)(data.BaseStream.Length - data.BaseStream.Position));
			EVoiceResult eVoiceResult = SteamUser.DecompressVoice(array, (uint)array.Length, decompressData, (uint)decompressData.Length, out nBytesWritten, optimalRate);
			if (eVoiceResult != EVoiceResult.k_EVoiceResultNoData && eVoiceResult == EVoiceResult.k_EVoiceResultOK && nBytesWritten != 0)
			{
				WriteToClip(decompressData, (int)nBytesWritten);
			}
		}
	}

	private void WriteToClip(byte[] uncompressed, int iSize)
	{
		for (int i = 0; i < iSize; i += 2)
		{
			WriteToClip((float)(short)(uncompressed[i] | (uncompressed[i + 1] << 8)) / 32767f);
		}
	}

	private void WriteToClip(float f)
	{
		buffer[dataReceived % bufferSize] = f;
		dataReceived++;
		playbackBuffer++;
	}
}
