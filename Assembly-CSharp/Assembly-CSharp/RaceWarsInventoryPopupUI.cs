using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C9 RID: 713
public class RaceWarsInventoryPopupUI : PopupScript
{
	// Token: 0x060014ED RID: 5357 RVA: 0x000894F4 File Offset: 0x000876F4
	private void Awake()
	{
		this.InitOnlineFuel();
		this._reFills = Hub.Instance.InventoryManager.GetCount("refill");
		this._jerryCans = Hub.Instance.InventoryManager.GetCount("jcan");
		this._upgraded = Profile.Instance.IsOnlineFuelUpgraded;
		this._oneReFillsCost = Tuning.Instance.OnlineFuelOneReFillsCost;
		this._threeReFillsCost = Tuning.Instance.OnlineFuelThreeReFillsCost;
		this._fiveReFillsCost = Tuning.Instance.OnlineFuelFiveReFillsCost;
		if (this._upgraded && this._reFills > 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_REFILS;
		}
		else if (this._upgraded && this._reFills == 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS;
		}
		else if (!this._upgraded && this._reFills > 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_REFILS;
		}
		else if (!this._upgraded && this._reFills == 0)
		{
			this._inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS;
		}
		this._header = Util.GetObjectExactMatch(base.gameObject, "Header");
		this._bgFader = Util.GetObjectExactMatch(base.gameObject, "BG_Fader");
		this._btnsFooter = Util.GetObjectExactMatch(base.gameObject, "ButtonsFooter");
		this._jerryCanHolder = Util.GetObjectExactMatch(this._btnsFooter, "JerryCanHolder");
		this._reFillHolder = Util.GetObjectExactMatch(this._btnsFooter, "ReFillHolder");
		this._upgradeHolder = Util.GetObjectExactMatch(this._btnsFooter, "UpgradeTankHolder");
		this._reFillOptionsHolder = Util.GetObjectExactMatch(this._btnsFooter, "ReFillOptionsHolder");
		this._useJerryCanBtn = Util.GetObjectExactMatch(this._jerryCanHolder, "UseJerryCan_btn");
		this._useReFillBtn = Util.GetObjectExactMatch(this._reFillHolder, "UseReFill_btn");
		this._useUpgradeBtn = Util.GetObjectExactMatch(this._upgradeHolder, "UseUpgrade_btn");
		this._buyOneBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyOne_btn");
		this._reFillOptionsBtns[0] = this._buyOneBtn;
		this._buyThreeBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyThree_btn");
		this._reFillOptionsBtns[1] = this._buyThreeBtn;
		this._buyFiveBtn = Util.GetObjectExactMatch(this._reFillOptionsHolder, "BuyFive_btn");
		this._reFillOptionsBtns[2] = this._buyFiveBtn;
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "Info_Label"));
		uilabel.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_ADD_INFO", new object[] { 1 });
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._jerryCanHolder, "JCanDescription_Label"));
		uilabel2.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_SLOT", new object[] { 1 });
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "UpgradeDescription_Label"));
		uilabel3.text = Localizer.Format("ID_UI_RACEWARS_INVENTORY_ADD", new object[] { 1 });
		this._refillsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "RefillsOwned_Label"));
		this._refillsLabel.text = "x " + Hub.Instance.InventoryManager.GetCount("refill").ToString();
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00089834 File Offset: 0x00087A34
	private void Start()
	{
		this.SetupInventory();
		this.UpdateHeader();
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x00089844 File Offset: 0x00087A44
	protected override void OnClose()
	{
		ScreenManager.Instance.BroadcastMessage("OnRaceWarsInventoryClosed", SendMessageOptions.DontRequireReceiver);
		this.ReportItems();
		base.OnClose();
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x00089864 File Offset: 0x00087A64
	private void InitOnlineFuel()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
		hashtable["source"] = RaceWarsInventoryPopupUI.Source;
		Telemetry.Event("customer/onlinefuel_empty", 1, hashtable);
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x000898D8 File Offset: 0x00087AD8
	private void UpdateHeader()
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._header, "HC_Label"));
		uilabel.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
		GameObject[] objects = Util.GetObjects(this._header, "FuelLight");
		if (!this._upgraded && objects.Length >= 3)
		{
			Util.FindComponent<UISprite>(objects[3]).alpha = 0f;
		}
		for (int i = 0; i < Profile.Instance.OnlineFuel; i++)
		{
			if (objects[i] != null)
			{
				Util.FindComponent<UISprite>(objects[i]).alpha = 1f;
			}
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00089984 File Offset: 0x00087B84
	private void SetupInventory()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._jerryCanHolder, "Icon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._reFillHolder, "Icon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._upgradeHolder, "Icon");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._jerryCanHolder, "DescriptionHolder");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._reFillHolder, "DescriptionHolder");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(this._upgradeHolder, "DescriptionHolder");
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(this._useReFillBtn, "Icon");
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._upgradeHolder, "Amount"));
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(this._reFillHolder, "Bonus");
		this.SetJerryCanBtn();
		switch (this._inventoryType)
		{
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_REFILS:
		{
			this._jerryCanHolder.transform.localPosition = this._jerryCanHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this._reFillHolder.transform.localPosition = this._reFillHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			int num = 0;
			int num2 = 0;
			NGUITools.SetActive(this._reFillOptionsHolder, false);
			NGUITools.SetActive(this._upgradeHolder, false);
			NGUITools.SetActive(objectExactMatch7, false);
			NGUITools.SetActive(objectExactMatch8, false);
			break;
		}
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS:
			this._jerryCanHolder.transform.localPosition = this._jerryCanHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this._reFillHolder.transform.localPosition = this._reFillHolder.transform.localPosition + new Vector3(175f, 0f, 0f);
			this.SetUpReFillOptions();
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(this._upgradeHolder, false);
			break;
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_REFILS:
		{
			int num;
			int num2;
			this.GetUpgradeCost(out num2, out num);
			uilabel.text = num2.ToString();
			NGUITools.SetActive(this._reFillOptionsHolder, false);
			NGUITools.SetActive(objectExactMatch7, false);
			NGUITools.SetActive(objectExactMatch8, false);
			break;
		}
		case RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS:
		{
			this.SetUpReFillOptions();
			int num;
			int num2;
			this.GetUpgradeCost(out num2, out num);
			uilabel.text = num2.ToString();
			NGUITools.SetActive(objectExactMatch2, false);
			break;
		}
		}
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x00089BF8 File Offset: 0x00087DF8
	private void SetUpReFillOptions()
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyOneBtn, "HC_Cost_Label"));
		uilabel.text = this._oneReFillsCost.ToString();
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyThreeBtn, "HC_Cost_Label"));
		uilabel2.text = this._threeReFillsCost.ToString();
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._buyFiveBtn, "HC_Cost_Label"));
		uilabel3.text = this._fiveReFillsCost.ToString();
		if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._oneReFillsCost)
		{
			uilabel.color = Color.red;
			uilabel2.color = Color.red;
			uilabel3.color = Color.red;
		}
		else if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) >= (float)this._oneReFillsCost && Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._threeReFillsCost)
		{
			uilabel2.color = Color.red;
			uilabel3.color = Color.red;
		}
		else if (Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) >= (float)this._threeReFillsCost && Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD) < (float)this._fiveReFillsCost)
		{
			uilabel3.color = Color.red;
		}
		this.OnBuyOneClicked(this._buyOneBtn);
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00089D48 File Offset: 0x00087F48
	private void SetJerryCanBtn()
	{
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._useJerryCanBtn, "BG"));
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useJerryCanBtn, "Button_Label"));
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._jerryCanHolder, "Icon_Label"));
		this._jerryCans = Hub.Instance.InventoryManager.GetCount("jcan");
		if (this._jerryCans > 0 && Profile.Instance.OnlineFuel < Profile.Instance.OnlineFuelMax)
		{
			uislicedSprite.spriteName = "Button_Green";
			uilabel.alpha = 1f;
			this._useJerryCanBtn.collider.enabled = true;
			uilabel2.color = Color.white;
		}
		else
		{
			uislicedSprite.spriteName = "Button_Grey";
			uilabel.alpha = 0.5f;
			this._useJerryCanBtn.collider.enabled = false;
			uilabel2.color = Color.red;
		}
		uilabel2.text = "x " + this._jerryCans.ToString();
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x00089E5C File Offset: 0x0008805C
	private void SetReFillBtn(int cost)
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useReFillBtn, "Button_Label"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._useReFillBtn, "Icon");
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useReFillBtn, "XPLabel"));
		uilabel2.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { Economy.CalculateXPForHardSpent(cost, true) });
		if (cost > Profile.Instance.HardCurrency)
		{
			this._canAffordReFill = false;
			uilabel.text = "ID_UI_RACEWARS_INVENTORY_BUY_MORE";
			NGUITools.SetActive(objectExactMatch, true);
		}
		else
		{
			this._canAffordReFill = true;
			uilabel.text = "ID_UI_RACEWARS_INVENTORY_REFILL";
			NGUITools.SetActive(objectExactMatch, false);
		}
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x00089F14 File Offset: 0x00088114
	private void OnUseJerryCanClicked()
	{
		Hub.Instance.InventoryManager.UseItem("jcan", 1);
		Profile.Instance.AddOnlineFuel(1);
		this.UpdateHeader();
		this._jerryCansUsed++;
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x00089F58 File Offset: 0x00088158
	private void OnBuyOneClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._oneReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.ONE;
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x00089F78 File Offset: 0x00088178
	private void OnBuyThreeClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._threeReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.THREE;
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x00089F98 File Offset: 0x00088198
	private void OnBuyFiveClicked(GameObject caller)
	{
		this.ToggleItemSelected(true, caller);
		this.SetReFillBtn(this._fiveReFillsCost);
		this._reFillType = RaceWarsInventoryPopupUI.REFILL_TYPE.FIVE;
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x00089FB8 File Offset: 0x000881B8
	private void OnReFillClicked()
	{
		if (this._inventoryType == RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS || this._inventoryType == RaceWarsInventoryPopupUI.INVENTORY_TYPE.UPGRADED_NO_REFILS)
		{
			if (this._canAffordReFill)
			{
				this.PurchaseRefill();
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}
		else
		{
			Profile.Instance.RefillOnlineFuel();
			Hub.Instance.InventoryManager.UseItem("refill", 1);
			this._refillsLabel.text = "x " + Hub.Instance.InventoryManager.GetCount("refill").ToString();
			this.OnClose();
		}
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x0008A060 File Offset: 0x00088260
	private void OnInventoryUpdated()
	{
		this.SetJerryCanBtn();
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x0008A068 File Offset: 0x00088268
	private void OnUpgradeClicked()
	{
		this.UpgradeOnlineFuel();
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0008A070 File Offset: 0x00088270
	private void GetUpgradeCost(out int actualCost, out int baseCost)
	{
		actualCost = ((Tuning.Instance.OnlineFuelUpgradeCostSale <= 0) ? Tuning.Instance.OnlineFuelUpgradeCost : Tuning.Instance.OnlineFuelUpgradeCostSale);
		baseCost = Tuning.Instance.OnlineFuelUpgradeCost;
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x0008A0AC File Offset: 0x000882AC
	private int GetRefillsCost(RaceWarsInventoryPopupUI.REFILL_TYPE refill)
	{
		switch (refill)
		{
		case RaceWarsInventoryPopupUI.REFILL_TYPE.ONE:
			return this._oneReFillsCost;
		case RaceWarsInventoryPopupUI.REFILL_TYPE.THREE:
			return this._threeReFillsCost;
		case RaceWarsInventoryPopupUI.REFILL_TYPE.FIVE:
			return this._fiveReFillsCost;
		}
		return 0;
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x0008A0F4 File Offset: 0x000882F4
	private void ToggleItemSelected(bool selected, GameObject selectedObject)
	{
		foreach (GameObject gameObject in this._reFillOptionsBtns)
		{
			UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "BG"));
			GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Glow");
			if (gameObject == selectedObject)
			{
				if (objectExactMatch != null)
				{
					uislicedSprite.spriteName = ((!selected) ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
					NGUITools.SetActive(objectExactMatch, selected);
				}
			}
			else if (objectExactMatch != null)
			{
				uislicedSprite.spriteName = (selected ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
				NGUITools.SetActive(objectExactMatch, !selected);
			}
		}
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x0008A1B4 File Offset: 0x000883B4
	private void PurchaseRefill()
	{
		ScreenManager.Instance.EnableQueue = false;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		int refillsCost = this.GetRefillsCost(this._reFillType);
		int num = Economy.CalculateXPForHardSpent(refillsCost, true);
		global::WalletListener.Instance.Debit(refillsCost, "refillpack " + this._reFillType.ToString(), num, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				Hub.Instance.InventoryManager.AddItem("refill", this._reFillType - RaceWarsInventoryPopupUI.REFILL_TYPE.ONE);
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.HideBlockingOperationUI();
				this._purcahseMade = true;
				this.OnClose();
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			ScreenManager.Instance.EnableQueue = true;
		}));
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x0008A230 File Offset: 0x00088430
	private void UpgradeOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		global::WalletListener.Instance.Debit(actualCost, "onlinefuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeOnlineFuelCap();
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = RaceWarsInventoryPopupUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_upgrade", 1, hashtable);
				this._upgraded = Profile.Instance.IsOnlineFuelUpgraded;
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x0008A2A8 File Offset: 0x000884A8
	private void ReportItems()
	{
		if (this._purcahseMade || this._jerryCansUsed > 0)
		{
			Hashtable hashtable = new Hashtable();
			int refillsCost = this.GetRefillsCost(this._reFillType);
			int num = Economy.CalculateXPForHardSpent(refillsCost, true);
			hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
			hashtable["totalXp"] = Profile.Instance.XP;
			hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
			hashtable["refill_used"] = this._reFillType.ToString();
			hashtable["jerry_cans_used"] = this._jerryCansUsed;
			hashtable["total_jerry_cans"] = Hub.Instance.InventoryManager.GetCount("jcan");
			Telemetry.Event("custom/racewars_inventory", 1, hashtable);
		}
	}

	// Token: 0x040014CC RID: 5324
	private const string REFILL_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x040014CD RID: 5325
	private const string REFILL_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x040014CE RID: 5326
	private const string JCAN_TEXTURE_NAME_ENABLED = "Button_Green";

	// Token: 0x040014CF RID: 5327
	private const string JCAN_TEXTURE_NAME_DISABLED = "Button_Grey";

	// Token: 0x040014D0 RID: 5328
	public static string Source = string.Empty;

	// Token: 0x040014D1 RID: 5329
	private int _reFills;

	// Token: 0x040014D2 RID: 5330
	private int _jerryCans;

	// Token: 0x040014D3 RID: 5331
	private bool _upgraded;

	// Token: 0x040014D4 RID: 5332
	private int _oneReFillsCost;

	// Token: 0x040014D5 RID: 5333
	private int _threeReFillsCost;

	// Token: 0x040014D6 RID: 5334
	private int _fiveReFillsCost;

	// Token: 0x040014D7 RID: 5335
	private bool _purcahseMade;

	// Token: 0x040014D8 RID: 5336
	private int _jerryCansUsed;

	// Token: 0x040014D9 RID: 5337
	private bool _canAffordReFill;

	// Token: 0x040014DA RID: 5338
	private RaceWarsInventoryPopupUI.INVENTORY_TYPE _inventoryType = RaceWarsInventoryPopupUI.INVENTORY_TYPE.NOT_UPGRADED_NO_REFILS;

	// Token: 0x040014DB RID: 5339
	private RaceWarsInventoryPopupUI.REFILL_TYPE _reFillType;

	// Token: 0x040014DC RID: 5340
	private GameObject _header;

	// Token: 0x040014DD RID: 5341
	private GameObject _bgFader;

	// Token: 0x040014DE RID: 5342
	private GameObject _btnsFooter;

	// Token: 0x040014DF RID: 5343
	private GameObject _jerryCanHolder;

	// Token: 0x040014E0 RID: 5344
	private GameObject _reFillHolder;

	// Token: 0x040014E1 RID: 5345
	private GameObject _upgradeHolder;

	// Token: 0x040014E2 RID: 5346
	private GameObject _reFillOptionsHolder;

	// Token: 0x040014E3 RID: 5347
	private GameObject _useJerryCanBtn;

	// Token: 0x040014E4 RID: 5348
	private GameObject _useReFillBtn;

	// Token: 0x040014E5 RID: 5349
	private GameObject _useUpgradeBtn;

	// Token: 0x040014E6 RID: 5350
	private GameObject _buyOneBtn;

	// Token: 0x040014E7 RID: 5351
	private GameObject _buyThreeBtn;

	// Token: 0x040014E8 RID: 5352
	private GameObject _buyFiveBtn;

	// Token: 0x040014E9 RID: 5353
	private UILabel _refillsLabel;

	// Token: 0x040014EA RID: 5354
	private GameObject[] _reFillOptionsBtns = new GameObject[3];

	// Token: 0x020002CA RID: 714
	public enum INVENTORY_TYPE
	{
		// Token: 0x040014EC RID: 5356
		UPGRADED_REFILS,
		// Token: 0x040014ED RID: 5357
		UPGRADED_NO_REFILS,
		// Token: 0x040014EE RID: 5358
		NOT_UPGRADED_REFILS,
		// Token: 0x040014EF RID: 5359
		NOT_UPGRADED_NO_REFILS
	}

	// Token: 0x020002CB RID: 715
	public enum REFILL_TYPE
	{
		// Token: 0x040014F1 RID: 5361
		NONE,
		// Token: 0x040014F2 RID: 5362
		ONE,
		// Token: 0x040014F3 RID: 5363
		TWO,
		// Token: 0x040014F4 RID: 5364
		THREE,
		// Token: 0x040014F5 RID: 5365
		FOUR,
		// Token: 0x040014F6 RID: 5366
		FIVE
	}
}
