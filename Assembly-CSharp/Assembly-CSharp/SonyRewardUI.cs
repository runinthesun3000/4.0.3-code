using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002DF RID: 735
public class SonyRewardUI : MonoBehaviour
{
	// Token: 0x060015DA RID: 5594 RVA: 0x0009480C File Offset: 0x00092A0C
	private void Start()
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>();
		if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SonyDeviceKeyName.ToUpper()))
		{
			component.text = "ID_UI_SONY_REWARD";
			UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "GoldLabel").GetComponent<UILabel>();
			UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "SonyLabel").GetComponent<UILabel>();
			UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "SoftCurrencyLabel").GetComponent<UILabel>();
			component2.text = Localizer.FormatNumber(10f, true);
			component4.text = Localizer.FormatNumber(10000f, true);
			component3.text = "ID_UI_SONY_VINYL";
			this._coinCentTexture = Util.GetObjectExactMatch(base.gameObject, "CoinTexture").GetComponent<UITexture>();
			this._goldBarTexture = Util.GetObjectExactMatch(base.gameObject, "GoldTexture").GetComponent<UITexture>();
			this._sonyVinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
			TexturePoolManager.Instance.LoadTexture("ui_samsungreward/coin_cent", this, new global::EB.Action<Texture2D>(this.OnCoinCent));
			TexturePoolManager.Instance.LoadTexture("ui_samsungreward/gold_bars", this, new global::EB.Action<Texture2D>(this.OnGoldsBar));
			TexturePoolManager.Instance.LoadTexture("ui_sonyreward/sony_vinyl", this, new global::EB.Action<Texture2D>(this.OnSonyVinyl));
			this.Reward();
			return;
		}
		global::EB.Debug.LogWarning("SONY reward screen is displayed on a non-sony device", new object[0]);
		this.OnOk();
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00094994 File Offset: 0x00092B94
	private void Reward()
	{
		if (!Profile.Instance.SonyRewarded)
		{
			Hub.Instance.WalletManager.Credit(10, "sony_reward");
			Profile.Instance.AddSoftCurrency(10000);
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-35668094));
			Profile.Instance.SamsungRewarded = true;
			Profile.Instance.Save();
		}
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00094A0C File Offset: 0x00092C0C
	private void OnOk()
	{
		global::EB.Debug.LogError("On OK!", new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00094A50 File Offset: 0x00092C50
	private void OnBackClicked()
	{
		this.OnOk();
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00094A58 File Offset: 0x00092C58
	private void OnCoinCent(Texture2D texture)
	{
		if (texture != null)
		{
			this._coinCentTexture.mainTexture = texture;
			this._coinCentTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00094A80 File Offset: 0x00092C80
	private void OnGoldsBar(Texture2D texture)
	{
		if (texture != null)
		{
			this._goldBarTexture.mainTexture = texture;
			this._goldBarTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00094AA8 File Offset: 0x00092CA8
	private void OnSonyVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._sonyVinylTexture.mainTexture = texture;
			this._sonyVinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x00094AD0 File Offset: 0x00092CD0
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x00094AD8 File Offset: 0x00092CD8
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/coin_cent");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/gold_bars");
		TexturePoolManager.Instance.ReleaseTexture("ui_sonyreward/sony_vinyl");
	}

	// Token: 0x04001611 RID: 5649
	private const int SONY_VINYL_VISUAL_UPGRADE_HASH = -35668094;

	// Token: 0x04001612 RID: 5650
	private UITexture _coinCentTexture;

	// Token: 0x04001613 RID: 5651
	private UITexture _goldBarTexture;

	// Token: 0x04001614 RID: 5652
	private UITexture _sonyVinylTexture;
}
