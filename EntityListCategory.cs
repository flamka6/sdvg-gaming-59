// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityListCategory
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class EntityListCategory : MonoBehaviour
{
	public BaseEntity[] entities;

	public Text lblName;

	public Text lblID;

	public Image imgPos;

	public Image imgNet;

	private long lastLoadCount;

	private float lastPosCount;

	public void SetEntities(BaseEntity[] ent)
	{
		entities = ent;
		lblName.text = ent[0].LookupPrefabName();
		lblID.text = ent.Length.ToString();
		lastLoadCount = 0L;
		lastPosCount = ent.Sum(delegate(BaseEntity x)
		{
			float result;
			if (x == null)
			{
				result = 0f;
			}
			else
			{
				Vector3 position = x.transform.position;
				float x2 = position.x;
				Vector3 position2 = x.transform.position;
				float num = x2 + position2.y;
				Vector3 position3 = x.transform.position;
				result = num + position3.z;
			}
			return result;
		});
	}

	private void Update()
	{
		if (entities != null)
		{
			int num = 0;
			if (num > lastLoadCount)
			{
				Image image = imgNet;
				Color color = imgNet.color;
				float r = color.r;
				Color color2 = imgNet.color;
				float g = color2.g;
				Color color3 = imgNet.color;
				image.color = new Color(r, g, color3.b, 1f);
			}
			else
			{
				Image image2 = imgNet;
				Color color4 = imgNet.color;
				float r2 = color4.r;
				Color color5 = imgNet.color;
				float g2 = color5.g;
				Color color6 = imgNet.color;
				float b = color6.b;
				Color color7 = imgNet.color;
				image2.color = new Color(r2, g2, b, color7.a * 0.9f);
			}
			lastLoadCount = num;
			float num2 = entities.Sum(delegate(BaseEntity x)
			{
				float result;
				if (x == null)
				{
					result = 0f;
				}
				else
				{
					Vector3 position = x.transform.position;
					float x2 = position.x;
					Vector3 position2 = x.transform.position;
					float num3 = x2 + position2.y;
					Vector3 position3 = x.transform.position;
					result = num3 + position3.z;
				}
				return result;
			});
			if (num2 > lastPosCount)
			{
				Image image3 = imgPos;
				Color color8 = imgPos.color;
				float r3 = color8.r;
				Color color9 = imgPos.color;
				float g3 = color9.g;
				Color color10 = imgPos.color;
				image3.color = new Color(r3, g3, color10.b, 1f);
			}
			else
			{
				Image image4 = imgPos;
				Color color11 = imgPos.color;
				float r4 = color11.r;
				Color color12 = imgPos.color;
				float g4 = color12.g;
				Color color13 = imgPos.color;
				float b2 = color13.b;
				Color color14 = imgPos.color;
				image4.color = new Color(r4, g4, b2, color14.a * 0.9f);
			}
			lastPosCount = num2;
		}
	}
}
