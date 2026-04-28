using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002B7 RID: 695
public class OutOfFuelUI : PopupScript
{
	// Token: 0x060013F8 RID: 5112 RVA: 0x000805AC File Offset: 0x0007E7AC
	public void Init(OutOfFuelUI.FuelType type)
	{
		this._fuelType = type;
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.OnInitEnergy();
		}
		else
		{
			this.OnInitOnlineFuel();
		}
		this.RefreshButtons();
		this.RefreshTimer();
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x000805E0 File Offset: 0x0007E7E0
	private void OnInitEnergy()
	{
		this.SetParameters("ID_UI_OUT_OF_FUEL_TITLE", "ID_UI_OUT_OF_FUEL_SUB", "ID_UI_OUT_OF_FUEL_DESC", PopupScript.POPUP_TYPE.OK, "ui_portraits/story_actorpopup_small_Tej");
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
		hashtable["source"] = OutOfFuelUI.Source;
		Telemetry.Event("customer/energy_empty", 1, hashtable);
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x00080688 File Offset: 0x0007E888
	private void OnInitOnlineFuel()
	{
		this.SetParameters("ID_UI_OUT_OF_ONLINE_FUEL_TITLE", "ID_UI_OUT_OF_ONLINE_FUEL_SUB", "ID_UI_OUT_OF_ONLINE_FUEL_DESC", PopupScript.POPUP_TYPE.OK, "ui_portraits/story_actorpopup_small_Tej");
		UIUtils.SetLabelContents(base.gameObject, "LabelNext", "ID_UI_OUT_OF_ONLINE_FUEL_NEXT");
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
		hashtable["source"] = OutOfFuelUI.Source;
		Telemetry.Event("customer/onlinefuel_empty", 1, hashtable);
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x00080744 File Offset: 0x0007E944
	private void ResizeTextToFit(GameObject container, string labelName)
	{
		UILabel component = Util.GetObjectExactMatch(container, labelName).GetComponent<UILabel>();
		if (this.defaultLabelSize == Vector3.zero)
		{
			this.defaultLabelSize = component.transform.localScale;
		}
		UIUtils.AssignTextAndResize(component, component.text, this.defaultLabelSize);
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x00080798 File Offset: 0x0007E998
	private void GetFuelCost(out int actualCost, out int baseCost)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			actualCost = ((Tuning.Instance.FuelCostSale <= 0) ? Tuning.Instance.FuelCost : Tuning.Instance.FuelCostSale);
			baseCost = Tuning.Instance.FuelCost;
		}
		else
		{
			actualCost = ((Tuning.Instance.OnlineFuelCostSale <= 0) ? Tuning.Instance.OnlineFuelCost : Tuning.Instance.OnlineFuelCostSale);
			baseCost = Tuning.Instance.OnlineFuelCost;
		}
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x00080824 File Offset: 0x0007EA24
	private void GetUpgradeCost(out int actualCost, out int baseCost)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			actualCost = ((Tuning.Instance.FuelUpgradeCostSale <= 0) ? Tuning.Instance.FuelUpgradeCost : Tuning.Instance.FuelUpgradeCostSale);
			baseCost = Tuning.Instance.FuelUpgradeCost;
		}
		else
		{
			actualCost = ((Tuning.Instance.OnlineFuelUpgradeCostSale <= 0) ? Tuning.Instance.OnlineFuelUpgradeCost : Tuning.Instance.OnlineFuelUpgradeCostSale);
			baseCost = Tuning.Instance.OnlineFuelUpgradeCost;
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000808B0 File Offset: 0x0007EAB0
	private void RefreshButtons()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonRequest");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		this.ResizeTextToFit(objectExactMatch, "Label");
		if (objectExactMatch2 != null)
		{
			int num = 0;
			int num2 = 0;
			this.GetFuelCost(out num, out num2);
			UIUtils.SetLabelContents(objectExactMatch2, "LabelCost", num.ToString());
			this._fillXPLbl.text = "ID_UI_HUD_BONUS";
			UILabel fillXPLbl = this._fillXPLbl;
			fillXPLbl.text = fillXPLbl.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(num2, false));
			this.ResizeTextToFit(objectExactMatch2, "Label");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "SaleBannerPay");
			if (objectExactMatch3 != null)
			{
				bool flag = num != num2;
				NGUITools.SetActive(objectExactMatch3, flag);
				if (flag)
				{
					UIUtils.SetLabelContents(objectExactMatch2, "LabelPayCostSale", num2);
					GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch2, "ScratchPanelPay");
					if (objectExactMatch4 != null)
					{
						int length = num2.ToString().Length;
						float num3 = 1.2f * (float)length / 3f;
						objectExactMatch4.transform.localScale = new Vector3(num3, 1f, 1f);
					}
				}
			}
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ButtonUpgrade");
		if (objectExactMatch5 != null)
		{
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "HelpUpgrade");
			bool flag2 = ((this._fuelType != OutOfFuelUI.FuelType.Energy) ? Profile.Instance.IsOnlineFuelUpgraded : Profile.Instance.IsEnergyUpgraded);
			if (flag2)
			{
				NGUITools.SetActive(objectExactMatch5, false);
				if (objectExactMatch6 != null)
				{
					NGUITools.SetActive(objectExactMatch6, false);
				}
				if (objectExactMatch != null)
				{
					objectExactMatch.transform.localPosition = objectExactMatch5.transform.localPosition;
				}
			}
			else
			{
				int num4 = 0;
				int num5 = 0;
				this.GetUpgradeCost(out num4, out num5);
				UIUtils.SetLabelContents(objectExactMatch5, "LabelCost", num4.ToString());
				this._upgradeXPLbl.text = "ID_UI_HUD_BONUS";
				UILabel upgradeXPLbl = this._upgradeXPLbl;
				upgradeXPLbl.text = upgradeXPLbl.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(num5, false));
				if (objectExactMatch6 != null)
				{
					NGUITools.SetActive(objectExactMatch6, true);
					UIUtils.SetLabelContents(objectExactMatch6, (this._fuelType != OutOfFuelUI.FuelType.Energy) ? Localizer.Format("ID_UI_OUT_OF_ONLINE_FUEL_UPGRADE_HELP", new object[] { Tuning.Instance.OnlineFuelUpgrade }) : Localizer.Format("ID_UI_OUT_OF_FUEL_UPGRADE_HELP", new object[] { Tuning.Instance.OnlineFuelUpgrade }));
				}
				GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "SaleBannerUpgrade");
				if (objectExactMatch7 != null)
				{
					bool flag3 = num4 != num5;
					NGUITools.SetActive(objectExactMatch7, flag3);
					if (flag3)
					{
						UIUtils.SetLabelContents(objectExactMatch5, "LabelUpgradeCostSale", num5);
						GameObject objectExactMatch8 = Util.GetObjectExactMatch(objectExactMatch5, "ScratchPanelUpgrade");
						if (objectExactMatch8 != null)
						{
							int length2 = num5.ToString().Length;
							float num6 = 1.2f * (float)length2 / 3f;
							objectExactMatch8.transform.localScale = new Vector3(num6, 1f, 1f);
						}
					}
				}
			}
			this.ResizeTextToFit(objectExactMatch5, "Label");
		}
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x00080C24 File Offset: 0x0007EE24
	private void RefreshTimer()
	{
		string text = ((this._fuelType != OutOfFuelUI.FuelType.Energy) ? Localizer.Format("ID_UI_OUT_OF_ONLINE_FUEL_TIME", new object[] { Localizer.FormatTime(Profile.Instance.TimeToNextOnlineFuel, true) }) : Localizer.Format("ID_UI_OUT_OF_FUEL_TIME", new object[] { Localizer.FormatTime(Profile.Instance.TimeToNextEnergy, true) }));
		UIUtils.SetLabelContents(base.gameObject, "LabelTime", text);
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x00080C9C File Offset: 0x0007EE9C
	protected override void OnUpdate()
	{
		this.RefreshTimer();
		base.OnUpdate();
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x00080CAC File Offset: 0x0007EEAC
	private void Pay(GameObject caller)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.BuyEnergy();
		}
		else
		{
			this.BuyOnlineFuel();
		}
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x00080CCC File Offset: 0x0007EECC
	private void BuyEnergy()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetFuelCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "fuel", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.RefillEnergy();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/energy_refill", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x00080D40 File Offset: 0x0007EF40
	private void BuyOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetFuelCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "onlinefuel", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_refill", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x00080DB4 File Offset: 0x0007EFB4
	private void ComingSoon(GameObject calller)
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x00080DC4 File Offset: 0x0007EFC4
	private void Upgrade(GameObject caller)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.UpgradeEnergy();
		}
		else
		{
			this.UpgradeOnlineFuel();
		}
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x00080DE4 File Offset: 0x0007EFE4
	private void UpgradeEnergy()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "fuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeEnergyCap();
				Profile.Instance.RefillEnergy();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/energy_upgrade", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x00080E58 File Offset: 0x0007F058
	private void UpgradeOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "onlinefuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeOnlineFuelCap();
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_upgrade", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x040013EE RID: 5102
	public static string Source = string.Empty;

	// Token: 0x040013EF RID: 5103
	public UILabel _upgradeXPLbl;

	// Token: 0x040013F0 RID: 5104
	public UILabel _fillXPLbl;

	// Token: 0x040013F1 RID: 5105
	private Vector3 defaultLabelSize = Vector3.zero;

	// Token: 0x040013F2 RID: 5106
	private OutOfFuelUI.FuelType _fuelType;

	// Token: 0x020002B8 RID: 696
	public enum FuelType
	{
		// Token: 0x040013F4 RID: 5108
		Energy,
		// Token: 0x040013F5 RID: 5109
		OnlineFuel
	}
}
