// DecompilerFi decompiler from Assembly-CSharp.dll class: PieMenu
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteInEditMode]
public class PieMenu : UIBehaviour
{
	[Serializable]
	public class MenuOption
	{
		public string name;

		public string desc;

		public Sprite sprite;

		public bool disabled;

		public int order;

		[NonSerialized]
		public Action action;

		[NonSerialized]
		public PieOption option;

		[NonSerialized]
		public bool selected;
	}

	public Image middleBox;

	public PieShape pieBackgroundBlur;

	public PieShape pieBackground;

	public PieShape pieSelection;

	public GameObject pieOptionPrefab;

	public GameObject optionsCanvas;

	public MenuOption[] options;

	public float sliceGaps = 10f;

	[Range(0f, 1f)]
	public float outerSize = 1f;

	[Range(0f, 1f)]
	public float innerSize = 0.5f;

	[Range(0f, 1f)]
	public float iconSize = 0.8f;

	[Range(0f, 360f)]
	public float startRadius;

	[Range(0f, 360f)]
	public float radiusSize = 360f;

	public Image middleImage;

	public Text middleTitle;

	public Text middleDesc;

	public Color colorIconActive;

	public Color colorIconHovered;

	public Color colorIconDisabled;

	public Color colorBackgroundDisabled;

	public AudioClip clipOpen;

	public AudioClip clipCancel;

	public AudioClip clipChanged;

	public AudioClip clipSelected;

	public MenuOption defaultOption;

	public Animator animator;

	internal bool isClosing;

	internal MenuOption selectedOption;

	public void Clear()
	{
		options = new MenuOption[0];
	}

	public void AddOption(MenuOption option)
	{
		List<MenuOption> list = options.ToList();
		list.Add(option);
		options = list.ToArray();
	}

	public void FinishAndOpen()
	{
		SetDefaultOption();
		Rebuild();
		UpdateInteraction(allowLerp: false);
		PlayOpenSound();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		Rebuild();
	}

	public void SetDefaultOption()
	{
		defaultOption = null;
		int num = 0;
		while (true)
		{
			if (num >= options.Length)
			{
				return;
			}
			if (!options[num].disabled)
			{
				if (defaultOption == null)
				{
					defaultOption = options[num];
				}
				if (options[num].selected)
				{
					break;
				}
			}
			num++;
		}
		defaultOption = options[num];
	}

	public void PlayOpenSound()
	{
		UISound.Play(clipOpen);
	}

	public void PlayCancelSound()
	{
		UISound.Play(clipCancel);
	}

	public void Close(bool success = false)
	{
		if (!isClosing)
		{
			isClosing = true;
			UnityEngine.Object.Destroy(base.gameObject, 0.5f);
			NeedsCursor component = GetComponent<NeedsCursor>();
			if (component != null)
			{
				component.enabled = false;
			}
			if (success)
			{
				animator.SetTrigger("success");
			}
			else
			{
				animator.SetTrigger("close");
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			Rebuild();
		}
		if (pieBackground.innerSize != innerSize || pieBackground.outerSize != outerSize || pieBackground.startRadius != startRadius || pieBackground.endRadius != startRadius + radiusSize)
		{
			pieBackground.startRadius = startRadius;
			pieBackground.endRadius = startRadius + radiusSize;
			pieBackground.innerSize = innerSize;
			pieBackground.outerSize = outerSize;
			pieBackground.SetVerticesDirty();
		}
		UpdateInteraction();
	}

	public void Rebuild()
	{
		options = (from x in options
			orderby x.order
			select x).ToArray();
		while (optionsCanvas.transform.childCount > 0)
		{
			UnityEngine.Object.DestroyImmediate(optionsCanvas.transform.GetChild(0).gameObject, allowDestroyingAssets: true);
		}
		float num = radiusSize / (float)options.Length;
		for (int i = 0; i < options.Length; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(pieOptionPrefab);
			gameObject.transform.SetParent(optionsCanvas.transform, worldPositionStays: false);
			options[i].option = gameObject.GetComponent<PieOption>();
			options[i].option.UpdateOption(startRadius + (float)i * num - num * 0.25f, num, sliceGaps, options[i].name, outerSize, innerSize, iconSize, options[i].sprite);
		}
		selectedOption = null;
	}

	public void UpdateInteraction(bool allowLerp = true)
	{
		if (isClosing)
		{
			return;
		}
		Vector3 vector = UnityEngine.Input.mousePosition - new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f);
		float num = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
		if (num < 0f)
		{
			num += 360f;
		}
		float num2 = radiusSize / (float)options.Length;
		for (int i = 0; i < options.Length; i++)
		{
			float target = startRadius + (float)i * num2 + num2 * 0.5f - num2 * 0.25f;
			if ((vector.magnitude < 32f && options[i] == defaultOption) || (vector.magnitude >= 32f && Mathf.Abs(Mathf.DeltaAngle(num, target)) < num2 * 0.5f))
			{
				if (allowLerp)
				{
					pieSelection.startRadius = Mathf.MoveTowardsAngle(pieSelection.startRadius, options[i].option.background.startRadius, Time.deltaTime * Mathf.Abs(Mathf.DeltaAngle(pieSelection.startRadius, options[i].option.background.startRadius) * 30f + 10f));
					pieSelection.endRadius = Mathf.MoveTowardsAngle(pieSelection.endRadius, options[i].option.background.endRadius, Time.deltaTime * Mathf.Abs(Mathf.DeltaAngle(pieSelection.endRadius, options[i].option.background.endRadius) * 30f + 10f));
				}
				else
				{
					pieSelection.startRadius = options[i].option.background.startRadius;
					pieSelection.endRadius = options[i].option.background.endRadius;
				}
				pieSelection.SetVerticesDirty();
				middleImage.sprite = options[i].sprite;
				middleTitle.text = options[i].name;
				middleDesc.text = options[i].desc;
				options[i].option.imageIcon.color = colorIconHovered;
				if (selectedOption != options[i])
				{
					if (selectedOption != null && !options[i].disabled)
					{
						UISound.Play(clipChanged);
						animator.SetTrigger("switch");
					}
					selectedOption = options[i];
				}
			}
			else
			{
				options[i].option.imageIcon.color = colorIconActive;
			}
			if (options[i].disabled)
			{
				options[i].option.imageIcon.color = colorIconDisabled;
				options[i].option.background.color = colorBackgroundDisabled;
			}
		}
	}

	public bool DoSelect()
	{
		if (selectedOption == null)
		{
			return false;
		}
		if (selectedOption.disabled)
		{
			return false;
		}
		UISound.Play(clipSelected);
		if (selectedOption.action != null)
		{
			try
			{
				selectedOption.action();
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		return true;
	}
}
