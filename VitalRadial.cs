// DecompilerFi decompiler from Assembly-CSharp.dll class: VitalRadial
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class VitalRadial : MonoBehaviour
{
	public VariableReference value;

	public Image image;

	public float minimumValue;

	public float maximumValue;

	private void Update()
	{
		float num = Time.realtimeSinceStartup * 0.2f % 1f;
		if (value.isValid)
		{
			num = Mathf.InverseLerp(minimumValue, maximumValue, value.floatValue);
		}
		image.fillAmount = 1f - num;
	}
}
