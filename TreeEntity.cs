// DecompilerFi decompiler from Assembly-CSharp.dll class: TreeEntity
public class TreeEntity : BaseEntity
{
	public float health;

	public ProtectionProperties protection;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
	}

	public override bool ShouldLerp()
	{
		return false;
	}

	public override void OnAttacked(HitInfo info)
	{
	}
}
