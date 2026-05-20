// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseMetabolism
using UnityEngine;

public static class BaseMetabolism
{
	public const float targetHeartRate = 0.1f;
}
public abstract class BaseMetabolism<T> : EntityComponent<T> where T : BaseCombatEntity
{
	protected T owner;

	public MetabolismAttribute calories = new MetabolismAttribute();

	public MetabolismAttribute hydration = new MetabolismAttribute();

	public MetabolismAttribute heartrate = new MetabolismAttribute();

	public virtual void Reset()
	{
		calories.Reset();
		hydration.Reset();
		heartrate.Reset();
	}

	protected virtual void OnDisable()
	{
		owner = (T)null;
	}

	public bool ShouldDie()
	{
		return (bool)(Object)owner && owner.Health() <= 0f;
	}

	public virtual MetabolismAttribute FindAttribute(MetabolismAttribute.Type type)
	{
		switch (type)
		{
		case MetabolismAttribute.Type.Calories:
			return calories;
		case MetabolismAttribute.Type.Hydration:
			return hydration;
		case MetabolismAttribute.Type.Heartrate:
			return heartrate;
		default:
			return null;
		}
	}
}
