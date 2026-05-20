// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.QuaternionEx
namespace UnityEngine
{
	public static class QuaternionEx
	{
		public static Quaternion AlignToNormal(this Quaternion rot, Vector3 normal)
		{
			return Quaternion.FromToRotation(Vector3.up, normal) * rot;
		}
	}
}
