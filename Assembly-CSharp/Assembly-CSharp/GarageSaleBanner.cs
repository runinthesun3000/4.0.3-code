using System;
using EB;
using UnityEngine;

// Token: 0x0200024D RID: 589
public class GarageSaleBanner : SaleBannerBase, GarageBannerManager.IGarageBanner
{
	// Token: 0x06000FA1 RID: 4001 RVA: 0x0005E36C File Offset: 0x0005C56C
	protected override void OnAwake()
	{
		base.OnAwake();
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x0005E38C File Offset: 0x0005C58C
	protected override void InitializeWidgets()
	{
		this._widgets.BeforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Backing");
		if (gameObject != null)
		{
			this._widgets.Backing = gameObject.GetComponent<UISprite>();
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "BeginnerSale");
		gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelDescription");
		if (gameObject != null)
		{
			this._widgets.LabelDescription = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelTimer");
		if (gameObject != null)
		{
			this._widgets.LabelTimer = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
		if (gameObject != null)
		{
			this._widgets.Texture = gameObject.GetComponent<UITexture>();
		}
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x0005E474 File Offset: 0x0005C674
	public void EnableBanner(bool enabled)
	{
		base.Enable(enabled);
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x0005E480 File Offset: 0x0005C680
	public void EnableCollider(bool enabled)
	{
		base.collider.enabled = enabled;
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x0005E490 File Offset: 0x0005C690
	public void EnableTabs(bool enabled)
	{
		if (this._tabContainer != null)
		{
			NGUITools.SetActive(this._tabContainer, enabled);
		}
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x0005E4B0 File Offset: 0x0005C6B0
	public GameObject GetGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x04000FB9 RID: 4025
	private GameObject _tabContainer;
}
