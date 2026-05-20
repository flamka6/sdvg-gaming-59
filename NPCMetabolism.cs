// DecompilerFi decompiler from Assembly-CSharp.dll class: NPCMetabolism
public class NPCMetabolism : BaseMetabolism<BaseNPC>
{
	public StaminaAttribute stamina = new StaminaAttribute();

	public MetabolismAttribute sleep = new MetabolismAttribute();

	public bool gizmos;

	public override void Awake()
	{
		base.Awake();
		stamina.Init(GetComponent<BaseNPC>().locomotion);
	}
}
