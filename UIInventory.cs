// DecompilerFi decompiler from Assembly-CSharp.dll class: UIInventory
using UnityEngine.Events;

public class UIInventory : SingletonComponent<UIInventory>
{
	public UnityEvent onOpen = new UnityEvent();

	public UnityEvent onClose = new UnityEvent();

	public static bool isOpen = true;

	public static void ClientInput(InputState input)
	{
		if (isOpen)
		{
			if (input.WasJustPressed(BUTTON.INVENTORY) || input.WasJustPressed(BUTTON.USE))
			{
				Close();
				input.SwallowButton((BUTTON)768);
			}
		}
		else if (input.WasJustPressed(BUTTON.INVENTORY))
		{
			Open();
			input.SwallowButton(BUTTON.INVENTORY);
		}
	}

	public static void Open()
	{
		if ((bool)SingletonComponent<UIInventory>.Instance && !isOpen)
		{
			isOpen = true;
			SingletonComponent<UIInventory>.Instance.onOpen.Invoke();
			SelectedItem.ClearSelection();
		}
	}

	public static void Close()
	{
		if ((bool)SingletonComponent<UIInventory>.Instance)
		{
			if (!isOpen)
			{
				return;
			}
			isOpen = false;
			SingletonComponent<UIInventory>.Instance.onClose.Invoke();
			SelectedItem.ClearSelection();
		}
		LocalPlayer.EndLooting();
	}

	public static void OpenLoot(string lootType)
	{
		LootPanelContainer.containerName = lootType;
		Open();
	}

	private void Update()
	{
		if (!ShouldShow())
		{
			Close();
		}
	}

	private bool ShouldShow()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return false;
		}
		if (BasePlayer.LocalPlayer.IsSleeping())
		{
			return false;
		}
		if (BasePlayer.LocalPlayer.IsDead())
		{
			return false;
		}
		return true;
	}
}
