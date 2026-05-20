// DecompilerFi decompiler from Assembly-CSharp.dll class: DeveloperTools
using UnityEngine;
using UnityEngine.UI;

public class DeveloperTools : SingletonComponent<DeveloperTools>
{
	public GameObject developerTools;

	public GameObject navButton;

	public GameObject panelContainer;

	public GameObject networkGraph;

	public static bool isOpen => (bool)SingletonComponent<DeveloperTools>.Instance && SingletonComponent<DeveloperTools>.Instance.developerTools.activeSelf;

	public static void Close()
	{
		if ((bool)SingletonComponent<DeveloperTools>.Instance)
		{
			SingletonComponent<DeveloperTools>.Instance.developerTools.SetActive(value: false);
		}
	}

	private void Start()
	{
		developerTools.SetActive(value: false);
		networkGraph.SetActive(value: false);
		for (int i = 0; i < panelContainer.transform.childCount; i++)
		{
			Transform child = panelContainer.transform.GetChild(i);
			child.gameObject.SetActive(value: false);
			GameObject newButton = navButton.transform.parent.gameObject.InstantiateChild(navButton);
			newButton.GetComponentsInChildren<Text>(includeInactive: true)[0].text = child.name;
			newButton.GetComponent<Button>().onClick.AddListener(delegate
			{
				UnselectAll();
				newButton.GetComponent<Button>().interactable = false;
				child.gameObject.SetActive(value: true);
				child.gameObject.BroadcastMessage("OnPanelOpened", SendMessageOptions.DontRequireReceiver);
			});
			if (i == 0)
			{
				child.gameObject.SetActive(value: true);
				newButton.GetComponent<Button>().interactable = false;
				child.gameObject.BroadcastMessage("OnPanelOpened", SendMessageOptions.DontRequireReceiver);
			}
		}
		navButton.SetActive(value: false);
	}

	private void UnselectAll()
	{
		for (int i = 0; i < navButton.transform.parent.childCount; i++)
		{
			Transform child = navButton.transform.parent.GetChild(i);
			child.GetComponent<Button>().interactable = true;
		}
		for (int j = 0; j < panelContainer.transform.childCount; j++)
		{
			Transform child2 = panelContainer.transform.GetChild(j);
			child2.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKeyDown(KeyCode.F1))
		{
			developerTools.SetActive(!developerTools.activeSelf);
			if (developerTools.activeSelf)
			{
				developerTools.BroadcastMessage("OnOpenDevTools", SendMessageOptions.DontRequireReceiver);
			}
		}
		networkGraph.SetActive(dev.netgraph);
	}
}
