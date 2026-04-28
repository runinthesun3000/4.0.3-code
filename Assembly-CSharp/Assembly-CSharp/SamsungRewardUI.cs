using System;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class SamsungRewardUI : MonoBehaviour
{
	// Token: 0x060015B5 RID: 5557 RVA: 0x00093CA8 File Offset: 0x00091EA8
	private void Start()
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>();
		if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()) && this.IsGalaxyDevice())
		{
			component.text = "ID_UI_GALAXY_REWARD";
		}
		else
		{
			if (!SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				global::EB.Debug.LogWarning("SAMSUNG reward screen is displayed on a non-samsung device", new object[0]);
				this.OnOk();
				return;
			}
			component.text = "ID_UI_SAMSUNG_REWARD";
		}
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "GoldLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "SamsungLabel").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "SoftCurrencyLabel").GetComponent<UILabel>();
		component2.text = Localizer.FormatNumber(10f, true);
		component4.text = Localizer.FormatNumber(10000f, true);
		component3.text = "ID_UI_SAMSUNG_VINYL";
		this._coinCentTexture = Util.GetObjectExactMatch(base.gameObject, "CoinTexture").GetComponent<UITexture>();
		this._goldBarTexture = Util.GetObjectExactMatch(base.gameObject, "GoldTexture").GetComponent<UITexture>();
		this._samsungVinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/coin_cent", this, new global::EB.Action<Texture2D>(this.OnCoinCent));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/gold_bars", this, new global::EB.Action<Texture2D>(this.OnGoldsBar));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/samsung_vinyl", this, new global::EB.Action<Texture2D>(this.OnSamsungVinyl));
		this.Reward();
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00093E70 File Offset: 0x00092070
	private void Reward()
	{
		if (!Profile.Instance.SamsungRewarded)
		{
			Hub.Instance.WalletManager.Credit(10, "samsung_reward");
			Profile.Instance.AddSoftCurrency(10000);
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-613453778));
			Profile.Instance.SamsungRewarded = true;
			Profile.Instance.Save();
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x00093EE8 File Offset: 0x000920E8
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x00093F0C File Offset: 0x0009210C
	private void OnBackClicked()
	{
		this.OnOk();
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x00093F14 File Offset: 0x00092114
	private void OnCoinCent(Texture2D texture)
	{
		if (texture != null)
		{
			this._coinCentTexture.mainTexture = texture;
			this._coinCentTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x00093F3C File Offset: 0x0009213C
	private void OnGoldsBar(Texture2D texture)
	{
		if (texture != null)
		{
			this._goldBarTexture.mainTexture = texture;
			this._goldBarTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x00093F64 File Offset: 0x00092164
	private void OnSamsungVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._samsungVinylTexture.mainTexture = texture;
			this._samsungVinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x00093F8C File Offset: 0x0009218C
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x00093F94 File Offset: 0x00092194
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/coin_cent");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/gold_bars");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/samsung_vinyl");
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x00093FD0 File Offset: 0x000921D0
	private bool IsGalaxyDevice()
	{
		string[] array = Tuning.Instance.SamsungGalaxyDeviceKeyName.Split(new char[] { '&' });
		foreach (string text in array)
		{
			if (SystemInfo.deviceModel.ToUpper().Contains(text.ToUpper()))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040015FB RID: 5627
	private const int SAMSUNG_VINYL_VISUAL_UPGRADE_HASH = -613453778;

	// Token: 0x040015FC RID: 5628
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x040015FD RID: 5629
	private UITexture _coinCentTexture;

	// Token: 0x040015FE RID: 5630
	private UITexture _goldBarTexture;

	// Token: 0x040015FF RID: 5631
	private UITexture _samsungVinylTexture;
}
