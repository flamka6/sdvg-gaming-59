// DecompilerFi decompiler from Assembly-CSharp.dll class: DropMe
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class DropMe : MonoBehaviour, IEventSystemHandler, IDropHandler
{
	public string[] droppableTypes;

	public bool Accepts(DragMe drag)
	{
		return droppableTypes.Contains(drag.dragType);
	}

	public void StopHighlight()
	{
	}

	public void StartHighlight()
	{
	}

	public virtual void OnDrop(PointerEventData eventData)
	{
		if (!(DragMe.dragging == null) && Accepts(DragMe.dragging) && DragMe.data != null)
		{
			object data = DragMe.data;
			if (data == null)
			{
				UnityEngine.Debug.LogWarning("DropMe.OnDrop - no value");
			}
			else
			{
				BroadcastMessage("OnDroppedValue", data, SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
