// DecompilerFi decompiler from Assembly-CSharp.dll class: EnvSync
using System;

public class EnvSync : PointEntity
{
	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.environment != null && (bool)TOD_Sky.Instance)
		{
			TOD_Sky.Instance.Cycle.DateTime = DateTime.FromBinary(info.msg.environment.dateTime);
		}
	}
}
