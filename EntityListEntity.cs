// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityListEntity
using UnityEngine;
using UnityEngine.UI;

public class EntityListEntity : MonoBehaviour
{
	public BaseEntity entity;

	public Text lblName;

	public Text lblID;

	public Image imgPos;

	public Image imgNet;

	internal uint lastLoad;

	internal Vector3 lastPos;

	public void SetEntity(BaseEntity ent)
	{
		entity = ent;
		lblName.text = entity.name;
		lblID.text = entity.net.ID.ToString();
	}

	private void Update()
	{
		if (!entity.IsValid())
		{
			lblName.text = "null";
			return;
		}
		if (lastPos != entity.transform.position)
		{
			Image image = imgPos;
			Color color = imgPos.color;
			float r = color.r;
			Color color2 = imgPos.color;
			float g = color2.g;
			Color color3 = imgPos.color;
			image.color = new Color(r, g, color3.b, 1f);
			lastPos = entity.transform.position;
		}
		Image image2 = imgNet;
		Color color4 = imgNet.color;
		float r2 = color4.r;
		Color color5 = imgNet.color;
		float g2 = color5.g;
		Color color6 = imgNet.color;
		float b = color6.b;
		Color color7 = imgNet.color;
		image2.color = new Color(r2, g2, b, color7.a * 0.9f);
		Image image3 = imgPos;
		Color color8 = imgPos.color;
		float r3 = color8.r;
		Color color9 = imgPos.color;
		float g3 = color9.g;
		Color color10 = imgPos.color;
		float b2 = color10.b;
		Color color11 = imgPos.color;
		image3.color = new Color(r3, g3, b2, color11.a * 0.9f);
	}
}
