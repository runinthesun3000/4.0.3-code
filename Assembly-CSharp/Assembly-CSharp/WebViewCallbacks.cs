using System;
using EB;
using UnityEngine;

// Token: 0x020002FE RID: 766
public class WebViewCallbacks : MonoBehaviour
{
	// Token: 0x06001751 RID: 5969 RVA: 0x000A0598 File Offset: 0x0009E798
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		WebViewCallbacks.ExecuteOnURL = null;
	}

	// Token: 0x06001752 RID: 5970 RVA: 0x000A05AC File Offset: 0x0009E7AC
	private void WebViewDidShow()
	{
		global::EB.Debug.LogError("WebViewDidShow", new object[0]);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x06001753 RID: 5971 RVA: 0x000A05F8 File Offset: 0x0009E7F8
	private void WebViewWillHide()
	{
		global::EB.Debug.LogError("WebViewWillHide", new object[0]);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableRender");
			Camera.mainCamera.SendMessage("EnableInput");
		}
		ScreenManager.Instance.BroadcastMessage("OnWebViewClosed");
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x000A0654 File Offset: 0x0009E854
	private void OnPopupUrl(string url)
	{
		global::EB.Debug.LogError(url, new object[0]);
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06001755 RID: 5973 RVA: 0x000A0664 File Offset: 0x0009E864
	// (set) Token: 0x06001756 RID: 5974 RVA: 0x000A066C File Offset: 0x0009E86C
	public static global::EB.Action<string> ExecuteOnURL { get; set; }

	// Token: 0x06001757 RID: 5975 RVA: 0x000A0674 File Offset: 0x0009E874
	public static void ForceExecuteOnUrl(string url)
	{
		if (WebViewCallbacks.ExecuteOnURL != null)
		{
			global::EB.Uri uri = new global::EB.Uri(url);
			if (uri.Protocol == "client")
			{
				WebViewCallbacks.ExecuteOnURL(uri.Path);
			}
			else if (uri.Protocol.Contains("http"))
			{
				Application.OpenURL(url);
			}
		}
	}

	// Token: 0x06001758 RID: 5976 RVA: 0x000A06D8 File Offset: 0x0009E8D8
	private void OnUrl(string url)
	{
		WebViewCallbacks.ExecuteOnURL(url);
	}
}
