using System;
using System.Diagnostics;
using EB;
using UnityEngine;

// Token: 0x02000248 RID: 584
public class BackConfirmationUI : MonoBehaviour
{
	// Token: 0x06000F7E RID: 3966 RVA: 0x0005D970 File Offset: 0x0005BB70
	private void Start()
	{
		this._quitting = false;
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x0005D97C File Offset: 0x0005BB7C
	private void OnYes()
	{
		if (!this._quitting)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("DownloadingUI", true);
			DownloadingUI component = gameObject.GetComponent<DownloadingUI>();
			if (component != null)
			{
				component.DisableSetAlphaBackOnDisable = true;
			}
			UIUtils.SetLabelContents(gameObject, "Label", string.Empty);
			Coroutines.SetTimeout(delegate
			{
				Process.GetCurrentProcess().Kill();
			}, 1000);
			this._quitting = true;
		}
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0005DA00 File Offset: 0x0005BC00
	private void OnCancel()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x04000FA9 RID: 4009
	private bool _quitting;
}
