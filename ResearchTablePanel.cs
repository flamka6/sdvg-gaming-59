// DecompilerFi decompiler from Assembly-CSharp.dll class: ResearchTablePanel
using System;
using UnityEngine;
using UnityEngine.UI;

public class ResearchTablePanel : LootPanel
{
	public Text infoText;

	public Button researchButton;

	public Text timerText;

	public Button cancelButton;

	public Color gotColor;

	public Color notGotColor;

	public Color chanceColor;

	public Translate.Phrase phraseTooBroken;

	public Translate.Phrase phraseNotResearchable;

	public Translate.Phrase phraseEmpty;

	public Translate.Phrase chancePhrase;

	public Translate.Phrase phraseOnlyOne;

	private Item _researchItem;

	[NonSerialized]
	public bool wasResearching;

	public Item researchItem => _researchItem;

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
			if (slot != _researchItem || wasResearching != IsResearching())
			{
				_researchItem = slot;
				wasResearching = IsResearching();
				Refresh();
			}
			if (wasResearching)
			{
				UpdateResearchProgress();
			}
		}
	}

	public void ResearchClicked()
	{
		BaseEntity containerEntity = GetContainerEntity();
		if (!(containerEntity == null))
		{
			containerEntity.SendMessage("TryResearch");
		}
	}

	private string GetCostText()
	{
		string empty = string.Empty;
		ResearchTable researchTable = GetContainerEntity() as ResearchTable;
		if (researchTable == null)
		{
			return "!!WTF!!";
		}
		int requiredPaper = researchTable.requiredPaper;
		ItemBlueprint itemBlueprint = ItemManager.FindBlueprint(researchItem.info);
		ItemDefinition itemDefinition = ItemManager.FindItemDefinition("paper");
		bool flag = BasePlayer.LocalPlayer.inventory.GetAmount(itemDefinition.itemid) >= requiredPaper;
		empty = empty + string.Format("<color=#{2}>{0:N0} {1}</color> ", requiredPaper, itemDefinition.displayName.translated, (!flag) ? ((Color32)notGotColor).ToHex() : ((Color32)gotColor).ToHex()) + "\n";
		foreach (ItemAmount ingredient in itemBlueprint.ingredients)
		{
			if (ingredient.itemDef == null)
			{
				UnityEngine.Debug.LogError("Blueprint missing ingredient: " + itemBlueprint.targetItem.displayName.english + " / " + ingredient.itemid);
			}
			else
			{
				int num = Mathf.CeilToInt(ingredient.amount);
				int amount = BasePlayer.LocalPlayer.inventory.GetAmount(ingredient.itemDef.itemid);
				bool flag2 = amount >= num;
				empty = empty + string.Format("<color=#{2}>{0:N0} {1}</color> ", num, ingredient.itemDef.displayName.translated, (!flag2) ? ((Color32)notGotColor).ToHex() : ((Color32)gotColor).ToHex()) + "\n";
			}
		}
		return empty;
	}

	public bool IsResearching()
	{
		ResearchTable researchTable = GetContainerEntity() as ResearchTable;
		if (researchTable == null)
		{
			return false;
		}
		return researchTable.HasFlag(BaseEntity.Flags.On);
	}

	public float ResearchTimeLeft()
	{
		ResearchTable researchTable = GetContainerEntity() as ResearchTable;
		if (researchTable == null)
		{
			return 0f;
		}
		if (researchTable.researchFinishedTime > 0f)
		{
			return Mathf.Clamp(researchTable.researchFinishedTime - Time.realtimeSinceStartup, 0f, float.PositiveInfinity);
		}
		return 0f;
	}

	private void Refresh()
	{
		if (BasePlayer.LocalPlayer == null)
		{
			return;
		}
		ResearchTable researchTable = GetContainerEntity() as ResearchTable;
		if (!researchTable)
		{
			return;
		}
		string empty = string.Empty;
		bool flag = false;
		if (researchItem != null)
		{
			if (researchItem.amount > 1)
			{
				empty = phraseOnlyOne.translated;
			}
			else if (researchTable.IsItemResearchable(researchItem))
			{
				if (researchItem.conditionNormalized > 0f)
				{
					float num = researchTable.GetSuccessChance(researchItem) * 100f;
					empty = string.Format("<color=#{2}>{0:N0}% {1}</color> ", num, chancePhrase.translated, ((Color32)chanceColor).ToHex()) + "\n";
					empty += GetCostText();
					flag = true;
				}
				else
				{
					empty = phraseTooBroken.translated;
				}
			}
			else
			{
				empty = phraseNotResearchable.translated;
			}
		}
		else
		{
			empty = phraseEmpty.translated;
		}
		bool flag2 = IsResearching();
		infoText.text = empty;
		researchButton.gameObject.SetActive((flag && !flag2) ? true : false);
		timerText.gameObject.SetActive(flag2);
		cancelButton.gameObject.SetActive(value: false);
	}

	private void UpdateResearchProgress()
	{
		timerText.text = ResearchTimeLeft().ToString("0.00");
	}
}
