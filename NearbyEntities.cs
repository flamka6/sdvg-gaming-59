// DecompilerFi decompiler from Assembly-CSharp.dll class: NearbyEntities
public class NearbyEntities : TriggerBase
{
	internal override void OnEntityEnter(BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (!(ent == null) && !ent.isServer)
		{
			ent.NearToCameraEnter();
		}
	}

	internal override void OnEntityLeave(BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (!(ent == null) && !ent.isServer)
		{
			ent.NearToCameraLeave();
		}
	}
}
