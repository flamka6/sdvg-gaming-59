// DecompilerFi decompiler from Assembly-CSharp.dll class: BlueprintButton
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BlueprintButton : MonoBehaviour, IEventSystemHandler, IPointerClickHandler
{
	public new Text name;

	public Text subtitle;

	public Image image;

	public Text craftCount;

	public Text craftTimer;

	public string gotColor = "#ffffff";

	public string notGotColor = "#ff0000";

	public float craftableFraction;

	internal bool needsRefresh;

	internal ItemBlueprint blueprint;

	internal int lastTaskCount = 10;

	public void Setup(ItemBlueprint bp)
	{
		blueprint = bp;
		name.text = bp.targetItem.displayName.translated;
		image.sprite = bp.targetItem.iconSprite;
		Refresh();
	}

	private void OnEnable()
	{
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Combine(onInventoryChanged.action, new Action(OnInventoryChanged));
		Refresh();
		Update();
	}

	private void OnDisable()
	{
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Remove(onInventoryChanged.action, new Action(OnInventoryChanged));
	}

	private void Update()
	{
		if (UIInventory.isOpen)
		{
			if (needsRefresh)
			{
				Refresh();
			}
			if ((bool)blueprint && blueprint.targetItem.hasTasks)
			{
				UpdateTaskCounts();
				UpdateActiveTask();
			}
			else
			{
				craftCount.enabled = false;
				craftTimer.enabled = false;
			}
		}
	}

	private void UpdateActiveTask()
	{
		ItemDefinition.Task activeTask = blueprint.targetItem.activeTask;
		if (activeTask != null)
		{
			float num = Mathf.Clamp(activeTask.endTime - Time.realtimeSinceStartup, 0f, float.MaxValue);
			craftTimer.enabled = true;
			craftTimer.text = num.ToString("0.00");
		}
		else
		{
			craftTimer.enabled = false;
		}
	}

	private void UpdateTaskCounts()
	{
		if (lastTaskCount != blueprint.targetItem.taskWaitingCount)
		{
			lastTaskCount = blueprint.targetItem.taskWaitingCount;
			if (lastTaskCount > 0)
			{
				craftCount.text = lastTaskCount.ToString("0 QUEUED");
				craftCount.enabled = true;
			}
			else
			{
				craftCount.enabled = false;
			}
		}
	}

	private void Refresh()
	{
		if (!(blueprint == null) && !(BasePlayer.LocalPlayer == null))
		{
			needsRefresh = false;
			float num = 0f;
			float num2 = 0f;
			string text = string.Empty;
			foreach (ItemAmount ingredient in blueprint.ingredients)
			{
				if (ingredient.itemDef == null)
				{
					UnityEngine.Debug.LogError("Blueprint missing ingredient: " + blueprint.targetItem.displayName.english + " / " + ingredient.itemid);
				}
				else
				{
					int amount = BasePlayer.LocalPlayer.inventory.GetAmount(ingredient.itemDef.itemid);
					bool flag = (float)amount >= ingredient.amount;
					num += Mathf.Min(amount, ingredient.amount);
					num2 += ingredient.amount;
					text += string.Format("<color={2}>{0:N0} {1}</color>, ", ingredient.amount, ingredient.itemDef.displayName.translated, (!flag) ? notGotColor : gotColor);
				}
			}
			text = text.TrimEnd(',', ' ');
			subtitle.text = text;
			craftableFraction = 0f;
			if (num > 0f)
			{
				craftableFraction = num / num2;
			}
		}
	}

	private void OnInventoryChanged()
	{
		needsRefresh = true;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			ConsoleSystem.Run.Client.Normal("craft.add", blueprint.targetItem.itemid);
		}
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			ConsoleSystem.Run.Client.Normal("craft.cancel", blueprint.targetItem.itemid);
		}
	}
}
