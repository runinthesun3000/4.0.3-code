using System;
using EB;
using UnityEngine;

// Token: 0x02000249 RID: 585
public class CarDetailsBanner : SaleBannerBase
{
	// Token: 0x06000F83 RID: 3971 RVA: 0x0005DA20 File Offset: 0x0005BC20
	protected override void InitializeWidgets()
	{
		this._widgets.BeforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Backing");
		if (gameObject != null)
		{
			this._widgets.Backing = gameObject.GetComponent<UISprite>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
		if (gameObject != null)
		{
			this._widgets.LabelDescription = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelTimer");
		if (gameObject != null)
		{
			this._widgets.LabelTimer = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (gameObject != null)
		{
			this._widgets.Texture = gameObject.GetComponent<UITexture>();
		}
	}
}
