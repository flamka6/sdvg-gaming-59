// DecompilerFi decompiler from Assembly-CSharp.dll class: FollowCamera
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
	private void LateUpdate()
	{
		if (!(MainCamera.mainCamera == null))
		{
			base.transform.position = MainCamera.position;
		}
	}
}
