// DecompilerFi decompiler from Assembly-CSharp.dll class: Signage
using System;
using UnityEngine;

[EntityMenuHost]
public class Signage : BaseCombatEntity
{
	public GameObject changeTextDialog;

	public MeshPaintableSource paintableSource;

	[NonSerialized]
	public uint textureID;

	internal uint loadedTexture;

	private void FreeTexture()
	{
		paintableSource.Free();
		loadedTexture = 0u;
	}

	private void RequestTextureUpdate()
	{
		byte[] array = FileStorage.client.Get(textureID, FileStorage.Type.png);
		if (array == null)
		{
			RequestFileFromServer(textureID, FileStorage.Type.png, "RecieveTexture");
		}
		else
		{
			LoadTexture(textureID, array);
		}
	}

	private void LoadTexture(uint id, byte[] data)
	{
		if (id != loadedTexture)
		{
			loadedTexture = id;
			paintableSource.Load(data);
		}
	}

	[Menu.Description("sign_paint_desc", "Paint a new design on this sign")]
	[Menu.ShowIf("CanUpdateSign")]
	[Menu("sign_paint", "Paint Sign", "")]
	[Menu.Icon("sign")]
	public void Menu_ChangeText(BasePlayer player)
	{
		MeshPaintableSource componentInChildren = GetComponentInChildren<MeshPaintableSource>();
		if (!(componentInChildren == null))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(changeTextDialog);
			ChangeSignText component = gameObject.GetComponent<ChangeSignText>();
			component.Setup(paintableSource);
			component.onUpdateTexture = delegate(Texture2D x)
			{
				OnTextureWasEdited(x);
			};
			component.OpenDialog();
		}
	}

	public void OnTextureWasEdited(Texture2D texture)
	{
		paintableSource.UpdateFrom(texture);
		byte[] array = paintableSource.texture.EncodeToPNG();
		FileStorage.client.Store(array, FileStorage.Type.png);
		ServerRPC("UpdateSign", array);
	}

	[RPC_Client]
	public void RecieveTexture(RPCMessage msg)
	{
		uint num = msg.read.UInt32();
		byte[] data = msg.read.BytesWithSize();
		if (FileStorage.client.Store(data, FileStorage.Type.png) != num)
		{
			UnityEngine.Debug.LogWarning("Client/Server FileStorage CRC differs");
		}
		LoadTexture(num, data);
		textureID = num;
	}

	public bool CanUpdateSign(BasePlayer player)
	{
		if (!player.CanBuild())
		{
			return false;
		}
		return !IsLocked();
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.sign != null && info.msg.sign.imageid != textureID)
		{
			textureID = info.msg.sign.imageid;
			if (base.isClient && textureID != 0)
			{
				RequestTextureUpdate();
			}
		}
	}

	public override void NearToCameraEnter()
	{
		base.NearToCameraEnter();
		Invoke("RequestTextureUpdate", 0.1f);
	}

	public override void NearToCameraLeave()
	{
		base.NearToCameraLeave();
		FreeTexture();
	}

	[Menu.Description("sign_lock_desc", "Prevent any further edits to this sign. No-one will be able to edit the sign anymore (including you).")]
	[Menu.Icon("lock")]
	[Menu("sign_lock", "Lock Edits", "")]
	[Menu.ShowIf("CanUpdateSign")]
	public void Menu_LockSign(BasePlayer player)
	{
		ServerRPC("LockSign");
	}
}
