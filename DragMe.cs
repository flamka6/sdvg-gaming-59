// DecompilerFi decompiler from Assembly-CSharp.dll class: DragMe
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragMe : MonoBehaviour, IEventSystemHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
	public static DragMe dragging;

	public static GameObject dragIcon;

	public static object data;

	public string dragType = "generic";

	public VariableReference variableData;

	public Image iconImage;

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		OnEndDrag(eventData);
		data = variableData.GetValue();
		if (data == null)
		{
			return;
		}
		dragging = this;
		Canvas component = base.transform.root.GetComponent<Canvas>();
		if ((bool)component)
		{
			dragIcon = new GameObject("Drag Icon");
			dragIcon.transform.SetParent(component.transform, worldPositionStays: false);
			dragIcon.transform.SetAsLastSibling();
			CanvasGroup canvasGroup = dragIcon.AddComponent<CanvasGroup>();
			canvasGroup.interactable = false;
			canvasGroup.alpha = 0.8f;
			canvasGroup.blocksRaycasts = false;
			Image image = dragIcon.AddComponent<Image>();
			image.rectTransform.sizeDelta = new Vector2(32f, 32f);
			if ((bool)iconImage)
			{
				image.sprite = iconImage.sprite;
			}
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (!(dragIcon == null))
		{
			Vector3 worldPoint = default(Vector3);
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(base.transform as RectTransform, eventData.position, eventData.pressEventCamera, out worldPoint))
			{
				dragIcon.transform.position = worldPoint;
			}
		}
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		dragging = null;
		data = null;
		if ((bool)dragIcon)
		{
			UnityEngine.Object.Destroy(dragIcon);
		}
	}

	internal DropMe FindTarget(GameObject obj)
	{
		if (obj == null)
		{
			return null;
		}
		DropMe component = obj.GetComponent<DropMe>();
		if ((bool)component && component.Accepts(this))
		{
			return component;
		}
		component = obj.GetComponentInParent<DropMe>();
		if ((bool)component && component.Accepts(this))
		{
			return component;
		}
		return null;
	}
}
