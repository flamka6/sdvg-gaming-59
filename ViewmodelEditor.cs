// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewmodelEditor
using System.Linq;
using UnityEngine;

public class ViewmodelEditor : SingletonComponent<ViewmodelEditor>
{
	private Vector3 view = default(Vector3);

	private bool meleeHit;

	private void OnGUI()
	{
		DrawWeaponSwitch(new Rect(Screen.width - 220, 20f, 200f, Screen.height - 40));
		GUI.Box(new Rect((float)Screen.width * 0.5f - 2f, (float)Screen.height * 0.5f - 2f, 4f, 4f), string.Empty);
		if (BaseViewModel.ActiveModel == null)
		{
			return;
		}
		int num = 30;
		int num2 = 10;
		int num3 = 120;
		int num4 = 20;
		if (BaseViewModel.ActiveModel.ironSights != null)
		{
			if (GUI.Button(new Rect(20f, num4, num3, 30f), "Ironsights On"))
			{
				BaseViewModel.ActiveModel.ironSights.Enabled = true;
			}
			num4 += num + num2;
			if (GUI.Button(new Rect(20f, num4, num3, 30f), "Ironsights Off"))
			{
				BaseViewModel.ActiveModel.ironSights.Enabled = false;
			}
			num4 += num + num2;
		}
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "attack"))
		{
			BaseViewModel.ActiveModel.TriggerAttack();
			meleeHit = false;
		}
		num4 += num + num2;
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "attack2"))
		{
			BaseViewModel.ActiveModel.TriggerAttack2();
			meleeHit = false;
		}
		num4 += num + num2;
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "melee hit"))
		{
			BaseViewModel.ActiveModel.TriggerAttack();
			meleeHit = true;
		}
		num4 += num + num2;
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "ready"))
		{
			BaseViewModel.ActiveModel.TriggerReady();
		}
		num4 += num + num2;
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "cancel"))
		{
			BaseViewModel.ActiveModel.TriggerCancel();
		}
		num4 += num + num2;
		if (GUI.Button(new Rect(20f, num4, num3, 30f), "empty"))
		{
			BaseViewModel.ActiveModel.TriggerEmpty();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		string @string = PlayerPrefs.GetString("EditorViewmodel");
		BaseViewModel[] componentsInChildren = GetComponentsInChildren<BaseViewModel>(includeInactive: true);
		BaseViewModel[] array = componentsInChildren;
		foreach (BaseViewModel baseViewModel in array)
		{
			baseViewModel.gameObject.SetActive(value: false);
			if (@string == baseViewModel.name)
			{
				baseViewModel.gameObject.SetActive(value: true);
			}
		}
	}

	private void DrawWeaponSwitch(Rect rect)
	{
		BaseViewModel[] array = (from x in GetComponentsInChildren<BaseViewModel>(includeInactive: true)
			orderby x.name
			select x).ToArray();
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].gameObject.activeSelf)
			{
				num = i;
			}
		}
		string[] texts = (from x in array
			select x.name).ToArray();
		int num2 = GUI.SelectionGrid(rect, num, texts, 1);
		if (num2 != num && num2 >= 0)
		{
			if (num >= 0)
			{
				array[num].gameObject.SetActive(value: false);
			}
			array[num2].gameObject.SetActive(value: true);
			PlayerPrefs.SetString("EditorViewmodel", array[num2].name);
		}
	}

	private void Update()
	{
		if ((bool)BaseViewModel.ActiveModel)
		{
			Camera.main.fieldOfView = 75f;
			if (Input.GetButton("FIRE_SECONDARY"))
			{
				view.y += UnityEngine.Input.GetAxis("Mouse X") * 3f;
				view.x -= UnityEngine.Input.GetAxis("Mouse Y") * 3f;
			}
			Camera.main.transform.rotation = Quaternion.Euler(view);
			Vector3 vector = Vector3.zero;
			if (Input.GetButton("FORWARD"))
			{
				vector += Vector3.forward;
			}
			if (Input.GetButton("BACKWARD"))
			{
				vector += Vector3.back;
			}
			if (Input.GetButton("LEFT"))
			{
				vector += Vector3.left;
			}
			if (Input.GetButton("RIGHT"))
			{
				vector += Vector3.right;
			}
			Camera.main.transform.position += base.transform.rotation * vector * 0.2f;
			BaseViewModel.ActiveModel.OnCameraPositionChanged(Camera.main);
			BaseScreenShake.Apply(Camera.main, BaseViewModel.ActiveModel);
		}
	}

	public void DoAnimationEvent(string name)
	{
		if (!(BaseViewModel.ActiveModel == null) && name == "Strike")
		{
			if (meleeHit)
			{
				BaseViewModel.ActiveModel.TriggerAttack2();
			}
			meleeHit = false;
		}
	}
}
