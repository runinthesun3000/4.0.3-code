using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class PurchaseConfirmUI : PopupScript
{
	// Token: 0x06001497 RID: 5271 RVA: 0x00086360 File Offset: 0x00084560
	protected override void OnStart()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.Pay;
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "ButtonWait");
		if (objectExactMatch3 != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(objectExactMatch3);
			buttonScript3.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "VipStampContainer");
		if (objectExactMatch4 != null)
		{
			global::EB.Debug.Log("OnStart: show vip = " + this._showVipStamp, new object[0]);
			NGUITools.SetActive(objectExactMatch4, this._showVipStamp);
			if (this._showVipStamp)
			{
				int num = Mathf.RoundToInt(Tuning.Instance.PremiumAccountCoinsBonus * 100f);
				UIUtils.SetLabelContents(objectExactMatch4, "Label", Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num }));
			}
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "Currency");
			if (!objectExactMatch5.activeSelf)
			{
				NGUITools.SetActive(objectExactMatch4, false);
			}
		}
		base.OnStart();
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x000864D4 File Offset: 0x000846D4
	public void BeginStamp()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "VipStampContainer");
		if (objectExactMatch != null)
		{
			StampAnimation component = objectExactMatch.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x00086520 File Offset: 0x00084720
	public void SetParam(string titleStringId, string subtitleStringId, string description, string textureName, int deliveryTime, int currency, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		global::EB.Debug.Log("currency is " + currency, new object[0]);
		this.SetParam(titleStringId, subtitleStringId, description, textureName, deliveryTime, currency, 0, callback);
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x0008655C File Offset: 0x0008475C
	public void SetParam(string titleStringId, string subtitleStringId, string description, string textureName, int deliveryTime, int softCurrency, int hardCurrency, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, PopupScript.POPUP_TYPE.OK, textureName, "ID_UI_LEVELUP_CLAIM", string.Empty);
		if (softCurrency == 0)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnOpenPurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "HardCurrency");
		UIUtils.SetLabelContents(objectExactMatch, Localizer.FormatNumber((float)hardCurrency, true));
		NGUITools.SetActive(objectExactMatch, hardCurrency != 0);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Currency");
		if (objectExactMatch2 != null)
		{
			global::EB.Debug.Log("softCurrency = " + softCurrency, new object[0]);
			if (softCurrency > 0)
			{
				bool flag = PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f;
				this._showVipStamp = flag;
				NGUITools.SetActive(objectExactMatch2, true);
				UIUtils.SetLabelContents(objectExactMatch2, Localizer.FormatNumber((float)softCurrency, true));
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, false);
				objectExactMatch.transform.position = objectExactMatch2.transform.position;
			}
			global::EB.Debug.Log("showVIPStamp = " + this._showVipStamp, new object[0]);
		}
		this._callback = callback;
		if (deliveryTime > 0)
		{
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Instant");
			NGUITools.SetActive(objectExactMatch3, false);
			string text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(deliveryTime, true) });
			UIUtils.SetLabelContents(base.gameObject, "LabelTime", text);
		}
		else
		{
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Delay");
			NGUITools.SetActive(objectExactMatch4, false);
		}
		if (string.IsNullOrEmpty(textureName))
		{
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "Sprite_Checkmark");
			NGUITools.SetActive(objectExactMatch5, false);
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			if (objectExactMatch6 != null)
			{
				UILabel component = objectExactMatch6.GetComponent<UILabel>();
				if (component != null)
				{
					component.pivot = UIWidget.Pivot.Top;
				}
				objectExactMatch6.transform.localPosition = new Vector3(0f, objectExactMatch6.transform.localPosition.y, objectExactMatch6.transform.localPosition.z);
			}
			GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
			if (objectExactMatch7 != null)
			{
				UILabel component2 = objectExactMatch7.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.pivot = UIWidget.Pivot.Center;
				}
				objectExactMatch7.transform.localPosition = new Vector3(0f, objectExactMatch7.transform.localPosition.y, objectExactMatch7.transform.localPosition.z);
			}
		}
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x00086828 File Offset: 0x00084A28
	private void OnOk(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x00086858 File Offset: 0x00084A58
	private void Pay(GameObject caller)
	{
		ScreenManager.Instance.ShowError("Not Implemented!", null);
	}

	// Token: 0x04001470 RID: 5232
	private bool _showVipStamp;
}
