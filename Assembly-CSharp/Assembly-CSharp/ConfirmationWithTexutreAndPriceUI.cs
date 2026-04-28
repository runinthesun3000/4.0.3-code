using System;
using EB;
using UnityEngine;

// Token: 0x0200025C RID: 604
public class ConfirmationWithTexutreAndPriceUI : PopupScript
{
	// Token: 0x0600102B RID: 4139 RVA: 0x000618F4 File Offset: 0x0005FAF4
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, disableBackButton, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", "ID_UI_VISUALCONFIRM_LEAVE", callback);
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00061924 File Offset: 0x0005FB24
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, string hardCurrencyPrice, string softCurrencyPrice, string leaveLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		if (popupType == PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD)
		{
			this._rightButtonPosition = new Vector3(273f, -254f, 0f);
			this._leftButtonPosition = new Vector3(-273f, -254f, 0f);
			this._centerButtonPosition = new Vector3(0f, -254f, 0f);
		}
		base.SetParameters(titleStringId, subtitleStringId, description, popupType, textureName, hardCurrencyPrice, softCurrencyPrice, leaveLabel);
		this._disableBackButton = disableBackButton;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		if (objectExactMatch != null)
		{
			if (currency > 0)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UIUtils.SetLabelContents(objectExactMatch, Localizer.FormatNumber((float)currency, true));
			}
			else
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
		}
		this._callback = callback;
		if (string.IsNullOrEmpty(textureName))
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			if (objectExactMatch2 != null)
			{
				UILabel component = objectExactMatch2.GetComponent<UILabel>();
				if (component != null)
				{
					component.pivot = UIWidget.Pivot.Top;
				}
				objectExactMatch2.transform.localPosition = new Vector3(0f, objectExactMatch2.transform.localPosition.y, objectExactMatch2.transform.localPosition.z);
			}
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
			if (objectExactMatch3 != null)
			{
				UILabel component2 = objectExactMatch3.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.pivot = UIWidget.Pivot.Center;
				}
				objectExactMatch3.transform.localPosition = new Vector3(0f, objectExactMatch3.transform.localPosition.y, objectExactMatch3.transform.localPosition.z);
			}
		}
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00061AE8 File Offset: 0x0005FCE8
	public void ToggleButton(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
			NGUITools.SetActive(this._okGameObject, enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
			NGUITools.SetActive(this._cancelGameObject, enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CLOSE:
			NGUITools.SetActive(this._leaveGameObject, enable);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00061B40 File Offset: 0x0005FD40
	public void ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
			NGUITools.SetActive(Util.GetObjectExactMatch(this._okGameObject, "Icon"), enable);
			this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk").GetComponent<UILabel>(), enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
			NGUITools.SetActive(Util.GetObjectExactMatch(this._cancelGameObject, "Icon"), enable);
			this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._okGameObject, "LabelBtnCancel").GetComponent<UILabel>(), enable);
			return;
		}
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00061BD4 File Offset: 0x0005FDD4
	public void TogglePrestigeIcon(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		UILabel component = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk").GetComponent<UILabel>();
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
		{
			GameObject gameObject = Util.GetObjectExactMatch(this._okGameObject, "PrestigeIcon");
			if (gameObject != null)
			{
				gameObject.transform.localPosition = new Vector3(-90f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._okGameObject, "BG_scale");
				objectExactMatch.transform.localScale = new Vector3(0.8f, objectExactMatch.transform.localScale.y, objectExactMatch.transform.localScale.z);
				NGUITools.SetActive(gameObject, enable);
				component.pivot = UIWidget.Pivot.Left;
				component.gameObject.transform.localPosition = new Vector3(-36f, 84f, -3f);
			}
			return;
		}
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
		{
			GameObject gameObject = Util.GetObjectExactMatch(this._cancelGameObject, "PrestigeIcon");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
				this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._cancelGameObject, "LabelBtnCancel").GetComponent<UILabel>(), enable);
			}
			return;
		}
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00061D34 File Offset: 0x0005FF34
	private void FixButtonLabelPosition(UILabel label, bool enable)
	{
		if (enable)
		{
			label.pivot = UIWidget.Pivot.Left;
			label.gameObject.transform.localPosition = new Vector3(-46f, 84f, -3f);
		}
		else
		{
			label.pivot = UIWidget.Pivot.Center;
			label.gameObject.transform.localPosition = new Vector3(0f, 84f, -3f);
		}
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x00061DA4 File Offset: 0x0005FFA4
	public void SetXPReward(int softCurrencyXpReward, int hardCurrencyXPReward)
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "SoftXPLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "HardXPLabel").GetComponent<UILabel>();
		component.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { string.Format("{0:0}", softCurrencyXpReward) });
		component2.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { string.Format("{0:0}", hardCurrencyXPReward) });
		NGUITools.SetActive(component.transform.parent.gameObject, softCurrencyXpReward != 0);
		NGUITools.SetActive(component2.transform.parent.gameObject, hardCurrencyXPReward != 0);
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00061E68 File Offset: 0x00060068
	private void OnPurchaseWithHardCurrency()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		}
		else
		{
			this._pressedButton = PopupScript.CALLBACK_BUTTON.HARD_PURCHASE;
		}
		base.ClosePopup();
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00061E9C File Offset: 0x0006009C
	private void OnPurchaseWithSoftCurrency()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE;
		base.ClosePopup();
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00061EAC File Offset: 0x000600AC
	private void OnLeave()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CLOSE;
		base.ClosePopup();
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00061EBC File Offset: 0x000600BC
	public void ToggleSaleBanners(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, enable);
		}
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, enable);
		}
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00061F14 File Offset: 0x00060114
	public void SetupSalePrices(CarDB.CarMetaData carMetadata)
	{
		this.SetupSaleBanner(carMetadata.softCost, carMetadata.softCostSale, Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft"));
		this.SetupSaleBanner(carMetadata.hardCost, carMetadata.hardCostSale, Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard"));
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00061F68 File Offset: 0x00060168
	private void SetupSaleBanner(int cost, int costSale, GameObject saleBannerGameObj)
	{
		if (costSale <= 0)
		{
			NGUITools.SetActive(saleBannerGameObj, false);
			return;
		}
		string text = string.Format("{0:0}", cost);
		GameObject objectExactMatch = Util.GetObjectExactMatch(saleBannerGameObj, "LabelCostSale");
		if (objectExactMatch != null)
		{
			UIUtils.SetLabelContents(objectExactMatch, text);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(saleBannerGameObj, "ScratchPanel");
		if (objectExactMatch2 != null)
		{
			int length = text.Length;
			float num = 1.2f * (float)length / 3f;
			objectExactMatch2.transform.localScale = new Vector3(num, 1f, 1f);
		}
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00062008 File Offset: 0x00060208
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnLeave();
		}
	}
}
