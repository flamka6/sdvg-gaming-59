// DecompilerFi decompiler from Assembly-CSharp.dll class: DevPlayerAnimation
using UnityEngine;

public class DevPlayerAnimation : MonoBehaviour
{
	public PlayerModel playerModel;

	public ModelState modelState = new ModelState();

	internal Vector3 viewOffset = default(Vector3);

	internal HoldType holdType;

	internal int holdTypesIndex;

	internal string flinchType = string.Empty;

	internal string[] flinchTypes = new string[10]
	{
		"head",
		"torso1",
		"torso2",
		"torso3",
		"right_arm",
		"right_hand",
		"right_leg",
		"left_leg",
		"left_hand",
		"left_arm"
	};

	internal int flinchTypesIndex;

	internal bool showEyeLine;

	internal bool aimAtCamera;

	internal int modelLOD = -1;

	private float yPos;

	private void Start()
	{
		playerModel.AlwaysAnimate(b: true);
	}

	private void Update()
	{
		playerModel.FrameUpdate();
		if (aimAtCamera)
		{
			playerModel.aimAt = Camera.main.transform.position;
		}
		else
		{
			playerModel.aimAt = base.transform.position + base.transform.forward * 5f + playerModel.transform.localToWorldMatrix.MultiplyPoint(viewOffset);
		}
		playerModel.SetHoldType(holdType);
		playerModel.UpdateModelState(modelState);
		if (showEyeLine)
		{
			DDraw.Arrow(base.transform.position, playerModel.aimAt, 0.1f, Color.yellow, Time.deltaTime);
		}
	}

	private void OnDrawGizmos()
	{
		if (showEyeLine)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(base.transform.position, playerModel.aimAt);
		}
	}

	private float Slider(string strName, float value, float low, float high, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		float result = GUI.HorizontalSlider(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value, low, high);
		yPos += 20f;
		return result;
	}

	private string TextArea(string strName, string value, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		string result = GUI.TextArea(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value);
		yPos += 20f;
		return result;
	}

	private bool Checkbox(string strName, bool value, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		bool result = GUI.Toggle(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value, string.Empty);
		yPos += 20f;
		return result;
	}

	private bool Button(string strName, float w)
	{
		bool result = GUI.Button(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), strName);
		yPos += 20f;
		return result;
	}

	private void OnGUI()
	{
		float num = (float)Screen.width * 0.2f;
		GUI.BeginGroup(new Rect((float)Screen.width - num - 20f, 20f, num, 550f));
		GUI.Box(new Rect(0f, 0f, num, 550f), "Player Animation");
		num -= 40f;
		GUI.BeginGroup(new Rect(20f, 30f, num, 500f));
		yPos = 0f;
		playerModel.speedOverride.y = 0f;
		playerModel.speedOverride.z = Slider("Forward", playerModel.speedOverride.z, -10f, 10f, num);
		playerModel.speedOverride.x = Slider("Sideward", playerModel.speedOverride.x, -10f, 10f, num);
		viewOffset.y = Slider("Look Up", viewOffset.y, -10f, 10f, num);
		viewOffset.x = Slider("Look L/R", viewOffset.x, -10f, 10f, num);
		yPos += 5f;
		int num2 = (int)Slider("HoldType", holdTypesIndex, 0f, 17f, num);
		TextArea(string.Empty, holdType.ToString(), num);
		modelState.ducked = Checkbox("Ducked", modelState.ducked, num);
		modelState.onground = Checkbox("Grounded", modelState.onground, num);
		modelState.sleeping = Checkbox("Sleeping", modelState.sleeping, num);
		modelState.waterLevel = Slider("WaterLevel", modelState.waterLevel, 0f, 1f, num);
		modelState.aiming = Slider("Aiming", modelState.aiming, 0f, 1f, num);
		showEyeLine = Checkbox("Eye Line", showEyeLine, num);
		aimAtCamera = Checkbox("Aim @ Cam", aimAtCamera, num);
		if (Button("Deploy", num))
		{
			playerModel.Deploy();
		}
		if (Button("Attack", num))
		{
			playerModel.Attack();
		}
		if (Button("Reload", num))
		{
			playerModel.Reload();
		}
		if (Button("Holster", num))
		{
			playerModel.Holster();
		}
		int num3 = (int)Slider("Flinch Location", flinchTypesIndex, 0f, 9f, num);
		flinchType = TextArea(string.Empty, flinchType, num);
		if (Button("Flinch", num))
		{
			playerModel.Flinch();
		}
		int num4 = (int)Slider("LOD", modelLOD, -1f, 3f, num);
		float num5 = Slider("SkinCol", playerModel.skinColor, 0f, 1f, num);
		float num6 = Slider("SkinNum", playerModel.skinNumber, 0f, 1f, num);
		float num7 = Slider("MeshNum", playerModel.meshNumber, 0f, 1f, num);
		GUI.EndGroup();
		GUI.EndGroup();
		if (num3 != flinchTypesIndex)
		{
			flinchType = flinchTypes[num3];
			flinchTypesIndex = num3;
		}
		if (num2 != holdTypesIndex)
		{
			holdType = (HoldType)num2;
			holdTypesIndex = num2;
		}
		if (num4 != modelLOD)
		{
			playerModel.GetComponent<LODGroup>().ForceLOD(num4);
			modelLOD = num4;
		}
		if (num5 != playerModel.skinColor)
		{
			playerModel.skinColor = num5;
			playerModel.Rebuild();
		}
		if (num6 != playerModel.skinNumber)
		{
			playerModel.skinNumber = num6;
			playerModel.Rebuild();
		}
		if (num7 != playerModel.meshNumber)
		{
			playerModel.meshNumber = num7;
			playerModel.Rebuild();
		}
	}
}
