// DecompilerFi decompiler from Assembly-CSharp.dll class: EventEx
using System;

public class EventEx<T1, T2, T3, T4>
{
	private event Action<T1, T2, T3, T4> onEvent;

	public void Add(Action<T1, T2, T3, T4> func)
	{
		this.onEvent = (Action<T1, T2, T3, T4>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Action<T1, T2, T3, T4> func)
	{
		this.onEvent = (Action<T1, T2, T3, T4>)Delegate.Remove(this.onEvent, func);
	}

	public void Clear()
	{
		this.onEvent = null;
	}

	public void Run(T1 a, T2 b, T3 c, T4 d)
	{
		if (this.onEvent != null)
		{
			this.onEvent(a, b, c, d);
		}
	}
}
public class EventEx<T1, T2, T3>
{
	protected event Action<T1, T2, T3> onEvent;

	public void Add(Action<T1, T2, T3> func)
	{
		this.onEvent = (Action<T1, T2, T3>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Action<T1, T2, T3> func)
	{
		this.onEvent = (Action<T1, T2, T3>)Delegate.Remove(this.onEvent, func);
	}

	public void Clear()
	{
		this.onEvent = null;
	}

	public void Run(T1 a, T2 b, T3 c)
	{
		if (this.onEvent != null)
		{
			this.onEvent(a, b, c);
		}
	}
}
public class EventEx<T1, T2>
{
	private event Action<T1, T2> onEvent;

	public void Add(Action<T1, T2> func)
	{
		this.onEvent = (Action<T1, T2>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Action<T1, T2> func)
	{
		this.onEvent = (Action<T1, T2>)Delegate.Remove(this.onEvent, func);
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
}
public class EventEx<T1>
{
	private event Action<T1> onEvent;

	public void Add(Action<T1> func)
	{
		this.onEvent = (Action<T1>)Delegate.Combine(this.onEvent, func);
	}

	public void Remove(Action<T1> func)
	{
		this.onEvent = (Action<T1>)Delegate.Remove(this.onEvent, func);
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
}
