using System;
using EB;
using UnityEngine;

// Token: 0x02000288 RID: 648
public class KeyboardControlsUI : PopupScript
{
	// Token: 0x060011E4 RID: 4580 RVA: 0x0006DB9C File Offset: 0x0006BD9C
	private void Awake()
	{
		base.OnAwake();
		this._fullscreenLbl = Util.GetObjectExactMatch(base.gameObject, "FullScreen").GetComponentInChildren<UILabel>();
		if (this._fullscreenLbl != null)
		{
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.OSXWebPlayer || platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.OSXDashboardPlayer)
			{
				this._fullscreenLbl.text = "F8";
			}
			else
			{
				this._fullscreenLbl.text = "F11";
			}
		}
	}

	// Token: 0x040011D8 RID: 4568
	private UILabel _fullscreenLbl;
}
