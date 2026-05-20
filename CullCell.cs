// DecompilerFi decompiler from Assembly-CSharp.dll class: CullCell
using System.Collections.Generic;

public class CullCell
{
	public bool Visible;

	public List<ICullable> Members = new List<ICullable>();

	public void EnterView()
	{
		Visible = true;
		for (int i = 0; i < Members.Count; i++)
		{
			Members[i].EnterView();
		}
	}

	public void LeaveView()
	{
		Visible = false;
		for (int i = 0; i < Members.Count; i++)
		{
			Members[i].LeaveView();
		}
	}
}
