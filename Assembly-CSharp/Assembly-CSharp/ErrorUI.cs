using System;
using EB;
using UnityEngine;

// Token: 0x0200026C RID: 620
public class ErrorUI : PopupScript
{
	// Token: 0x060010CD RID: 4301 RVA: 0x00066070 File Offset: 0x00064270
	public void ShowError(string error, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_ERROR_TITLE");
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", error);
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x000660E4 File Offset: 0x000642E4
	public void ShowOopsTitle(bool show)
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle"), show);
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x000660FC File Offset: 0x000642FC
	public void SetBGAlpha(float a)
	{
		a = Mathf.Clamp(a, 0f, 1f);
		UISprite component = Util.GetObjectExactMatch(base.gameObject, "fader").GetComponent<UISprite>();
		if (component != null)
		{
			component.alpha = a;
		}
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00066144 File Offset: 0x00064344
	protected override void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00066148 File Offset: 0x00064348
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
	}
}
