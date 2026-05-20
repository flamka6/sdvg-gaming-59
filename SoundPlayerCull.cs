// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundPlayerCull
using UnityEngine;

public class SoundPlayerCull : MonoBehaviour, ICullable
{
	public SoundPlayer soundPlayer;

	public float cullDistance = 100f;

	private int tickRate = 2;

	private void Awake()
	{
		soundPlayer.playImmediately = false;
	}

	protected void OnEnable()
	{
		soundPlayer.DestroySound();
		if (SingletonComponent<CullGrid>.Instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Add(base.transform.position, this);
		}
	}

	protected void OnDisable()
	{
		if (SingletonComponent<CullGrid>.Instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Remove(base.transform.position, this);
		}
	}

	public void EnterView()
	{
		InvokeRepeating("Tick", 0f, 1f / (float)tickRate);
	}

	public void LeaveView()
	{
		CancelInvoke("Tick");
	}

	private void Tick()
	{
		if (!soundPlayer)
		{
			return;
		}
		if (MainCamera.Distance(base.transform.position) < cullDistance)
		{
			if (!soundPlayer.HasSound())
			{
				soundPlayer.CreateSound();
				soundPlayer.Play();
			}
		}
		else if (soundPlayer.HasSound())
		{
			soundPlayer.DestroySound();
		}
	}
}
