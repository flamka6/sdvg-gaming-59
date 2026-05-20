// DecompilerFi decompiler from Assembly-CSharp.dll class: AnimationEvents
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
	public Transform rootObject;

	public HeldEntity targetEntity;

	public bool IsBusy;

	private void OnEnable()
	{
		if (rootObject == null)
		{
			rootObject = base.transform;
		}
	}

	public void SetBusy(int i)
	{
		IsBusy = (i != 0);
	}

	public void Hide(string childName)
	{
		Transform transform = base.transform.Find(childName);
		if ((bool)transform)
		{
			transform.gameObject.GetComponent<Renderer>().enabled = false;
		}
	}

	public void Show(string childName)
	{
		Transform transform = base.transform.Find(childName);
		if ((bool)transform)
		{
			transform.gameObject.GetComponent<Renderer>().enabled = true;
		}
	}

	public void DoEffect(string strEvent)
	{
		Effect.client.Run("fx/" + strEvent, base.gameObject);
	}

	public void Broadcast(string strEvent)
	{
		rootObject.BroadcastMessage(strEvent, SendMessageOptions.DontRequireReceiver);
	}

	public void Message(string strEvent)
	{
		rootObject.SendMessage(strEvent, SendMessageOptions.DontRequireReceiver);
	}

	public void Event(string name)
	{
		if (SingletonComponent<ViewmodelEditor>.Instance != null)
		{
			SingletonComponent<ViewmodelEditor>.Instance.DoAnimationEvent(name);
		}
		if ((bool)targetEntity)
		{
			targetEntity.OnViewmodelEvent(name);
		}
	}

	public void Strike()
	{
		Event("Strike");
	}
}
