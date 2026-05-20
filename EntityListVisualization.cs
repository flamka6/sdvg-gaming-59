// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityListVisualization
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class EntityListVisualization : MonoBehaviour
{
	public GameObject entityListPanel;

	public GameObject entityPanel;

	public Button lastSelectedCategory;

	public void Start()
	{
		entityPanel.SetActive(value: false);
		entityListPanel.SetActive(value: false);
	}

	public void RebuildList()
	{
		for (int i = 0; i < entityPanel.transform.parent.childCount; i++)
		{
			Transform child = entityPanel.transform.parent.GetChild(i);
			if (!(child == entityPanel.transform))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		for (int j = 0; j < entityListPanel.transform.parent.childCount; j++)
		{
			Transform child2 = entityListPanel.transform.parent.GetChild(j);
			if (!(child2 == entityListPanel.transform))
			{
				UnityEngine.Object.Destroy(child2.gameObject);
			}
		}
		entityListPanel.SetActive(value: true);
		foreach (IGrouping<uint, BaseNetworkable> item in from x in BaseNetworkable.clientEntities.All()
			group x by x.prefabID into x
			orderby x.Count() descending
			select x)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(entityListPanel);
			gameObject.transform.SetParent(entityListPanel.transform.parent, worldPositionStays: false);
			gameObject.GetComponentInChildren<EntityListCategory>().SetEntities((from x in item
				select x as BaseEntity).ToArray());
			uint prefabID = item.First().prefabID;
			Button btn = gameObject.GetComponentInChildren<Button>();
			btn.onClick.AddListener(delegate
			{
				if ((bool)lastSelectedCategory)
				{
					lastSelectedCategory.interactable = true;
				}
				lastSelectedCategory = btn;
				lastSelectedCategory.interactable = false;
				SelectCategory(prefabID);
			});
		}
		entityListPanel.SetActive(value: false);
	}

	public void SelectCategory(uint prefabID)
	{
		for (int i = 0; i < entityPanel.transform.parent.childCount; i++)
		{
			Transform child = entityPanel.transform.parent.GetChild(i);
			if (!(child == entityPanel.transform))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		entityPanel.SetActive(value: true);
		foreach (BaseNetworkable item in from x in BaseNetworkable.clientEntities.All()
			where x.prefabID == prefabID
			orderby x.net.ID descending
			select x)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(entityPanel);
			gameObject.transform.SetParent(entityPanel.transform.parent, worldPositionStays: false);
			gameObject.GetComponentInChildren<EntityListEntity>().SetEntity(item as BaseEntity);
		}
		entityPanel.SetActive(value: false);
	}
}
