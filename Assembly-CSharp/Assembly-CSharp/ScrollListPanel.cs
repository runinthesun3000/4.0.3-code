using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200032B RID: 811
public class ScrollListPanel : MonoBehaviour
{
	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x0600186D RID: 6253 RVA: 0x000A6AC4 File Offset: 0x000A4CC4
	public List<GameObject> PanelItems
	{
		get
		{
			return this._panelItems;
		}
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x000A6ACC File Offset: 0x000A4CCC
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x000A6AF8 File Offset: 0x000A4CF8
	public void Reposition(Vector3 newPosition, float strength)
	{
		SpringPanel.Begin(this._grid.gameObject, newPosition, strength, true);
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06001871 RID: 6257 RVA: 0x000A6B1C File Offset: 0x000A4D1C
	// (set) Token: 0x06001870 RID: 6256 RVA: 0x000A6B10 File Offset: 0x000A4D10
	public GameObject GridItemPrefab
	{
		get
		{
			return this._gridItemPrefab;
		}
		set
		{
			this._gridItemPrefab = value;
		}
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x000A6B24 File Offset: 0x000A4D24
	public void OnNewItemSelected(ScrollListItem selectedItem)
	{
		if (!this._animateToMiddleOnSelection)
		{
			return;
		}
		Vector3 vector = UICamera.mainCamera.ScreenToWorldPoint(new Vector3(Util.ScreenSize.x * 0.5f, 0f, 0f));
		float num = selectedItem.gameObject.transform.position.x - vector.x;
		if (!(this._selectedItem == null))
		{
			this.Reposition(new Vector3(this._grid.gameObject.transform.position.x - num, this._grid.gameObject.transform.position.y, this._grid.gameObject.transform.position.z), 8f);
		}
		this._selectedItem = selectedItem;
		foreach (GameObject gameObject in this._panelItems)
		{
			ScrollListItem component = gameObject.GetComponent<ScrollListItem>();
			if (component != this._selectedItem)
			{
				component.ToggleItemSelected(false);
			}
		}
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x000A6C90 File Offset: 0x000A4E90
	public void PadEnd(int amount = 1)
	{
		for (int i = 0; i < amount; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.ScrollListPaddingPrefab);
			gameObject.name = "padding";
			this._panelItems.Add(gameObject);
			ScrollListItem scrollListItem = Util.FindComponent<ScrollListItem>(gameObject);
			scrollListItem.ParentPanel = this;
		}
		this._grid.Reposition();
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x000A6CF8 File Offset: 0x000A4EF8
	public ScrollListItemPerformanceUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = Util.FindComponent<ScrollListItemPerformanceUpgrade>(gameObject);
		scrollListItemPerformanceUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemPerformanceUpgrade.Size.x + padding;
		scrollListItemPerformanceUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, engineUpgradeCategory, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemPerformanceUpgrade;
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x000A6D6C File Offset: 0x000A4F6C
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeCategory);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x000A6DE0 File Offset: 0x000A4FE0
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeMetadata);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x000A6E54 File Offset: 0x000A5054
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool owned, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, visualUpgradeMetadata.visualUpgradeUIIconName, visualUpgradeMetadata);
		scrollListItemVisualUpgrade.ToggleOwned(owned);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x000A6ED4 File Offset: 0x000A50D4
	public ScrollListItemOnline AddItemToPanel(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemOnline scrollListItemOnline = Util.FindComponent<ScrollListItemOnline>(gameObject);
		this._grid.cellWidth = scrollListItemOnline.Size.x + padding;
		scrollListItemOnline.SetParameters(won, lost, currencyReward, respect, userTexturePath, userOldTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemOnline;
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x000A6F44 File Offset: 0x000A5144
	public ScrollListItemRaceWars AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemRaceWars scrollListItemRaceWars = Util.FindComponent<ScrollListItemRaceWars>(gameObject);
		this._grid.cellWidth = scrollListItemRaceWars.Size.x + padding;
		scrollListItemRaceWars.SetParameters(carType, userTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemRaceWars;
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x000A6FAC File Offset: 0x000A51AC
	public ScrollListItemPUDelivered AddItemToPanel(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int upgradeLevel, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemPUDelivered scrollListItemPUDelivered = Util.FindComponent<ScrollListItemPUDelivered>(gameObject);
		this._grid.cellHeight = scrollListItemPUDelivered.Size.y + padding;
		scrollListItemPUDelivered.SetParameters(engineUpgradeCategory, upgradeLevel);
		this._panelItems.Add(gameObject);
		return scrollListItemPUDelivered;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x000A7014 File Offset: 0x000A5214
	public void RemoveItemFromPanel(GameObject item, bool destroy = false)
	{
		if (this._panelItems.Contains(item))
		{
			this._panelItems.Remove(item);
			if (destroy)
			{
				NGUITools.Destroy(item);
			}
		}
	}

	// Token: 0x0400192E RID: 6446
	public GameObject _emptyItemPrefab;

	// Token: 0x0400192F RID: 6447
	public bool _animateToMiddleOnSelection;

	// Token: 0x04001930 RID: 6448
	public GameObject ScrollListPaddingPrefab;

	// Token: 0x04001931 RID: 6449
	private GameObject _gridItemPrefab;

	// Token: 0x04001932 RID: 6450
	private ScrollListItem _selectedItem;

	// Token: 0x04001933 RID: 6451
	private UIGrid _grid;

	// Token: 0x04001934 RID: 6452
	private List<GameObject> _panelItems = new List<GameObject>();

	// Token: 0x04001935 RID: 6453
	public UIPanel contents;
}
