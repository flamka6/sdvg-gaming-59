// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.AnimatorEx
namespace UnityEngine
{
	public static class AnimatorEx
	{
		public static void SetLayersWeight(this Animator anim, string strNamePartial, float fWeight)
		{
			for (int i = 0; i < anim.layerCount; i++)
			{
				string layerName = anim.GetLayerName(i);
				if (layerName.StartsWith(strNamePartial))
				{
					anim.SetLayerWeight(i, fWeight);
				}
			}
		}

		public static float GetLayersWeight(this Animator anim, string strNamePartial)
		{
			for (int i = 0; i < anim.layerCount; i++)
			{
				string layerName = anim.GetLayerName(i);
				if (layerName.StartsWith(strNamePartial))
				{
					return anim.GetLayerWeight(i);
				}
			}
			return 0f;
		}
	}
}
