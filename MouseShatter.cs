// DecompilerFi decompiler from Assembly-CSharp.dll class: MouseShatter
using UnityEngine;

public class MouseShatter : MonoBehaviour
{
	public ShatterScheduler scheduler;

	public void Update()
	{
		if (Input.GetMouseButtonDown(0) && Physics.Raycast(Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition), out RaycastHit hitInfo))
		{
			if (scheduler != null)
			{
				scheduler.AddTask(new ShatterTask(hitInfo.collider.gameObject, hitInfo.point));
			}
			else
			{
				hitInfo.collider.SendMessage("Shatter", hitInfo.point, SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
