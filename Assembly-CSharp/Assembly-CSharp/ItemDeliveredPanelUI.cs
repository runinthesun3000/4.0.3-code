using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000286 RID: 646
public class ItemDeliveredPanelUI : MonoBehaviour
{
	// Token: 0x1700029E RID: 670
	// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0006D514 File Offset: 0x0006B714
	public bool DeliveryInProgress
	{
		get
		{
			return this._deliveryInProgress;
		}
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0006D51C File Offset: 0x0006B71C
	private void Awake()
	{
		this._itemPanel.GridItemPrefab = this._itemPrefab;
		this._contentsPanel = this._itemPanel.contents.GetComponent<UIPanel>();
		this._background = Util.GetObjectExactMatch(base.gameObject, "BG");
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border");
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0006D57C File Offset: 0x0006B77C
	private void OnOpenScreen()
	{
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, this._offScreenYPos, base.gameObject.transform.localPosition.z);
		this._background.transform.localScale = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		this._border.transform.localScale = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x0006D66C File Offset: 0x0006B86C
	private void PopulatePanel()
	{
		global::EB.Debug.Log("Populating panel, delivering " + this._itemsToDeliver.Count + " item(s)", new object[0]);
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> keyValuePair in this._itemsToDeliver)
		{
			this._itemPanel.AddItemToPanel(keyValuePair.Key, keyValuePair.Value, 0f);
			UIGrid uigrid = Util.FindComponent<UIGrid>(this._itemPanel.contents.gameObject);
			uigrid.Reposition();
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x0006D730 File Offset: 0x0006B930
	public void OnDeliverItems(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		base.StartCoroutine(this.PrepareDelivery(items));
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x0006D740 File Offset: 0x0006B940
	private IEnumerator PrepareDelivery(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		if (items.Count == 0)
		{
			yield break;
		}
		GameObject goalPanel = ScreenManager.Instance.FindScreen("GoalProgressPanel", true);
		bool reportingGoal = goalPanel != null && goalPanel.GetComponent<GoalProgressPanel>().ReportingInProgress;
		while (this._deliveryInProgress || reportingGoal)
		{
			yield return 1;
		}
		if (ScreenManager.Instance.GetScreen("GarageUI") == null)
		{
			base.StopAllCoroutines();
			global::UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> item in items)
		{
			if (!this._itemsToDeliver.ContainsKey(item.Key))
			{
				global::EB.Debug.Log("Preparing Item delivery, adding: " + item.Key.ToString(), new object[0]);
				this._itemsToDeliver.Add(item.Key, item.Value);
			}
		}
		this._deliveryInProgress = true;
		this.PopulatePanel();
		base.StartCoroutine(this.AnimateIn(items));
		yield break;
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x0006D76C File Offset: 0x0006B96C
	private IEnumerator AnimateIn(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		this._contentsPanel.alpha = 0f;
		TweenPosition tp = base.gameObject.GetComponent<TweenPosition>();
		TweenScale ts = this._background.GetComponent<TweenScale>();
		TweenScale ts2 = this._border.GetComponent<TweenScale>();
		if (tp == null)
		{
			yield break;
		}
		tp.enabled = true;
		tp.Play(true);
		yield return new WaitForSeconds(tp.duration);
		int maxDisplay = ((items.Count >= 3) ? 3 : items.Count);
		float backgroundHeight = this._initBGHeight + this._itemHeight * (float)maxDisplay;
		float borderHeight = this._initBorderHeight + this._itemHeight * (float)maxDisplay;
		float duration = ts.duration;
		if (ts == null || ts2 == null)
		{
			yield break;
		}
		ts.from = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		ts.to = new Vector3(this._background.transform.localScale.x, backgroundHeight, this._background.transform.localScale.z);
		ts.duration = duration;
		ts.enabled = true;
		ts.Play(true);
		ts2.from = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
		ts2.to = new Vector3(this._border.transform.localScale.x, borderHeight, this._border.transform.localScale.z);
		ts2.duration = duration;
		ts2.enabled = true;
		ts2.Play(true);
		yield return new WaitForSeconds(0.2f);
		this._contentsPanel.alpha = 1f;
		this._contentsPanel.Refresh();
		yield return new WaitForSeconds(this._displayTime);
		if (items.Count > 3)
		{
			yield return base.StartCoroutine(this.DoScroll());
		}
		tp.Play(false);
		ts.Play(false);
		ts2.Play(false);
		this._contentsPanel.alpha = 0f;
		yield return new WaitForSeconds(tp.duration);
		tp.enabled = false;
		ts.enabled = false;
		ts2.enabled = false;
		this.ClearItems(items);
		this._deliveryInProgress = false;
		yield break;
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0006D798 File Offset: 0x0006B998
	private IEnumerator DoScroll()
	{
		float scrollDelta = this._itemPanel.PanelItems[2].transform.position.y;
		while (this._itemPanel.PanelItems[this._itemPanel.PanelItems.Count - 1].transform.position.y < scrollDelta)
		{
			this._itemPanel.contents.GetComponent<UIDraggablePanel>().Scroll(-0.2f);
			yield return 0;
		}
		if (ScreenManager.Instance.GetScreen("GarageUI") == null)
		{
			base.StopAllCoroutines();
			global::UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		yield return new WaitForSeconds(0.75f);
		yield break;
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x0006D7B4 File Offset: 0x0006B9B4
	private void ResetContentsPanel()
	{
		if (this._contentsPanel == null)
		{
			return;
		}
		this._contentsPanel.clipRange = new Vector4(0f, -56f, 512f, 148f);
		this._contentsPanel.transform.localPosition = Vector3.zero;
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0006D80C File Offset: 0x0006BA0C
	private void ClearItems(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		if (this._itemPanel == null || this._itemPanel.PanelItems == null)
		{
			return;
		}
		foreach (GameObject gameObject in this._itemPanel.PanelItems)
		{
			NGUITools.Destroy(gameObject);
		}
		this.ResetContentsPanel();
		this._itemPanel.PanelItems.Clear();
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> keyValuePair in items)
		{
			if (this._itemsToDeliver.ContainsKey(keyValuePair.Key))
			{
				this._itemsToDeliver.Remove(keyValuePair.Key);
			}
		}
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x0006D924 File Offset: 0x0006BB24
	public void ToggleItemDeliveredUI(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x0006D934 File Offset: 0x0006BB34
	private void OnDestroy()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x040011C5 RID: 4549
	private GameObject _background;

	// Token: 0x040011C6 RID: 4550
	private GameObject _border;

	// Token: 0x040011C7 RID: 4551
	public GameObject _itemPrefab;

	// Token: 0x040011C8 RID: 4552
	public Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> _itemsToDeliver = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int>();

	// Token: 0x040011C9 RID: 4553
	public ScrollListPanel _itemPanel;

	// Token: 0x040011CA RID: 4554
	private UIPanel _contentsPanel;

	// Token: 0x040011CB RID: 4555
	public float _displayTime = 1.5f;

	// Token: 0x040011CC RID: 4556
	public float _scrollAnimationDelay = 1f;

	// Token: 0x040011CD RID: 4557
	public float _scrollAnimationSpeed = 2f;

	// Token: 0x040011CE RID: 4558
	private float _itemHeight = 48f;

	// Token: 0x040011CF RID: 4559
	private float _initBGHeight = 60f;

	// Token: 0x040011D0 RID: 4560
	private float _initBorderHeight = 80f;

	// Token: 0x040011D1 RID: 4561
	private float _onScreenYPos = 220f;

	// Token: 0x040011D2 RID: 4562
	private float _offScreenYPos = 280f;

	// Token: 0x040011D3 RID: 4563
	private bool _deliveryInProgress;
}
