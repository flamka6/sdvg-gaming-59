// DecompilerFi decompiler from Assembly-CSharp.dll class: Barricade
public class Barricade : BaseCombatEntity
{
	public float reflectDamage = 5f;

	public GameObjectRef reflectEffect;

	public override void Load(LoadInfo info)
	{
		base.Load(info);
	}

	public override bool DisplayHealthInfo()
	{
		return true;
	}
}
