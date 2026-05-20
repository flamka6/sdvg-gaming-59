// DecompilerFi decompiler from Assembly-CSharp.dll class: ShatterOnCollision
using UnityEngine;

public class ShatterOnCollision : MonoBehaviour
{
	public ShatterScheduler scheduler;

	public float requiredForce = 1f;

	public float cooldownTime = 0.5f;

	private float timeSinceInstantiated;

	public void Update()
	{
		timeSinceInstantiated += Time.deltaTime;
	}

	public void OnCollisionEnter(Collision collision)
	{
		if (!(timeSinceInstantiated >= cooldownTime) || !(collision.relativeVelocity.magnitude >= requiredForce))
		{
			return;
		}
		ContactPoint[] contacts = collision.contacts;
		int num = 0;
		ContactPoint contactPoint;
		while (true)
		{
			if (num < contacts.Length)
			{
				contactPoint = contacts[num];
				if (contactPoint.otherCollider == collision.collider)
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		if (scheduler != null)
		{
			scheduler.AddTask(new ShatterTask(contactPoint.thisCollider.gameObject, contactPoint.point));
		}
		else
		{
			contactPoint.thisCollider.SendMessage("Shatter", contactPoint.point, SendMessageOptions.DontRequireReceiver);
		}
	}
}
