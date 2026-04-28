using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200024C RID: 588
public class GaragePremiumAccountBanner : MonoBehaviour, GarageBannerManager.IGarageBanner
{
	// Token: 0x06000F95 RID: 3989 RVA: 0x0005DDF8 File Offset: 0x0005BFF8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
		if (objectExactMatch != null)
		{
			this._texture = objectExactMatch.GetComponent<UITexture>();
		}
		this._beforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		this.Initialize();
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x0005DE60 File Offset: 0x0005C060
	private void OnDestroy()
	{
		foreach (string text in this._texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x0005DECC File Offset: 0x0005C0CC
	public void Enable(bool enabled)
	{
		NGUITools.SetActive(base.gameObject, enabled);
		if (enabled)
		{
			this.Initialize();
		}
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x0005DEE8 File Offset: 0x0005C0E8
	private void Initialize()
	{
		string text = string.Empty;
		text = "ui_misc/VIP_SmIcon";
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ClockIconContainer");
		NGUITools.SetActive(objectExactMatch, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "HCContainer");
		NGUITools.SetActive(objectExactMatch2, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelTimerValue");
		if (PremiumAccountManager.Instance.IsMember())
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string empty = string.Empty;
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", empty);
			int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
			int num = timeRemaining / 86400;
			string text2 = Localizer.FormatTime(timeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text2 }));
		}
		else if (PremiumAccountManager.Instance.IsOffer())
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, false);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string text3 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_RENEW", new object[0]);
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text3);
			int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
			string text4 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text4 }));
		}
		else
		{
			if (PremiumAccountManager.Instance.UseRealMoney())
			{
				NGUITools.SetActive(objectExactMatch2, false);
				UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", PremiumAccountManager.Instance.GetLocalizedCost());
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, true);
				UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Tuning.Instance.PremiumAccountCost.ToString());
			}
			NGUITools.SetActive(objectExactMatch, false);
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
			string text5 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_JOIN", new object[0]);
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text5);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "align");
		if (objectExactMatch5 != null)
		{
			AlignUIElements component = objectExactMatch5.GetComponent<AlignUIElements>();
			if (component != null)
			{
				component.Reposition();
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			this._texturesLoaded.Add(text);
			TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			UIEventListener.Get(base.gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
		}
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x0005E1D8 File Offset: 0x0005C3D8
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (this._texture != null)
			{
				this._texture.mainTexture = texture;
				this._texture.MakePixelPerfect();
			}
			if (this._beforeLoading != null)
			{
				NGUITools.SetActive(this._beforeLoading, false);
			}
		}
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0005E238 File Offset: 0x0005C438
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("PremiumAccountUI", true);
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x0005E24C File Offset: 0x0005C44C
	private void Update()
	{
		if (PremiumAccountManager.Instance.IsMember())
		{
			int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
			int num = timeRemaining / 86400;
			string text = Localizer.FormatTime(timeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text }));
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", string.Empty);
		}
		else if (PremiumAccountManager.Instance.IsOffer())
		{
			int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
			string text2 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
			UIUtils.SetLabelContents(base.gameObject, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text2 }));
		}
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0005E320 File Offset: 0x0005C520
	public void EnableBanner(bool enabled)
	{
		this.Enable(enabled);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x0005E32C File Offset: 0x0005C52C
	public void EnableCollider(bool enabled)
	{
		base.collider.enabled = enabled;
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x0005E33C File Offset: 0x0005C53C
	public void EnableTabs(bool enabled)
	{
		if (this._tabContainer != null)
		{
			NGUITools.SetActive(this._tabContainer, enabled);
		}
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0005E35C File Offset: 0x0005C55C
	public GameObject GetGameObject()
	{
		return base.gameObject;
	}

	// Token: 0x04000FB4 RID: 4020
	private const int secondsInDay = 86400;

	// Token: 0x04000FB5 RID: 4021
	private List<string> _texturesLoaded = new List<string>();

	// Token: 0x04000FB6 RID: 4022
	private UITexture _texture;

	// Token: 0x04000FB7 RID: 4023
	private GameObject _beforeLoading;

	// Token: 0x04000FB8 RID: 4024
	private GameObject _tabContainer;
}
