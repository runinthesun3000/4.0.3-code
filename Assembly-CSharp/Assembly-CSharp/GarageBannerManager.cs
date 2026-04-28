using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using UnityEngine;

// Token: 0x0200024A RID: 586
public class GarageBannerManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x06000F85 RID: 3973 RVA: 0x0005DB58 File Offset: 0x0005BD58
	private void Awake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "BannerPremiumAccount");
		if (gameObject != null)
		{
			this._vipBanner = gameObject.GetComponent<GaragePremiumAccountBanner>();
			if (this._vipBanner != null)
			{
				this._banners.Add(this._vipBanner);
			}
			this._origPos = gameObject.transform.localPosition;
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "BannerSale");
		if (gameObject != null)
		{
			this._saleBanner = gameObject.GetComponent<GarageSaleBanner>();
			if (this._saleBanner != null)
			{
				this._banners.Add(this._saleBanner);
			}
			this._origPos = gameObject.transform.localPosition;
			this._hidePos = this._origPos + Vector3.up * this._hideOffset;
		}
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x0005DC50 File Offset: 0x0005BE50
	private void Start()
	{
		this.InitializeBanner();
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x0005DC58 File Offset: 0x0005BE58
	private void Update()
	{
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x0005DC5C File Offset: 0x0005BE5C
	private void OnDestroy()
	{
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x0005DC70 File Offset: 0x0005BE70
	private void InitializeBanner()
	{
		base.StopAllCoroutines();
		bool isSaleAvailable = SaleManager.Instance.IsSaleAvailable;
		bool flag = Profile.Instance.LastCompletedTutorialId == 17 && Tuning.Instance.PremiumAccountOn;
		bool flag2 = isSaleAvailable && flag;
		if (this._saleBanner != null)
		{
			this._saleBanner.Enable(isSaleAvailable);
			this._saleBanner.EnableTabs(flag2);
		}
		if (this._vipBanner != null)
		{
			this._vipBanner.Enable(flag);
			this._vipBanner.EnableTabs(flag2);
		}
		if (flag2)
		{
			this._saleBanner.transform.localPosition = this._hidePos;
			this._vipBanner.transform.localPosition = this._hidePos;
			this._saleBanner.EnableCollider(false);
			this._vipBanner.EnableCollider(false);
			base.StartCoroutine("AnimateBanner");
		}
		else
		{
			this._saleBanner.transform.localPosition = this._origPos;
			this._vipBanner.transform.localPosition = this._origPos;
			this._saleBanner.EnableCollider(true);
			this._vipBanner.EnableCollider(true);
		}
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x0005DDAC File Offset: 0x0005BFAC
	private IEnumerator AnimateBanner()
	{
		int counter = 0;
		for (;;)
		{
			this._isAnimating = true;
			AnimatePosition.Do(this._banners[counter].GetGameObject(), EZAnimation.ANIM_MODE.FromTo, this._hidePos, this._origPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this._animationDuration, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
			{
				this._isAnimating = false;
			}));
			while (this._isAnimating)
			{
				yield return new WaitForEndOfFrame();
			}
			this._banners[counter].EnableCollider(true);
			yield return new WaitForSeconds(this._holdTime);
			this._banners[counter].EnableCollider(false);
			this._isAnimating = true;
			AnimatePosition.Do(this._banners[counter].GetGameObject(), EZAnimation.ANIM_MODE.FromTo, this._origPos, this._hidePos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this._animationDuration, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
			{
				this._isAnimating = false;
			}));
			while (this._isAnimating)
			{
				yield return new WaitForEndOfFrame();
			}
			counter++;
			if (counter >= this._banners.Count)
			{
				counter = 0;
			}
		}
		yield break;
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0005DDC8 File Offset: 0x0005BFC8
	private void OnBannerStateChange()
	{
		this.InitializeBanner();
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x0005DDD0 File Offset: 0x0005BFD0
	public void OnOffersFetched()
	{
		this.InitializeBanner();
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x0005DDDC File Offset: 0x0005BFDC
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x0005DDE0 File Offset: 0x0005BFE0
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04000FAB RID: 4011
	private GarageSaleBanner _saleBanner;

	// Token: 0x04000FAC RID: 4012
	private GaragePremiumAccountBanner _vipBanner;

	// Token: 0x04000FAD RID: 4013
	private List<GarageBannerManager.IGarageBanner> _banners = new List<GarageBannerManager.IGarageBanner>();

	// Token: 0x04000FAE RID: 4014
	private Vector3 _origPos = Vector3.zero;

	// Token: 0x04000FAF RID: 4015
	private Vector3 _hidePos = Vector3.zero;

	// Token: 0x04000FB0 RID: 4016
	private bool _isAnimating;

	// Token: 0x04000FB1 RID: 4017
	public float _hideOffset = 100f;

	// Token: 0x04000FB2 RID: 4018
	public float _holdTime = 5f;

	// Token: 0x04000FB3 RID: 4019
	public float _animationDuration = 1f;

	// Token: 0x0200024B RID: 587
	public interface IGarageBanner
	{
		// Token: 0x06000F90 RID: 3984
		void EnableBanner(bool enabled);

		// Token: 0x06000F91 RID: 3985
		void EnableCollider(bool enabled);

		// Token: 0x06000F92 RID: 3986
		void EnableTabs(bool enabled);

		// Token: 0x06000F93 RID: 3987
		GameObject GetGameObject();
	}
}
