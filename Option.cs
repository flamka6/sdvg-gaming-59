// DecompilerFi decompiler from Assembly-CSharp.dll class: Option
using System;
using UnityEngine;

namespace GameMenu
{
	public struct Option
	{
		public string title;

		public string desc;

		public string icon;

		public Action function;

		public bool disabled;

		public Func<bool> testEnable;

		public int order;

		public Sprite iconSprite;

		public string command;
	}
}
