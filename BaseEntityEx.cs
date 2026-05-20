// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseEntityEx
public static class BaseEntityEx
{
	public static bool IsValid(this BaseEntity ent)
	{
		if (ent == null)
		{
			return false;
		}
		if (ent.net == null)
		{
			return false;
		}
		return true;
	}

	public static bool IsActive(this BaseEntity entity)
	{
		return entity.IsValid() && entity.gameObject.activeInHierarchy;
	}
}
