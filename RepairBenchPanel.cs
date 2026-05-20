// DecompilerFi decompiler from Assembly-CSharp.dll class: RepairBenchPanel
using UnityEngine;
using UnityEngine.UI;

public class RepairBenchPanel : LootPanel
{
	private Item _displayItem;

	public Text infoText;

	public Button repairButton;

	public Color gotColor;

	public Color notGotColor;

	public Translate.Phrase phraseEmpty;

	public Translate.Phrase phraseNotRepairable;

	public Translate.Phrase phraseRepairNotNeeded;

	public Item item => _displayItem;

	public void Awake()
	{
		Refresh();
	}

	private void Update()
	{
		ItemContainer container_ = base.Container_00;
		if (container_ != null)
		{
			Item slot = container_.GetSlot(0);
			if (slot != _displayItem)
			{
				_displayItem = slot;
				Refresh();
			}
		}
	}

	public void RepairClicked()
	{
		BaseEntity containerEntity = GetContainerEntity();
		if (!(containerEntity == null))
		{
			containerEntity.SendMessage("TryRepair");
		}
	}

	private string GetCostText()
	{
		string text = string.Empty;
		RepairBench repairBench = GetContainerEntity() as RepairBench;
		if (repairBench == null)
		{
			return "!!NO BENCH!!";
		}
		float num = repairBench.RepairCostFraction(item);
		ItemBlueprint itemBlueprint = ItemManager.FindBlueprint(_displayItem.info);
		if (itemBlueprint == null || BasePlayer.LocalPlayer == null)
		{
			return phraseNotRepairable.translated;
		}
		foreach (ItemAmount ingredient in itemBlueprint.ingredients)
		{
			if (ingredient.itemDef == null)
			{
				UnityEngine.Debug.LogError("Blueprint missing ingredient: " + itemBlueprint.targetItem.displayName.english + " / " + ingredient.itemid);
			}
			else
			{
				int num2 = Mathf.CeilToInt(ingredient.amount * num);
				int amount = BasePlayer.LocalPlayer.inventory.GetAmount(ingredient.itemDef.itemid);
				bool flag = amount >= num2;
				text = text + string.Format("<color=#{2}>{0:N0} {1}</color> ", num2, ingredient.itemDef.displayName.translated, (!flag) ? ((Color32)notGotColor).ToHex() : ((Color32)gotColor).ToHex()) + "\n";
			}
		}
		return text;
	}

	private void Refresh()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return;
		}
		string empty = string.Empty;
		bool flag = false;
		if (item != null)
		{
			if (item.hasCondition && item.info.condition.repairable)
			{
				if (item.conditionNormalized < 1f)
				{
					empty = GetCostText();
					flag = true;
				}
				else
				{
					empty = phraseRepairNotNeeded.translated;
				}
			}
			else
			{
				empty = phraseNotRepairable.translated;
			}
		}
		else
		{
			empty = phraseEmpty.translated;
		}
		infoText.text = empty;
		repairButton.gameObject.SetActive(flag ? true : false);
	}
}
