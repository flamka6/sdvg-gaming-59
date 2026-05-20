// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemDefinition
using Rust;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemDefinition : MonoBehaviour
{
	public class Task
	{
		private static List<Task> taskList = new List<Task>();

		public int id;

		public float endTime;

		public ItemDefinition definition;

		public Task()
		{
			taskList.Add(this);
		}

		public static Task Find(int taskid)
		{
			return taskList.FirstOrDefault((Task x) => x.id == taskid);
		}

		public void Start(float timeLeft)
		{
			endTime = Time.realtimeSinceStartup + timeLeft;
		}

		public void Finish(bool success)
		{
			taskList.Remove(this);
			definition.tasks.Remove(this);
		}
	}

	[Serializable]
	public struct Condition
	{
		public bool enabled;

		[Tooltip("The maximum condition this item type can have, new items will start with this value")]
		public float max;

		[Tooltip("If false then item will destroy when condition reaches 0")]
		public bool repairable;
	}

	[Serializable]
	public struct WorldModel
	{
		public GameObject gameObject;
	}

	private List<Task> tasks = new List<Task>();

	public int itemid;

	public string shortname;

	public Translate.Phrase displayName;

	public Translate.Phrase displayDescription;

	public Sprite iconSprite;

	public ItemCategory category;

	public int stackable;

	public Rarity rarity;

	public Condition condition;

	public WorldModel worldModel;

	public bool hasTasks => tasks.Count > 0;

	public int taskCount => tasks.Count;

	public int taskWaitingCount => tasks.Count((Task x) => x.endTime == 0f);

	public Task activeTask => tasks.FirstOrDefault((Task x) => x.endTime > 0f);

	public void CreateTask(int taskID)
	{
		Task task = new Task();
		task.id = taskID;
		task.definition = this;
		Task item = task;
		tasks.Add(item);
	}

	public void OnValidate()
	{
	}
}
