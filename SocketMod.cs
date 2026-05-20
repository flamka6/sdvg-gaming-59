// DecompilerFi decompiler from Assembly-CSharp.dll class: SocketMod
using System;

public class SocketMod : PrefabAttribute
{
	public virtual bool DoCheck(Construction.Placement place)
	{
		return false;
	}

	public virtual void ModifyPlacement(Construction.Placement place)
	{
	}

	protected override Type GetIndexedType()
	{
		return typeof(SocketMod);
	}
}
