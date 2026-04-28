using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000278 RID: 632
public class GachaUI : MonoBehaviour
{
	// Token: 0x06001140 RID: 4416 RVA: 0x00069300 File Offset: 0x00067500
	public void SetSelectedTable(GachaTableItem newSelection)
	{
		List<GachaTableItem> list = this.tableItems.FindAll((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected && item != newSelection);
		foreach (GachaTableItem gachaTableItem in list)
		{
			gachaTableItem.Selected = GachaTableItem.Selection.Unselected;
		}
		if (newSelection != null)
		{
			this.DisableInteractionForSpinner(true);
			this.SetSpinnerBgState(false);
			if (this.showConfirmationPopUp)
			{
				this.ConfirmPurchase();
			}
			else
			{
				this.DoPurchase();
			}
		}
		else
		{
			this.DisableInteractionForSpinner(false);
			this.SetSpinnerBgState(true);
		}
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x000693D4 File Offset: 0x000675D4
	public void OnClosingResultsUi()
	{
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		if (gachaTableItem != null)
		{
			gachaTableItem.RefreshCost();
		}
		this.SetSelectedTable(null);
		this.ToggleTopBarUI(true);
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0006942C File Offset: 0x0006762C
	private void Awake()
	{
		this.showConfirmationPopUp = Tuning.Instance.ShowGachaConfirmationPopUp;
		this.showInfoUI = Tuning.Instance.ShowGachaInfoPopUp;
		CarStatsDisplayHelper.Instance.Init();
		this.cr = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cr.DisableInput();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaAttractHolder");
		GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.gachaAttractItemPrefab);
		this.gachaAttract = Util.FindComponent<GachaSpinner>(gameObject);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "GachaSpinnerHolder");
		this.spinnerBg = Util.FindComponent<UISlicedSprite>(objectExactMatch2);
		this.spinnerBgAlphaLerp = Util.FindComponent<LerpAlphaAnimation>(objectExactMatch2);
		this.spinnerBgAlphaMax = this.spinnerBg.alpha;
		GameObject gameObject2 = NGUITools.AddChild(objectExactMatch2, this.gachaSpinnerItemPrefab);
		this.gachaSpinner = Util.FindComponent<GachaSpinner>(gameObject2);
		this.SetSpinnerBgState(true);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "GachaScrollerHolder");
		this.scrollerBg = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this.scrollerBgAlphaLerp = Util.FindComponent<LerpAlphaAnimation>(objectExactMatch3);
		this.scrollerBgAlphaMax = this.scrollerBg.alpha;
		GameObject gameObject3 = NGUITools.AddChild(objectExactMatch3, this.gachaScrollerItemPrefab);
		this.gachaScroller = Util.FindComponent<GachaSpinner>(gameObject3);
		this.SetSpinnerBgState(true);
		this.topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this.goalProgressUi = Util.FindComponent<GoalProgressPanel>(ScreenManager.Instance.gameObject);
		this.itemDeliveredUi = Util.FindComponent<ItemDeliveredPanelUI>(ScreenManager.Instance.gameObject);
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this.ToggleTopBarGachaBar(false);
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Info_btn");
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch4);
		uibuttonTextureOnClick.onButtonClick += this.OnInfoClicked;
		this.topBarUi.DisableBanners();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGachaStart", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x00069614 File Offset: 0x00067814
	private void OnInfoClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("GachaInfoUI", true);
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x00069628 File Offset: 0x00067828
	private void ToggleTopBarGachaBar(bool enabled)
	{
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleGachaBar(enabled);
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x00069648 File Offset: 0x00067848
	private void ToggleTopBarUI(bool enable)
	{
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleTopBar(enable);
		}
		if (this.goalProgressUi != null)
		{
			this.goalProgressUi.ToggleProgressUI(enable);
		}
		if (this.itemDeliveredUi != null)
		{
			this.itemDeliveredUi.ToggleItemDeliveredUI(enable);
		}
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x000696AC File Offset: 0x000678AC
	private void Update()
	{
		if (this.waitingToBuildTables)
		{
			if (this._waitingForServer)
			{
				this._waitingForServer = false;
				ScreenManager.Instance.HideBlockingOperationUI();
			}
			this.waitingToBuildTables = false;
			this.BuildTables();
			List<string> attractImages = FastGachaManager.Instance.GetAttractImages(this._gachaSet);
			if (attractImages != null)
			{
				this.gachaAttract.SetAttractImages(attractImages);
				this.UpdateJackpotData();
			}
			else
			{
				global::EB.Debug.LogError("How can the gacha manager be ready if attract images is null ?!???", new object[0]);
			}
			if (this.gachaScroller)
			{
				this.gachaScroller.UpdateAttractImages(this._gachaSet);
			}
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0006974C File Offset: 0x0006794C
	private void OnBackClicked()
	{
		if (this.allowBack)
		{
			this.topBarUi.checkSoftCurrency = true;
			this.topBarUi.checkCarTokenCurrency = true;
			ScreenManager.Instance.EnableQueue = true;
			this.cr.EnableInput();
			this.gachaAttract.Exit();
			this.gachaSpinner.Exit();
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGachaBackClicked", typeof(SequenceEvent_GameEvent));
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				if (!ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI") && !ScreenManager.Instance.IsScreenOpen("CarDetailsUI"))
				{
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
				}
				ScreenManager.Instance.CloseScreen();
				this.ToggleTopBarGachaBar(false);
			}));
			this.topBarUi.EnableBanners();
		}
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x000697EC File Offset: 0x000679EC
	private void BuildTables()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaTableHolder");
		this.tableItems = new List<GachaTableItem>();
		for (int i = 0; i < this.GachaTablesCount; i++)
		{
			GachaBox box = FastGachaManager.Instance.GetBox(this._gachaSet, i);
			if (box == null)
			{
				break;
			}
			GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.gachaTableItemPrefab);
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.x += this.gachaTableItemOffset.x * (float)(i % 2);
			localPosition.y -= this.gachaTableItemOffset.y * (float)(i / 2);
			gameObject.transform.localPosition = localPosition;
			gameObject.name = this.gachaTableItemPrefab.name + " " + i;
			GachaTableItem gachaTableItem = Util.FindComponent<GachaTableItem>(gameObject);
			gachaTableItem.gachaUI = this;
			gachaTableItem.SetData(box);
			this.tableItems.Add(gachaTableItem);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "BoxNumber");
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel.text = (i + 1).ToString();
		}
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x0006991C File Offset: 0x00067B1C
	private CarDB.CarMetaData GetCarMd(string path)
	{
		string text = "ui_thumbnails/";
		if (!path.StartsWith(text))
		{
			return null;
		}
		string text2 = path.Substring(text.Length);
		string text3 = "_large";
		if (text2.EndsWith(text3))
		{
			text2 = text2.Substring(0, text2.Length - text3.Length);
		}
		return CarDB.GetCarMetaData(text2);
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00069978 File Offset: 0x00067B78
	private void UpdateJackpotData()
	{
		UIWidget component = Util.GetObjectExactMatch(base.gameObject, "IconMaxPi").GetComponent<UIWidget>();
		component.color = Tuning.Instance.TierColors[Tuning.Instance.TierColors.Length - 1];
		List<string> attractImages = FastGachaManager.Instance.GetAttractImages(this._gachaSet);
		foreach (string text in attractImages)
		{
			CarDB.CarMetaData carMd = this.GetCarMd(text);
			if (carMd != null)
			{
				UIWidget component2 = Util.GetObjectExactMatch(base.gameObject, "IconPi").GetComponent<UIWidget>();
				int num = carMd.carClass;
				num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
				component2.color = Tuning.Instance.TierColors[num];
				UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "PiLabel").GetComponent<UILabel>();
				component3.text = CarStatsDisplayHelper.Instance.GetStockPI(carMd.name).ToString();
				UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "MaxPiLabel").GetComponent<UILabel>();
				component4.text = CarStatsDisplayHelper.Instance.GetMaxPI(carMd).ToString();
				if (!carMd.isLegendary)
				{
					GameObject objectExactMatch = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "HeroCarLabel");
					NGUITools.SetActive(objectExactMatch, false);
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "HeroTagBG");
					NGUITools.SetActive(objectExactMatch2, false);
					GameObject objectExactMatch3 = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "Glow");
					NGUITools.SetActive(objectExactMatch3, false);
				}
			}
		}
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00069B5C File Offset: 0x00067D5C
	public void UpdatePILabels(string attractImage)
	{
		CarDB.CarMetaData carMd = this.GetCarMd(attractImage);
		if (carMd != null)
		{
			UILabel component = Util.GetObjectExactMatch(base.gameObject, "PiLabel").GetComponent<UILabel>();
			component.text = CarStatsDisplayHelper.Instance.GetStockPI(carMd.name).ToString();
			UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "MaxPiLabel").GetComponent<UILabel>();
			component2.text = CarStatsDisplayHelper.Instance.GetMaxPI(carMd).ToString();
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00069BDC File Offset: 0x00067DDC
	private void ConfirmPurchase()
	{
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		if (gachaTableItem == null)
		{
			return;
		}
		if (ScreenManager.Instance.GetActivePopup() != null)
		{
			this.SetSelectedTable(null);
			return;
		}
		string @string = Localizer.GetString("ID_UI_GACHA_PURCHASE_NAME");
		string text = Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { @string });
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", text, true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON btn)
		{
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				if (btn == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoPurchase();
				}
				else
				{
					this.SetSelectedTable(null);
				}
			}));
		}));
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x00069C80 File Offset: 0x00067E80
	private void DoPurchase()
	{
		GachaTableItem selected = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		this.selectedTable = selected.gameObject;
		if (selected == null)
		{
			return;
		}
		string text = "gachaspin_" + selected._box.Index;
		switch (selected.Selected)
		{
		case GachaTableItem.Selection.SelectedHard:
		{
			int cost2 = selected._box.HardCurrency.Cost;
			ScreenManager.Instance.EnableQueue = false;
			if (Profile.Instance.HardCurrency >= cost2)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
				this.RequestServerPick(this._gachaSet, selected._box.Name, 0, "hc");
			}
			else
			{
				this.SetSelectedTable(null);
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			break;
		}
		case GachaTableItem.Selection.SelectedSoft:
		{
			int cost = selected._box.SoftCurrency.Cost;
			ScreenManager.Instance.EnableQueue = false;
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(cost, text, 0, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					Coroutines.NextFrame(SafeAction.Wrap(this, delegate
					{
						this.RequestServerPick(this._gachaSet, selected._box.Name, cost, "sc");
					}));
				}
				else
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					this.SetSelectedTable(null);
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					ScreenManager.Instance.EnableQueue = true;
				}
			})));
			break;
		}
		case GachaTableItem.Selection.SelectedTokens:
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			this.RequestServerPick(this._gachaSet, selected._box.Name, 0, "token");
			break;
		default:
			global::EB.Debug.LogError("GachaUI > DoPurchase > Unhandled selection: " + selected.Selected.ToString(), new object[0]);
			break;
		}
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00069EAC File Offset: 0x000680AC
	private void DoSpin()
	{
		if (this.gachaSpinner.state == GachaSpinner.State.Spinning)
		{
			this.gachaSpinner.SkipAnimation();
			return;
		}
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		if (gachaTableItem == null)
		{
			return;
		}
		this.selectedTable = gachaTableItem.gameObject;
		this.gachaSpinner.StartCenterSpinning(this._gachaSet, gachaTableItem._box.Index, new global::EB.Action(this.HandleSpinAnimationComplete), new global::EB.Action(this.HandleMoveIconAnimationStart));
		this.ToggleTopBarUI(false);
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x00069F54 File Offset: 0x00068154
	private void RequestServerPick(string group, string box, int softPaid, string payment)
	{
		this.topBarUi.checkSoftCurrency = false;
		this.topBarUi.checkCarTokenCurrency = false;
		FastGachaManager.Instance.DoGachaPick(group, box, softPaid, payment, delegate(FastGachaManager.GachaResult result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result != null)
			{
				this.gachaSpinner.SetSpinResult(result);
				this.DoSpin();
			}
			else
			{
				this.gachaSpinner.Exit();
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.SetSelectedTable(null);
				});
				ScreenManager.Instance.EnableQueue = true;
			}
		});
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x00069F94 File Offset: 0x00068194
	private void HandleSpinAnimationComplete()
	{
		if (!string.IsNullOrEmpty(this.gachaSpinner.GetSpinResult().carName) && this.audioEmitter != null && this.carPrizeAudioEvent != null)
		{
			this.audioEmitter.Play(this.carPrizeAudioEvent);
		}
		this.gachaSpinner.SetSpinResult(null);
		this.topBarUi.checkSoftCurrency = true;
		this.topBarUi.checkCarTokenCurrency = true;
		ScreenManager.Instance.EnableQueue = true;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0006A020 File Offset: 0x00068220
	private void HandleMoveIconAnimationStart()
	{
		if (this.audioEmitter != null && this.prizeAudioEvent != null)
		{
			this.audioEmitter.Play(this.prizeAudioEvent);
		}
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0006A064 File Offset: 0x00068264
	private void SetSpinnerBgState(bool isVisible)
	{
		this.spinnerBgAlphaLerp.startPoint = this.spinnerBg.alpha;
		this.spinnerBgAlphaLerp.endPoint = ((!isVisible) ? 0f : this.spinnerBgAlphaMax);
		this.spinnerBgAlphaLerp.BeginAnimation();
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0006A0B4 File Offset: 0x000682B4
	private void DisableInteractionForSpinner(bool isSpinning)
	{
		this.allowBack = !isSpinning;
		this.gachaAttract.paused = isSpinning;
		foreach (GachaTableItem gachaTableItem in this.tableItems)
		{
		}
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleEnableBackButton(!isSpinning);
		}
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0006A14C File Offset: 0x0006834C
	private void OnDestroy()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x04001149 RID: 4425
	public int GachaTablesCount = 4;

	// Token: 0x0400114A RID: 4426
	public GameObject gachaTableItemPrefab;

	// Token: 0x0400114B RID: 4427
	public GameObject gachaSpinnerItemPrefab;

	// Token: 0x0400114C RID: 4428
	public GameObject gachaAttractItemPrefab;

	// Token: 0x0400114D RID: 4429
	public GameObject gachaScrollerItemPrefab;

	// Token: 0x0400114E RID: 4430
	public Vector2 gachaTableItemOffset;

	// Token: 0x0400114F RID: 4431
	public AudioEvent prizeAudioEvent;

	// Token: 0x04001150 RID: 4432
	public AudioEvent carPrizeAudioEvent;

	// Token: 0x04001151 RID: 4433
	public GameObject selectedTable;

	// Token: 0x04001152 RID: 4434
	private CameraRotation cr;

	// Token: 0x04001153 RID: 4435
	private bool waitingToBuildTables = true;

	// Token: 0x04001154 RID: 4436
	private List<GachaTableItem> tableItems;

	// Token: 0x04001155 RID: 4437
	private GachaSpinner gachaAttract;

	// Token: 0x04001156 RID: 4438
	private GachaSpinner gachaSpinner;

	// Token: 0x04001157 RID: 4439
	private GachaSpinner gachaScroller;

	// Token: 0x04001158 RID: 4440
	private TopBarUI topBarUi;

	// Token: 0x04001159 RID: 4441
	private GoalProgressPanel goalProgressUi;

	// Token: 0x0400115A RID: 4442
	private ItemDeliveredPanelUI itemDeliveredUi;

	// Token: 0x0400115B RID: 4443
	private UISlicedSprite spinnerBg;

	// Token: 0x0400115C RID: 4444
	private LerpAlphaAnimation spinnerBgAlphaLerp;

	// Token: 0x0400115D RID: 4445
	private float spinnerBgAlphaMax;

	// Token: 0x0400115E RID: 4446
	private bool showConfirmationPopUp;

	// Token: 0x0400115F RID: 4447
	private bool showInfoUI;

	// Token: 0x04001160 RID: 4448
	private bool allowBack = true;

	// Token: 0x04001161 RID: 4449
	private UISlicedSprite scrollerBg;

	// Token: 0x04001162 RID: 4450
	private LerpAlphaAnimation scrollerBgAlphaLerp;

	// Token: 0x04001163 RID: 4451
	private float scrollerBgAlphaMax;

	// Token: 0x04001164 RID: 4452
	private AudioEmitter audioEmitter;

	// Token: 0x04001165 RID: 4453
	private bool _waitingForServer;

	// Token: 0x04001166 RID: 4454
	public string _gachaSet = "base";
}
