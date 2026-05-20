// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemOptionButton
using GameMenu;
using UnityEngine;
using UnityEngine.UI;

public class ItemOptionButton : MonoBehaviour
{
	public new Text name;

	public Image icon;

	internal Item item;

	internal Option option;

	public void Setup(Item item, Option option)
	{
		name.text = Translate.Get(option.title);
		Sprite sprite = Resources.Load<Sprite>("icons/" + option.icon);
		if ((bool)sprite)
		{
			icon.sprite = sprite;
		}
		this.item = item;
		this.option = option;
	}

	public void Pressed()
	{
		LocalPlayer.ItemCommand(item.uid, option.command);
	}
}
