// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemIcon
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemIcon : Selectable, IEventSystemHandler, IPointerClickHandler
{
	public class DragInfo
	{
		public Item item;

		public int amount;
	}

	public VariableReference container;

	[Range(0f, 64f)]
	public int slot;

	public CanvasGroup iconContents;

	public Image iconImage;

	public Text amountText;

	public Image blueprintImage;

	public Image lockedImage;

	public GameObject onFireImage;

	public GameObject onCookingImage;

	public CanvasGroup conditionObject;

	public Image conditionFill;

	[NonSerialized]
	public Item item;

	internal new Animator animator;

	private Item iconValue
	{
		get
		{
			Item result = null;
			if (container.isValid)
			{
				ItemContainer value = container.GetValue<ItemContainer>();
				if (value != null)
				{
					result = value.GetSlot(slot);
				}
			}
			return result;
		}
	}

	public DragInfo dragInfo
	{
		get
		{
			OnInventoryChanged();
			DragInfo dragInfo = new DragInfo();
			if (item == null)
			{
				return null;
			}
			dragInfo.item = item;
			dragInfo.amount = 0;
			if (Input.GetMouseButton(1))
			{
				dragInfo.amount = 1;
			}
			if (Input.GetMouseButton(2))
			{
				dragInfo.amount = Mathf.Max(dragInfo.item.amount / 2, 1);
			}
			return dragInfo;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		animator = GetComponent<Animator>();
		item = null;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (Application.isPlaying)
		{
			OnInventoryChanged();
			GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
			onInventoryChanged.action = (Action)Delegate.Combine(onInventoryChanged.action, new Action(OnInventoryChanged));
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		GlobalMessages.Message onInventoryChanged = GlobalMessages.onInventoryChanged;
		onInventoryChanged.action = (Action)Delegate.Remove(onInventoryChanged.action, new Action(OnInventoryChanged));
	}

	private void OnInventoryChanged()
	{
		Item item = this.item;
		this.item = iconValue;
		if (this.item != null)
		{
			if (item != null && this.item.uid != item.uid)
			{
				SelectedItem.ClearIfSelected(this);
			}
			iconContents.alpha = 1f;
			iconImage.sprite = this.item.info.iconSprite;
			blueprintImage.enabled = this.item.isBlueprint;
			onFireImage.SetActive(this.item.IsOnFire());
			onCookingImage.SetActive(value: false);
			if ((bool)lockedImage)
			{
				lockedImage.enabled = this.item.IsLocked();
			}
			else
			{
				UnityEngine.Debug.Log("no locked image for :" + base.name);
			}
			if (this.item.hasCondition)
			{
				conditionObject.alpha = 1f;
				conditionFill.fillAmount = this.item.conditionNormalized;
			}
			else
			{
				conditionObject.alpha = 0f;
				conditionFill.fillAmount = 0f;
			}
			this.item.UpdateAmountDisplay(amountText);
		}
		else
		{
			iconContents.alpha = 0f;
			SelectedItem.ClearIfSelected(this);
		}
	}

	protected override void OnValidate()
	{
		base.OnValidate();
		slot = base.transform.GetSiblingIndex();
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		SelectedItem.TrySelect(this);
	}

	public override void Select()
	{
		animator.SetBool("selected", value: true);
	}

	public void Deselect()
	{
		animator.SetBool("selected", value: false);
	}

	private void OnDroppedValue(DragInfo dropInfo)
	{
		if (dropInfo.item != null)
		{
			ItemContainer value = container.GetValue<ItemContainer>();
			if (value != null)
			{
				LocalPlayer.MoveItem(dropInfo.item.uid, value.uid, slot, dropInfo.amount);
			}
		}
	}
}
