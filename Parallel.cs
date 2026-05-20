// DecompilerFi decompiler from Assembly-CSharp.dll class: Parallel
using System;
using System.Collections;
using UnityEngine;

public static class Parallel
{
	public static void For(int fromInclusive, int toExclusive, Action<int> action)
	{
		For(fromInclusive, toExclusive, Environment.ProcessorCount, action);
	}

	public static void For(int fromInclusive, int toExclusive, int threads, Action<int> action)
	{
		int num = toExclusive - fromInclusive;
		int chunk_size = num / threads;
		if (threads * chunk_size < num)
		{
			chunk_size++;
		}
		Action<int> action2 = delegate(int thread_id)
		{
			int num2 = thread_id * chunk_size;
			int num3 = Mathf.Min(num2 + chunk_size, toExclusive);
			for (int k = num2; k < num3; k++)
			{
				action(k);
			}
		};
		IAsyncResult[] array = new IAsyncResult[threads];
		for (int i = 0; i < threads; i++)
		{
			array[i] = action2.BeginInvoke(i, null, null);
		}
		for (int j = 0; j < threads; j++)
		{
			action2.EndInvoke(array[j]);
		}
	}

	public static IEnumerator Coroutine(Action action)
	{
		IAsyncResult asyncResult = action.BeginInvoke(null, null);
		while (!asyncResult.IsCompleted)
		{
			yield return new WaitForEndOfFrame();
		}
		action.EndInvoke(asyncResult);
	}
}
