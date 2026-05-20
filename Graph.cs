// DecompilerFi decompiler from Assembly-CSharp.dll class: Graph
using UnityEngine;
using UnityEngine.UI;

public abstract class Graph : MonoBehaviour
{
	public int Resolution = 128;

	internal float CurrentValue;

	private float[] values;

	private Image[] images;

	private HorizontalLayoutGroup layoutGroup;

	protected abstract float GetValue();

	protected abstract Color GetColor(float value);

	protected void Awake()
	{
		images = new Image[Resolution];
		values = new float[Resolution];
		for (int i = 0; i < Resolution; i++)
		{
			GameObject gameObject = new GameObject("Graph Bar " + (i + 1));
			gameObject.transform.parent = base.transform;
			gameObject.AddComponent<RectTransform>();
			gameObject.AddComponent<CanvasRenderer>();
			Image image = images[i] = gameObject.AddComponent<Image>();
			image.rectTransform.pivot = new Vector2(0.5f, 0f);
			image.rectTransform.localScale = new Vector3(1f, 0f, 1f);
		}
		layoutGroup = base.gameObject.AddComponent<HorizontalLayoutGroup>();
		layoutGroup.enabled = false;
		Invoke("ForceLayout", 0.1f);
	}

	protected void ForceLayout()
	{
		layoutGroup.enabled = false;
		layoutGroup.enabled = true;
	}

	protected void Update()
	{
		float a = 0f;
		for (int i = 0; i < values.Length - 1; i++)
		{
			a = Mathf.Max(a, values[i] = values[i + 1]);
		}
		a = Mathf.Max(a, CurrentValue = (values[values.Length - 1] = GetValue()));
		for (int j = 0; j < values.Length; j++)
		{
			Image image = images[j];
			image.rectTransform.localScale = new Vector3(1f, values[j] / a, 1f);
			image.color = GetColor(values[j]);
		}
	}
}
