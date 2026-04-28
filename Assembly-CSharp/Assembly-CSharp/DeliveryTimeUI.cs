using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000269 RID: 617
public class DeliveryTimeUI : PopupScript
{
	// Token: 0x17000294 RID: 660
	// (get) Token: 0x060010A8 RID: 4264 RVA: 0x00065434 File Offset: 0x00063634
	// (set) Token: 0x060010A7 RID: 4263 RVA: 0x000653E0 File Offset: 0x000635E0
	private bool TransactionInProgress
	{
		get
		{
			return this._transactionInProgress;
		}
		set
		{
			if (value == this._transactionInProgress)
			{
				return;
			}
			this._transactionInProgress = value;
			if (this._transactionInProgress)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
			}
		}
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x0006543C File Offset: 0x0006363C
	protected override void OnStart()
	{
		this.StartTime = this.upgradeAttributes.StartDeliveryTime;
		this._recipe = Profile.Instance.Recipe;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		this._payButton = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		if (this._payButton != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(this._payButton);
			buttonScript2.onButtonClick += this.Pay;
			this._xpLabel = Util.GetObjectExactMatch(base.gameObject, "XPLabel");
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonWait");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript3.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.transform.parent.gameObject, "PerformanceUpgradeUI");
		this.pui = Util.FindComponent<PerformanceUpgradeUI>(objectExactMatch3);
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
		string text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString().ToUpper();
		string text2 = Localizer.Format(text, new object[0]);
		UIUtils.SetLabelContents(objectExactMatch4, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { text2.ToLower() }));
		base.StartCoroutine("UpdateClock");
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString();
		this._levelNumber.text = (this._recipe._engineUpgradeList[(int)this._SelectedCategory] + 2).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this._SelectedCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
		if (!this._transactionInProgress)
		{
			this.TransactionInProgress = true;
			this._recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.SaveActiveRecipe(this._recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				this.TransactionInProgress = false;
			}));
		}
		base.OnStart();
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x000656A0 File Offset: 0x000638A0
	protected override void OnDestroy()
	{
		if (this._transactionInProgress)
		{
			this.TransactionInProgress = false;
		}
		this.pui.RefreshScreen(this._SelectedCategory, false, true);
		base.OnDestroy();
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x000656D0 File Offset: 0x000638D0
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)this._SelectedCategory;
		num++;
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00065714 File Offset: 0x00063914
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00065730 File Offset: 0x00063930
	private IEnumerator UpdateClock()
	{
		for (;;)
		{
			this._remaining = Profile.Instance.TimeToDelivery(this.StartTime + this.upgradeAttributes._deliveryTime);
			if (this._remaining < 0)
			{
				this._remaining = 0;
			}
			string delvieryString = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(this._remaining, true) });
			UIUtils.SetLabelContents(base.gameObject, "LabelTime", delvieryString);
			if (this._payButton != null)
			{
				int newCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, this._remaining);
				if (newCost != this._cost)
				{
					this._cost = newCost;
					UIUtils.SetLabelContents(this._payButton, "LabelCost", this._cost);
					if (this._xpLabel != null)
					{
						UILabel xpLabel = this._xpLabel.GetComponent<UILabel>();
						xpLabel.text = "ID_UI_HUD_BONUS";
						UILabel uilabel = xpLabel;
						uilabel.text = uilabel.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(this._cost, true));
					}
				}
			}
			if (global::EB.Time.Now >= this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
		this._recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			if (this._transactionInProgress)
			{
				this.TransactionInProgress = false;
			}
			this.pui.RefreshScreen(this._SelectedCategory, false, true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
			if (this.isWaitingCallback != null)
			{
				this.isWaitingCallback(true);
			}
			if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
			{
				ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
			}
		}));
		yield break;
		yield break;
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x0006574C File Offset: 0x0006394C
	private void OnOk(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
		if (!this._transactionInProgress)
		{
			this.TransactionInProgress = true;
			this._recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.SaveActiveRecipe(this._recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				this.TransactionInProgress = false;
				if (this.isWaitingCallback != null)
				{
					this.isWaitingCallback(true);
				}
				if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
				{
					ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
				}
			}));
		}
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x000657D0 File Offset: 0x000639D0
	private void Pay(GameObject caller)
	{
		this.TransactionInProgress = true;
		WalletListener.Instance.Debit(this._cost, "deliverytime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				base.StopCoroutine("UpdateClock");
				this.upgradeAttributes.StartDeliveryTime = 0;
				this.pui.UpgradeCar(this._SelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool suc)
				{
					this.TransactionInProgress = false;
					if (this.isWaitingCallback != null)
					{
						this.isWaitingCallback(false);
					}
					ScreenManager.Instance.ClosePopup();
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = this._recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["type"] = this._SelectedCategory;
					hashtable["index"] = this._itemIndex;
					hashtable["hard"] = this._cost;
					hashtable["remaining"] = this._remaining;
					hashtable["xp"] = Economy.CalculateXPForHardSpent(this._cost, true);
					Telemetry.Event("custom/deliver", 1, hashtable);
				}));
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
		})));
	}

	// Token: 0x040010A9 RID: 4265
	private PerformanceUpgradeUI pui;

	// Token: 0x040010AA RID: 4266
	public CarEngineUpgrade.UpgradeAttributes upgradeAttributes;

	// Token: 0x040010AB RID: 4267
	public CarDB.ENGINE_UPGRADE_CATEGORY _SelectedCategory;

	// Token: 0x040010AC RID: 4268
	public int _itemIndex;

	// Token: 0x040010AD RID: 4269
	public UILabel _levelNumber;

	// Token: 0x040010AE RID: 4270
	public UILabel _partName;

	// Token: 0x040010AF RID: 4271
	public UITexture _thumbnail;

	// Token: 0x040010B0 RID: 4272
	private GameObject _payButton;

	// Token: 0x040010B1 RID: 4273
	private GameObject _xpLabel;

	// Token: 0x040010B2 RID: 4274
	private int StartTime;

	// Token: 0x040010B3 RID: 4275
	private int _remaining;

	// Token: 0x040010B4 RID: 4276
	private int _cost;

	// Token: 0x040010B5 RID: 4277
	private CarDB.Recipe _recipe;

	// Token: 0x040010B6 RID: 4278
	public global::EB.Action<bool> isWaitingCallback;

	// Token: 0x040010B7 RID: 4279
	private bool _transactionInProgress;
}
