// DecompilerFi decompiler from Assembly-CSharp.dll class: CodeLock
using System;
using UnityEngine;

[EntityMenuHost]
public class CodeLock : BaseLock
{
	public GameObject keyEnterDialog;

	public string effectUnlocked;

	public string effectLocked;

	public string effectDenied;

	public string effectCodeChanged;

	private string code = string.Empty;

	private bool hasCode;

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.codeLock != null)
		{
			hasCode = info.msg.codeLock.hasCode;
		}
	}

	[Menu.Icon("unlock")]
	[Menu.Description("codelock_unlock_desc", "This lock has a pass code which you must enter it to unlock.")]
	[Menu("unlock_with_code", "Unlock with Code", "")]
	[Menu.ShowIf("Menu_Unlock_ShowIf")]
	public void Menu_Unlock(BasePlayer player)
	{
		ServerRPC("TryUnlock");
	}

	public bool Menu_Unlock_ShowIf(BasePlayer player)
	{
		return IsLocked();
	}

	[Menu.Description("codelock_lock_desc", "Lock with the existing pass code")]
	[Menu("lock", "Lock", "")]
	[Menu.ShowIf("Menu_Lock_ShowIf")]
	[Menu.Icon("lock")]
	public void Menu_Lock(BasePlayer player)
	{
		ServerRPC("TryLock");
	}

	public bool Menu_Lock_ShowIf(BasePlayer player)
	{
		if (!hasCode)
		{
			return false;
		}
		return !IsLocked();
	}

	[Menu("change_lock_code", "Change Lock Code", "")]
	[Menu.Description("codelock_change", "Change the code to something else")]
	[Menu.Icon("change_code")]
	[Menu.ShowIf("Menu_ChangeLockCode_ShowIf")]
	public void Menu_ChangeLockCode(BasePlayer player)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(keyEnterDialog);
		KeyCodeEntry component = gameObject.GetComponent<KeyCodeEntry>();
		KeyCodeEntry keyCodeEntry = component;
		keyCodeEntry.onCodeEntered = (Action<string>)Delegate.Combine(keyCodeEntry.onCodeEntered, (Action<string>)delegate(string str)
		{
			ServerRPC("RPC_ChangeCode", str);
		});
	}

	public bool Menu_ChangeLockCode_ShowIf(BasePlayer player)
	{
		return !IsLocked();
	}

	[RPC_Client]
	private void EnterUnlockCode(RPCMessage rpc)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(keyEnterDialog);
		KeyCodeEntry component = gameObject.GetComponent<KeyCodeEntry>();
		KeyCodeEntry keyCodeEntry = component;
		keyCodeEntry.onCodeEntered = (Action<string>)Delegate.Combine(keyCodeEntry.onCodeEntered, (Action<string>)delegate(string str)
		{
			ServerRPC("UnlockWithCode", str);
		});
	}
}
