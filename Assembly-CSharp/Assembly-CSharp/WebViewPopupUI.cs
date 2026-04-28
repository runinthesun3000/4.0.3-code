using System;
using EB;
using UnityEngine;

// Token: 0x020002FF RID: 767
public class WebViewPopupUI : PopupScript
{
	// Token: 0x0600175B RID: 5979 RVA: 0x000A0724 File Offset: 0x0009E924
	public static void SetupPopup(ScreenManager.PopupType s, string title, string label, bool prize = false, string url = "")
	{
		WebViewPopupUI.screenToOpen = s;
		WebViewPopupUI.titleLabel = title;
		WebViewPopupUI.buttonLabel = label;
		WebViewPopupUI.wonPrize = prize;
		WebViewPopupUI.customurl = url;
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x000A0748 File Offset: 0x0009E948
	private void Start()
	{
		base.OnStart();
		WebViewCallbacks.ExecuteOnURL = new global::EB.Action<string>(this.OnCallToAction);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = WebViewPopupUI.titleLabel;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript.onButtonClick += this.OnButtonPress;
			UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel2.text = WebViewPopupUI.buttonLabel;
			ControllerCursor.LockToPos(objectExactMatch2.transform.position);
		}
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		Transform transform = Util.GetObject(base.gameObject, "bg_inner", true).transform;
		Vector3 localScale = transform.localScale;
		Vector3 localPosition = transform.localPosition;
		float num = localScale.y / (float)uiroot.manualHeight;
		float num2 = 0.5f - num * 0.5f - localPosition.y / (float)uiroot.manualHeight;
		ScreenManager.Instance.OpenWebPopup(WebViewPopupUI.screenToOpen, 0f, num2, 1f, num, WebViewPopupUI.customurl);
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x000A0888 File Offset: 0x0009EA88
	protected override void OnClose()
	{
		ScreenManager.Instance.CloseWebPopup();
		base.OnClose();
		WebViewCallbacks.ExecuteOnURL = null;
		if (WebViewPopupUI.screenToOpen == ScreenManager.PopupType.Message)
		{
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
		}
		ControllerCursor.UnlockPos();
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x000A08CC File Offset: 0x0009EACC
	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			this.OnClose();
		}
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x000A08DC File Offset: 0x0009EADC
	private void OnCallToAction(string url)
	{
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x000A08E0 File Offset: 0x0009EAE0
	private void OnButtonPress(GameObject caller)
	{
		switch (WebViewPopupUI.screenToOpen)
		{
		case ScreenManager.PopupType.TournamentStarted:
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			break;
		case ScreenManager.PopupType.TournamentEnded:
			base.ClosePopup();
			if (WebViewPopupUI.wonPrize)
			{
				ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
			}
			break;
		case ScreenManager.PopupType.Message:
			base.ClosePopup();
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
			break;
		default:
			base.ClosePopup();
			break;
		}
	}

	// Token: 0x040017C8 RID: 6088
	private static ScreenManager.PopupType screenToOpen;

	// Token: 0x040017C9 RID: 6089
	private static bool wonPrize = false;

	// Token: 0x040017CA RID: 6090
	private static string customurl = string.Empty;

	// Token: 0x040017CB RID: 6091
	private static string titleLabel = string.Empty;

	// Token: 0x040017CC RID: 6092
	private static string buttonLabel = string.Empty;
}
