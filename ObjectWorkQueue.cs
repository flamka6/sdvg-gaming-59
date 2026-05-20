// DecompilerFi decompiler from Assembly-CSharp.dll class: ObjectWorkQueue
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public abstract class ObjectWorkQueue<T>
{
	protected Queue<T> queue = new Queue<T>();

	protected HashSet<T> containerTest = new HashSet<T>();

	public string queueName = "Untitled ObjectWorkQueue";

	public long warnTime = 200L;

	public long totalProcessed;

	public double totalTime;

	public int queueProcessedLast;

	public double lastMS;

	public int hashsetMaxLength;

	public int queueLength => queue.Count;

	public ObjectWorkQueue()
	{
		queueName = GetType().FullName;
	}

	public void Clear()
	{
		queue.Clear();
		queue = new Queue<T>();
		containerTest.Clear();
		if (hashsetMaxLength > 256)
		{
			containerTest = new HashSet<T>();
			hashsetMaxLength = 0;
		}
	}

	public void RunQueue(double maximumMilliseconds)
	{
		if (queue.Count != 0)
		{
			SortQueue();
			using (new TimeWarning(queueName, warnTime))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				queueProcessedLast = 0;
				while (queue.Count() > 0)
				{
					queueProcessedLast++;
					totalProcessed++;
					T val = queue.Dequeue();
					containerTest.Remove(val);
					if (val != null)
					{
						RunJob(val);
					}
					if (stopwatch.Elapsed.TotalMilliseconds >= maximumMilliseconds)
					{
						break;
					}
				}
				lastMS = stopwatch.Elapsed.TotalMilliseconds;
				totalTime += lastMS;
			}
			if (queue.Count == 0)
			{
				Clear();
			}
		}
	}

	public void Add(T bb)
	{
		if (!Contains(bb) && ShouldAdd(bb))
		{
			queue.Enqueue(bb);
			containerTest.Add(bb);
			hashsetMaxLength = Mathf.Max(containerTest.Count, hashsetMaxLength);
		}
	}

	public bool Contains(T bb)
	{
		return containerTest.Contains(bb);
	}

	protected virtual void SortQueue()
	{
	}

	protected virtual bool ShouldAdd(T bb)
	{
		return true;
	}

	protected abstract void RunJob(T entity);

	public string Info()
	{
		return $"{queueLength:n0}, lastMS: {queueProcessedLast:n0}, tot: {totalProcessed:n0}, totMS: {totalTime:n0} ";
	}
}
