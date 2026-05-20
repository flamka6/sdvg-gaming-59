// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemSplitter
using UnityEngine;
using UnityEngine.UI;

public class ItemSplitter : MonoBehaviour
{
	public Slider slider;

	public Text textValue;

	internal SelectedItem selectedItem;

	public ItemIcon.DragInfo dragInfo
	{
		get
		{
			ItemIcon.DragInfo dragInfo = new ItemIcon.DragInfo();
			dragInfo.amount = (int)slider.value;
			dragInfo.item = selectedItem.item;
			return dragInfo;
		}
	}

	private void Start()
	{
		selectedItem = GetComponentInParent<SelectedItem>();
	}

	public void RefreshValue()
	{
		if (!(selectedItem == null) && selectedItem.item != null && slider.maxValue != (float)selectedItem.item.amount)
		{
			slider.maxValue = selectedItem.item.amount;
			slider.minValue = 1f;
			slider.value = (float)selectedItem.item.amount / 2f;
		}
	}

	public void Update()
	{
		if (selectedItem.item != null)
		{
			textValue.text = slider.value.ToString("N0");
		}
	}
}
