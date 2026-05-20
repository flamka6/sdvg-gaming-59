// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.ColorEx
namespace UnityEngine
{
	public static class ColorEx
	{
		public static string ToHex(this Color32 color)
		{
			return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
		}
	}
}
