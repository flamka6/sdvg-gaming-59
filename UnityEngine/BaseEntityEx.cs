// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.BaseEntityEx
namespace UnityEngine
{
	public static class BaseEntityEx
	{
		public static BaseEntity ToBaseEntity(this GameObject go)
		{
			return go.transform.root.GetComponent<IEntitySource>()?.GetEntity();
		}
	}
}
