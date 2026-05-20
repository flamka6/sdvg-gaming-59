// DecompilerFi decompiler from Assembly-CSharp.dll class: LootPanelContainer
using UnityEngine;

public class LootPanelContainer : MonoBehaviour
{
	public static string containerName = "generic";

	internal Animator animator;

	internal bool wasShowingPanel;

	internal GameObject currentLootPanel;

	private bool shouldShowPanel
	{
		get
		{
			if ((bool)BasePlayer.LocalPlayer && BasePlayer.LocalPlayer.inventory.loot.IsLooting())
			{
				return true;
			}
			return false;
		}
	}

	private void Start()
	{
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		bool shouldShowPanel = this.shouldShowPanel;
		if (shouldShowPanel != wasShowingPanel)
		{
			wasShowingPanel = shouldShowPanel;
			if (wasShowingPanel)
			{
				CreateLootPanel();
			}
			else
			{
				DestroyLootPanel();
				containerName = "generic";
			}
			animator.SetTrigger((!wasShowingPanel) ? "close" : "open");
		}
	}

	private void CreateLootPanel()
	{
		DestroyLootPanel();
		string text = $"ui/lootpanels/lootpanel.{containerName}";
		currentLootPanel = GameManager.client.CreatePrefab(text, base.transform);
		if (currentLootPanel == null)
		{
			UnityEngine.Debug.LogError("Missing Loot Panel: " + text);
		}
	}

	private void DestroyLootPanel()
	{
		if (!(currentLootPanel == null))
		{
			UnityEngine.Object.Destroy(currentLootPanel);
			currentLootPanel = null;
		}
	}
}
