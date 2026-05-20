// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerBelt
using UnityEngine;

public class PlayerBelt : MonoBehaviour
{
	public static int SelectedSlot = -1;

	protected BasePlayer Owner;

	public static int MaxBeltSlots => 6;

	private void OnEnable()
	{
		Owner = GetComponent<BasePlayer>();
	}

	private void OnDisable()
	{
		Owner = null;
	}

	private void DoKeyCheck(InputState state, BUTTON btn, int iSlot)
	{
		if (state.WasJustPressed(btn))
		{
			ChangeSelect(iSlot, allowRunAction: true);
		}
	}

	public Item GetItemInSlot(int slot)
	{
		return Owner.inventory.containerBelt.GetSlot(slot);
	}

	public Item GetActiveItem()
	{
		if (SelectedSlot == -1)
		{
			return null;
		}
		return GetItemInSlot(SelectedSlot);
	}

	public bool CanHoldItem()
	{
		if (Owner.IsWounded())
		{
			return false;
		}
		if (Owner.IsSleeping())
		{
			return false;
		}
		return true;
	}

	public void FrameUpdate()
	{
		Item activeItem = GetActiveItem();
		if (activeItem != null && (!activeItem.CanBeHeld() || !CanHoldItem()))
		{
			Owner.HeldEntityEnd();
			SelectedSlot = -1;
		}
	}

	private void ChangeSelect(int iSlot, bool allowRunAction = false)
	{
		Item activeItem = GetActiveItem();
		Item item = null;
		Item itemInSlot = GetItemInSlot(iSlot);
		if (itemInSlot != null && itemInSlot.CanBeHeld() && !itemInSlot.isBlueprint)
		{
			item = itemInSlot;
			if (itemInSlot.isBroken)
			{
				Owner.ChatMessage("Cannot equip - Item broken");
			}
		}
		if (itemInSlot == null || !allowRunAction || !itemInSlot.BeltBarSelect(Owner))
		{
			if (item == activeItem)
			{
				item = null;
			}
			if (activeItem != null)
			{
				Owner.HeldEntityEnd();
				SelectedSlot = -1;
			}
			if (item != null)
			{
				SelectedSlot = iSlot;
				Owner.HeldEntityStart();
			}
			activeItem = GetActiveItem();
			if (activeItem == null)
			{
				SelectedSlot = -1;
			}
		}
	}

	public void DoNextItemDirection(InputState state, BUTTON btn)
	{
		if (!state.IsDown(btn))
		{
			return;
		}
		int num = (btn == BUTTON.NEXT) ? 1 : (-1);
		int num2 = (GetActiveItem() != null) ? (SelectedSlot + num) : 0;
		int num3 = 0;
		while (true)
		{
			if (num3 < MaxBeltSlots)
			{
				num2 = (MaxBeltSlots + num2) % MaxBeltSlots;
				Item itemInSlot = GetItemInSlot(num2);
				if (itemInSlot != null && itemInSlot.CanBeHeld())
				{
					break;
				}
				num2 += num;
				num3++;
				continue;
			}
			return;
		}
		ChangeSelect(num2);
	}

	public void ClientInput(InputState state, float fTickRate)
	{
		DoKeyCheck(state, BUTTON.SLOT1, 0);
		DoKeyCheck(state, BUTTON.SLOT2, 1);
		DoKeyCheck(state, BUTTON.SLOT3, 2);
		DoKeyCheck(state, BUTTON.SLOT4, 3);
		DoKeyCheck(state, BUTTON.SLOT5, 4);
		DoKeyCheck(state, BUTTON.SLOT6, 5);
		DoKeyCheck(state, BUTTON.SLOT7, 6);
		DoKeyCheck(state, BUTTON.SLOT8, 7);
		DoNextItemDirection(state, BUTTON.PREVIOUS);
		DoNextItemDirection(state, BUTTON.NEXT);
		Item activeItem = GetActiveItem();
		if (activeItem == null)
		{
			SelectedSlot = -1;
		}
	}
}
