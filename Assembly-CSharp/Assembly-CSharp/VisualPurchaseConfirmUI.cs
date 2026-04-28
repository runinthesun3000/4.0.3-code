using System;
using EB;
using UnityEngine;

// Token: 0x020002FB RID: 763
public class VisualPurchaseConfirmUI : PopupScript
{
	// Token: 0x060016FC RID: 5884 RVA: 0x0009D8C4 File Offset: 0x0009BAC4
	private void Start()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualUpgradeUI");
		this.vui = Util.FindComponent<VisualUpgradeUI>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "HardCur_btn");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "Amount");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch3);
		this._HardCurrency.text = uilabel.text;
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch2, "XPLabel");
		UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch4);
		this._hardXPRewardLbl.text = uilabel2.text;
		NGUITools.SetActive(this._HardCurrency.transform.parent.gameObject, objectExactMatch2.activeSelf);
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch, "SoftCur_btn");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch5, "Amount");
		UILabel uilabel3 = Util.FindComponent<UILabel>(objectExactMatch6);
		this._SoftCurrency.text = uilabel3.text;
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "XPLabel");
		UILabel uilabel4 = Util.FindComponent<UILabel>(objectExactMatch7);
		this._softXPRewardLbl.text = uilabel4.text;
		NGUITools.SetActive(this._SoftCurrency.transform.parent.gameObject, objectExactMatch5.activeSelf);
		if (!objectExactMatch5.activeSelf)
		{
			GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Leave_btn");
			if (objectExactMatch8 != null)
			{
				objectExactMatch8.transform.localPosition = this._leaveBtnPosition;
			}
			this._HardCurrency.transform.parent.localPosition = this._hardBtnPosition;
		}
	}

	// Token: 0x060016FD RID: 5885 RVA: 0x0009DA50 File Offset: 0x0009BC50
	protected override void Close(GameObject caller)
	{
		this.vui.CloseScreen();
		base.Close(caller);
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x0009DA64 File Offset: 0x0009BC64
	private void OnPurchaseWithHardCurrency()
	{
		this.vui.OnPurchaseWithHardCurrency();
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x0009DA74 File Offset: 0x0009BC74
	private void OnPurchaseWithSoftCurrency()
	{
		this.vui.OnPurchaseWithSoftCurrency();
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x0009DA84 File Offset: 0x0009BC84
	private void OnLeave()
	{
		this.Close(base.gameObject);
	}

	// Token: 0x0400176B RID: 5995
	private VisualUpgradeUI vui;

	// Token: 0x0400176C RID: 5996
	public UILabel _SoftCurrency;

	// Token: 0x0400176D RID: 5997
	public UILabel _HardCurrency;

	// Token: 0x0400176E RID: 5998
	public UILabel _softXPRewardLbl;

	// Token: 0x0400176F RID: 5999
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001770 RID: 6000
	public Vector3 _leaveBtnPosition;

	// Token: 0x04001771 RID: 6001
	public Vector3 _hardBtnPosition;
}
