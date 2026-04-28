using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class GachaInfoUI : PopupScript
{
	// Token: 0x060010F3 RID: 4339 RVA: 0x00067020 File Offset: 0x00065220
	private void Start()
	{
		this._visUpgradeIcons = Util.GetObjects(base.gameObject, "VisUpgrade");
		this._perfUpgradeIcons = Util.GetObjects(base.gameObject, "PerfUpgrade");
		this._tokens3Icon = Util.GetObjectExactMatch(base.gameObject, "Token3").GetComponent<UITexture>();
		this._tokens4Icon = Util.GetObjectExactMatch(base.gameObject, "Token4").GetComponent<UITexture>();
		this._coins3Icon = Util.GetObjectExactMatch(base.gameObject, "Coin3").GetComponent<UITexture>();
		this._coins4Icon = Util.GetObjectExactMatch(base.gameObject, "Coin4").GetComponent<UITexture>();
		this._gachaBox1Icon = Util.GetObjectExactMatch(base.gameObject, "Box1").GetComponent<UITexture>();
		this._gachaBox2Icon = Util.GetObjectExactMatch(base.gameObject, "Box2").GetComponent<UITexture>();
		this._gachaBox3Icon = Util.GetObjectExactMatch(base.gameObject, "Box3").GetComponent<UITexture>();
		this._gachaBox4Icon = Util.GetObjectExactMatch(base.gameObject, "Box4").GetComponent<UITexture>();
		this.LoadTextures();
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x00067138 File Offset: 0x00065338
	private void LoadTextures()
	{
		string text = "ui_gacha/Gacha_Icons_Perf";
		string text2 = "ui_gacha/Gacha_Icons_Visual";
		string text3 = "ui_gacha/tokens_3";
		string text4 = "ui_gacha/tokens_4";
		string text5 = "ui_gacha/coins_3";
		string text6 = "ui_gacha/coins_4";
		string text7 = "ui_gacha/Gacha_Box_0";
		string text8 = "ui_gacha/Gacha_Box_1";
		string text9 = "ui_gacha/Gacha_Box_2";
		string text10 = "ui_gacha/Gacha_Box_3";
		this.gachaInfoTextures.Add(text);
		this.gachaInfoTextures.Add(text2);
		this.gachaInfoTextures.Add(text3);
		this.gachaInfoTextures.Add(text4);
		this.gachaInfoTextures.Add(text5);
		this.gachaInfoTextures.Add(text6);
		this.gachaInfoTextures.Add(text7);
		this.gachaInfoTextures.Add(text8);
		this.gachaInfoTextures.Add(text9);
		this.gachaInfoTextures.Add(text10);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnPerfUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnVisUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnTokens3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnTokens4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnCoins3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnCoins4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnGachaBox1TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnGachaBox2TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text9, this, new global::EB.Action<Texture2D>(this.OnGachaBox3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text10, this, new global::EB.Action<Texture2D>(this.OnGachaBox4TextureLoaded));
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x000672FC File Offset: 0x000654FC
	private void OnPerfUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._perfUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x00067340 File Offset: 0x00065540
	private void OnVisUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._visUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x00067384 File Offset: 0x00065584
	private void OnTokens3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens3Icon.mainTexture = texture;
			this._tokens3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x000673B4 File Offset: 0x000655B4
	private void OnTokens4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens4Icon.mainTexture = texture;
			this._tokens4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x000673E4 File Offset: 0x000655E4
	private void OnCoins3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins3Icon.mainTexture = texture;
			this._coins3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x00067414 File Offset: 0x00065614
	private void OnCoins4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins4Icon.mainTexture = texture;
			this._coins4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00067444 File Offset: 0x00065644
	private void OnGachaBox1TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox1Icon.mainTexture = texture;
		}
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x00067460 File Offset: 0x00065660
	private void OnGachaBox2TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox2Icon.mainTexture = texture;
		}
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0006747C File Offset: 0x0006567C
	private void OnGachaBox3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox3Icon.mainTexture = texture;
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x00067498 File Offset: 0x00065698
	private void OnGachaBox4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox4Icon.mainTexture = texture;
		}
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x000674B4 File Offset: 0x000656B4
	private void OnOKClicked()
	{
		this.ReleaseTextures();
		base.OnClose();
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x000674C4 File Offset: 0x000656C4
	private void ReleaseTextures()
	{
		foreach (string text in this.gachaInfoTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x040010F8 RID: 4344
	private GameObject[] _perfUpgradeIcons = new GameObject[5];

	// Token: 0x040010F9 RID: 4345
	private GameObject[] _visUpgradeIcons = new GameObject[5];

	// Token: 0x040010FA RID: 4346
	private UITexture _tokens3Icon;

	// Token: 0x040010FB RID: 4347
	private UITexture _tokens4Icon;

	// Token: 0x040010FC RID: 4348
	private UITexture _coins3Icon;

	// Token: 0x040010FD RID: 4349
	private UITexture _coins4Icon;

	// Token: 0x040010FE RID: 4350
	private UITexture _gachaBox1Icon;

	// Token: 0x040010FF RID: 4351
	private UITexture _gachaBox2Icon;

	// Token: 0x04001100 RID: 4352
	private UITexture _gachaBox3Icon;

	// Token: 0x04001101 RID: 4353
	private UITexture _gachaBox4Icon;

	// Token: 0x04001102 RID: 4354
	private List<string> gachaInfoTextures = new List<string>();
}
