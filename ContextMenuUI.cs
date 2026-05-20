// DecompilerFi decompiler from Assembly-CSharp.dll class: ContextMenuUI
using GameMenu;
using System;
using UnityEngine;

public static class ContextMenuUI
{
	public enum MenuType
	{
		Use,
		RightClick
	}

	public static PieMenu currentMenu;

	public static MenuType type;

	public static void Start(MenuType menuType)
	{
		Cancel();
		type = menuType;
		GameObject gameObject = GameManager.client.CreatePrefab("ui/dialogs/piemenu");
		currentMenu = gameObject.GetComponent<PieMenu>();
		currentMenu.Clear();
	}

	public static void AddOption(string name, string desc, Sprite icon, Action action, int order = 0, bool disabled = false, bool selected = false)
	{
		PieMenu.MenuOption menuOption = new PieMenu.MenuOption();
		menuOption.name = Translate.Get(name);
		menuOption.desc = Translate.Get(desc);
		menuOption.sprite = icon;
		if (menuOption.sprite == null)
		{
			menuOption.sprite = Resources.Load<Sprite>("icons/warning");
		}
		menuOption.action = action;
		menuOption.order = order;
		menuOption.disabled = disabled;
		menuOption.selected = selected;
		currentMenu.AddOption(menuOption);
	}

	public static void End()
	{
		currentMenu.FinishAndOpen();
	}

	public static bool IsOpen()
	{
		return currentMenu != null;
	}

	public static void Cancel()
	{
		if (currentMenu != null)
		{
			currentMenu.PlayCancelSound();
			currentMenu.Close();
			currentMenu = null;
		}
	}

	public static void DoSelect()
	{
		if (currentMenu.DoSelect())
		{
			currentMenu.Close(success: true);
			currentMenu = null;
		}
	}

	public static void Open(Option[] options, MenuType menuType)
	{
		Start(menuType);
		for (int i = 0; i < options.Length; i++)
		{
			Option option = options[i];
			Sprite sprite = option.iconSprite;
			if (sprite == null)
			{
				sprite = Resources.Load<Sprite>("icons/" + option.icon);
			}
			AddOption(option.title, option.desc, sprite, option.function, option.order, option.disabled);
		}
		End();
	}

	public static void FrameUpdate(BasePlayer player)
	{
		if (!IsOpen())
		{
			return;
		}
		if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) || player.IsDead() || player.IsSleeping())
		{
			Cancel();
		}
		else if (type == MenuType.Use)
		{
			if (!Input.GetButton("USE"))
			{
				Cancel();
			}
			else if (Input.GetButtonDown("FIRE_SECONDARY"))
			{
				Cancel();
			}
			else if (Input.GetButtonDown("FIRE_PRIMARY"))
			{
				DoSelect();
			}
		}
		else if (type == MenuType.RightClick)
		{
			if (!Input.GetButton("FIRE_SECONDARY"))
			{
				Cancel();
			}
			else if (Input.GetButton("FIRE_PRIMARY"))
			{
				DoSelect();
			}
		}
	}
}
