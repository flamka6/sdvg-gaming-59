// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityFlag_Toggle
using UnityEngine;
using UnityEngine.Events;

public class EntityFlag_Toggle : EntityComponent<BaseEntity>
{
	public bool runClientside = true;

	public bool runServerside = true;

	public BaseEntity.Flags flag;

	[SerializeField]
	private UnityEvent onFlagEnabled = new UnityEvent();

	[SerializeField]
	private UnityEvent onFlagDisabled = new UnityEvent();

	internal bool hasRunOnce;

	internal bool lastHasFlag;

	private void OnEnable()
	{
		UpdateBaseEntity();
		if (!(base.baseEntity == null))
		{
			if (base.baseEntity.isServer)
			{
				OnSendNetworkUpdate(base.baseEntity);
			}
			else
			{
				OnPostNetworkUpdate(base.baseEntity);
			}
		}
	}

	public void DoUpdate(BaseEntity entity)
	{
		bool flag = entity.HasFlag(this.flag);
		if (!hasRunOnce || flag != lastHasFlag)
		{
			hasRunOnce = true;
			lastHasFlag = flag;
			if (flag)
			{
				onFlagEnabled.Invoke();
			}
			else
			{
				onFlagDisabled.Invoke();
			}
		}
	}

	public void OnPostNetworkUpdate(BaseEntity entity)
	{
		if (runClientside)
		{
			DoUpdate(entity);
		}
	}

	public void OnSendNetworkUpdate(BaseEntity entity)
	{
		if (runServerside)
		{
			DoUpdate(entity);
		}
	}
}
