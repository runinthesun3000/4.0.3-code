using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200025B RID: 603
public class ConfirmationUI : PopupScript
{
	// Token: 0x06001023 RID: 4131 RVA: 0x000617B8 File Offset: 0x0005F9B8
	protected override void OnAwake()
	{
		this._buttonFB = Util.GetObjectExactMatch(base.gameObject, "FacebookButton");
		NGUITools.SetActive(this._buttonFB, false);
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x000617E8 File Offset: 0x0005F9E8
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null);
		this._callback = callback;
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00061804 File Offset: 0x0005FA04
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null, okLabel, cancelLabel);
		this._callback = callback;
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x0006182C File Offset: 0x0005FA2C
	public void SetParametersFB(string title, string desc, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null, okLabel, cancelLabel);
		this._callback = callback;
		if (this._buttonFB != null)
		{
			NGUITools.SetActive(this._buttonFB, true);
			this._buttonFB.transform.position = this._okGameObject.transform.position;
			NGUITools.SetActive(this._okGameObject, false);
		}
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x000618A0 File Offset: 0x0005FAA0
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x000618B0 File Offset: 0x0005FAB0
	private void OnCancel()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this.OnOk();
			return;
		}
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x000618D4 File Offset: 0x0005FAD4
	private void OnFB()
	{
		Hub.Instance.LoginManager.LoginFacebook();
		base.ClosePopup();
	}

	// Token: 0x0400102F RID: 4143
	private GameObject _buttonFB;
}
