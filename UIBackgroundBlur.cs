// DecompilerFi decompiler from Assembly-CSharp.dll class: UIBackgroundBlur
using System.Linq;

public class UIBackgroundBlur : ListComponent<UIBackgroundBlur>
{
	public float amount = 1f;

	public static float currentMax
	{
		get
		{
			if (ListComponent<UIBackgroundBlur>.InstanceList.Count == 0)
			{
				return 0f;
			}
			return ListComponent<UIBackgroundBlur>.InstanceList.Max((UIBackgroundBlur x) => x.amount);
		}
	}
}
