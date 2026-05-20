// DecompilerFi decompiler from Assembly-CSharp.dll class: LookatTooltip
using GameMenu;
using UnityEngine;
using UnityEngine.UI;

public class LookatTooltip : MonoBehaviour
{
	public Animator tooltipAnimator;

	public BaseEntity currentlyLookingAt;

	public Text textLabel;

	public Image icon;

	private int lastInfoHash;

	private void Update()
	{
		BaseEntity baseEntity = null;
		if (BasePlayer.LocalPlayer != null)
		{
			baseEntity = BasePlayer.LocalPlayer.lookingAtEntity;
		}
		if (baseEntity != null)
		{
			Info info = Util.GetInfo(baseEntity.gameObject, BasePlayer.LocalPlayer);
			if (info == null)
			{
				baseEntity = null;
			}
		}
		UpdateLookingAt(baseEntity);
	}

	private void UpdateLookingAt(BaseEntity ent)
	{
		if (!HasChanged(ent))
		{
			return;
		}
		if (ent == null)
		{
			tooltipAnimator.SetBool("visible", value: false);
			currentlyLookingAt = null;
			return;
		}
		if (currentlyLookingAt != null)
		{
			tooltipAnimator.SetTrigger("changed");
		}
		currentlyLookingAt = ent;
		tooltipAnimator.SetBool("visible", value: true);
	}

	public bool HasChanged(BaseEntity ent)
	{
		int num = 0;
		if ((bool)ent)
		{
			num++;
			num += ent.name.GetHashCode();
			Info info = Util.GetInfo(ent.gameObject, BasePlayer.LocalPlayer);
			if (info != null)
			{
				num += info.action.GetHashCode();
				num += info.hasMoreOptions.GetHashCode();
				if (!string.IsNullOrEmpty(info.icon))
				{
					num += info.icon.GetHashCode();
				}
			}
		}
		if (lastInfoHash == num)
		{
			return false;
		}
		lastInfoHash = num;
		currentlyLookingAt = ent;
		return true;
	}

	public void UpdateTooltipInfo()
	{
		if (currentlyLookingAt == null)
		{
			textLabel.text = string.Empty;
			icon.sprite = Resources.Load<Sprite>("icons/warning");
			return;
		}
		Info info = Util.GetInfo(currentlyLookingAt.gameObject, BasePlayer.LocalPlayer);
		if (info == null)
		{
			tooltipAnimator.SetBool("hasMenu", value: false);
			textLabel.text = string.Empty;
			icon.sprite = Resources.Load<Sprite>("icons/warning");
			return;
		}
		tooltipAnimator.SetBool("hasMenu", info.hasMoreOptions);
		textLabel.text = Translate.Get(info.action).ToUpper();
		icon.sprite = info.iconSprite;
		if (icon.sprite == null)
		{
			icon.sprite = Resources.Load<Sprite>("icons/" + info.icon);
		}
		if (icon.sprite == null)
		{
			icon.sprite = Resources.Load<Sprite>("icons/warning");
		}
	}
}
