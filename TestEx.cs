// DecompilerFi decompiler from Assembly-CSharp.dll class: TestEx
using System;

public class TestEx<T1>
{
	private event Func<T1, bool> onEvent;

	public void Add(Func<T1, bool> func)
	{
		this.onEvent = (Func<T1, bool>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Func<T1, bool> func)
	{
		this.onEvent = (Func<T1, bool>)Delegate.Remove(this.onEvent, func);
	}

	public void Clear()
	{
		this.onEvent = null;
	}

	public void Run(T1 a)
	{
		if (this.onEvent != null)
		{
			this.onEvent(a);
		}
	}

	public bool AllTrue(T1 a)
	{
		if (this.onEvent == null)
		{
			return false;
		}
		Delegate[] invocationList = this.onEvent.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Func<T1, bool> func = (Func<T1, bool>)invocationList[i];
			if (!func(a))
			{
				return false;
			}
		}
		return true;
	}

	public bool AnyTrue(T1 a)
	{
		if (this.onEvent == null)
		{
			return false;
		}
		Delegate[] invocationList = this.onEvent.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Func<T1, bool> func = (Func<T1, bool>)invocationList[i];
			if (func(a))
			{
				return true;
			}
		}
		return false;
	}
}
public class TestEx<T1, T2>
{
	private event Func<T1, T2, bool> onEvent;

	public void Add(Func<T1, T2, bool> func)
	{
		this.onEvent = (Func<T1, T2, bool>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Func<T1, T2, bool> func)
	{
		this.onEvent = (Func<T1, T2, bool>)Delegate.Remove(this.onEvent, func);
	}

	public void Clear()
	{
		this.onEvent = null;
	}

	public void Run(T1 a, T2 b)
	{
		if (this.onEvent != null)
		{
			this.onEvent(a, b);
		}
	}

	public bool AllTrue(T1 a, T2 b)
	{
		if (this.onEvent == null)
		{
			return false;
		}
		Delegate[] invocationList = this.onEvent.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Func<T1, T2, bool> func = (Func<T1, T2, bool>)invocationList[i];
			if (!func(a, b))
			{
				return false;
			}
		}
		return true;
	}

	public bool AnyTrue(T1 a, T2 b)
	{
		if (this.onEvent == null)
		{
			return false;
		}
		Delegate[] invocationList = this.onEvent.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Func<T1, T2, bool> func = (Func<T1, T2, bool>)invocationList[i];
			if (func(a, b))
			{
				return true;
			}
		}
		return false;
	}
}
