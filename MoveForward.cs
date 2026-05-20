// DecompilerFi decompiler from Assembly-CSharp.dll class: MoveForward
using UnityEngine;

public class MoveForward : MonoBehaviour
{
	public float Speed = 2f;

	protected void Update()
	{
		GetComponent<Rigidbody>().velocity = Speed * base.transform.forward;
	}
}
