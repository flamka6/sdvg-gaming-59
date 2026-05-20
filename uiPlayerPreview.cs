// DecompilerFi decompiler from Assembly-CSharp.dll class: uiPlayerPreview
using UnityEngine;

public class uiPlayerPreview : SingletonComponent<uiPlayerPreview>
{
	public Camera previewCamera;

	public PlayerModel playermodel;

	internal PlayerModel needsUpdateFrom;

	public static void Create()
	{
		if (!SingletonComponent<uiPlayerPreview>.Instance)
		{
			GameObject go = GameManager.client.CreatePrefab("player/player_preview");
			go.Identity();
		}
	}

	private void Start()
	{
		playermodel.censorshipCube.layer = playermodel.gameObject.layer;
		playermodel.SetHoldType(HoldType.none);
	}

	public void UpdateFrom(PlayerModel mdl)
	{
		if (!(playermodel == null))
		{
			needsUpdateFrom = mdl;
		}
	}

	private void Update()
	{
		if (!UIInventory.isOpen)
		{
			previewCamera.enabled = false;
			return;
		}
		if ((bool)needsUpdateFrom)
		{
			playermodel.UpdateFrom(needsUpdateFrom);
			needsUpdateFrom = null;
		}
		previewCamera.enabled = true;
		UpdatePlayerLookAt();
		if ((bool)BasePlayer.LocalPlayer)
		{
			playermodel.voiceVolume = BasePlayer.LocalPlayer.voiceSpeaker.currentVolume;
		}
	}

	private void UpdatePlayerLookAt()
	{
		playermodel.aimAt = Vector3.Lerp(playermodel.aimAt, previewCamera.transform.position, Time.deltaTime * 10f);
	}
}
