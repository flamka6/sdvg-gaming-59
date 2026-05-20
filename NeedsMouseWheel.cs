// DecompilerFi decompiler from Assembly-CSharp.dll class: NeedsMouseWheel
public class NeedsMouseWheel : ListComponent<NeedsMouseWheel>
{
	public static bool AnyActive()
	{
		return ListComponent<NeedsMouseWheel>.InstanceList.Count > 0;
	}
}
