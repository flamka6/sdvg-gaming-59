// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerNameTag
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameTag : MonoBehaviour
{
	public Canvas canvas;

	public Text text;

	public Color nametagColor;

	public float minDistance = 3f;

	public float maxDistance = 10f;

	public Vector3 positionOffset;

	public void Initialize(BasePlayer player)
	{
		string text = player.displayName;
		if (text.Length >= 20)
		{
			text = text.Substring(0, 18) + "..";
		}
		if (text.Trim().Length < 2)
		{
			text = "Blaster :D";
		}
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	private void OnEnable()
	{
		InvokeRepeating("DoCheck", 1f, UnityEngine.Random.Range(0.9f, 1.1f));
	}

	private void DoCheck()
	{
		if (!(MainCamera.mainCamera == null))
		{
			float num = MainCamera.Distance(base.transform.parent.position);
			canvas.enabled = (num < maxDistance);
		}
	}

	private void LateUpdate()
	{
		if (canvas.enabled && !(MainCamera.mainCamera == null) && !(base.transform.parent == null))
		{
			UpdateNameColor();
			base.transform.position = base.transform.parent.position + positionOffset;
		}
	}

	private Color GetAmbientColor()
	{
		if (TOD_Sky.Instance == null)
		{
			return new Color(1f, 1f, 1f, 1f);
		}
		return TOD_Sky.Instance.CloudColor;
	}

	private void UpdateNameColor()
	{
		if (!(MainCamera.mainCamera == null))
		{
			float value = MainCamera.Distance(base.transform.parent.position);
			canvas.enabled = true;
			float num = Mathf.InverseLerp(maxDistance, minDistance, value);
			Color color = nametagColor * GetAmbientColor();
			color += nametagColor * num * 0.02f;
			color.a = ((!nametags.enabled) ? 0f : num);
			if (text != null)
			{
				text.color = color;
			}
		}
	}
}
