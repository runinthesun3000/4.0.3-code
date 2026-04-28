using System;
using EB;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class ScrollListItemOnline : MonoBehaviour
{
	// Token: 0x06001832 RID: 6194 RVA: 0x000A57B4 File Offset: 0x000A39B4
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._separatorGameObj = Util.GetObjectExactMatch(base.gameObject, "Separator");
		this._wonLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconWon"));
		this._lostLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconLost"));
		this._softCurLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconCurrency"));
		this._respectLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconRespect"));
		this._iconTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06001833 RID: 6195 RVA: 0x000A5890 File Offset: 0x000A3A90
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x000A58C8 File Offset: 0x000A3AC8
	public void ToggleSeparator(bool enable)
	{
		NGUITools.SetActive(this._separatorGameObj, enable);
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x000A58D8 File Offset: 0x000A3AD8
	public void SetParameters(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName)
	{
		this._wonLabel.text = string.Format("{0:0}", won);
		this._lostLabel.text = string.Format("{0:0}", lost);
		this._softCurLabel.text = string.Format("{0:0}", currencyReward);
		this._respectLabel.text = string.Format("{0:0}", respect);
		this._userTexturePath = userTexturePath;
		this._userOldTexturePath = userOldTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x000A5994 File Offset: 0x000A3B94
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._userOldTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x000A59F4 File Offset: 0x000A3BF4
	private void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x000A5A54 File Offset: 0x000A3C54
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x000A5A9C File Offset: 0x000A3C9C
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._userTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._userOldTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._stockTexturePath);
	}

	// Token: 0x040018E1 RID: 6369
	private UILabel _wonLabel;

	// Token: 0x040018E2 RID: 6370
	private UILabel _lostLabel;

	// Token: 0x040018E3 RID: 6371
	private UILabel _softCurLabel;

	// Token: 0x040018E4 RID: 6372
	private UILabel _respectLabel;

	// Token: 0x040018E5 RID: 6373
	private GameObject _separatorGameObj;

	// Token: 0x040018E6 RID: 6374
	private UITexture _iconTexture;

	// Token: 0x040018E7 RID: 6375
	private BoxCollider _boxCollider;

	// Token: 0x040018E8 RID: 6376
	private string _userTexturePath;

	// Token: 0x040018E9 RID: 6377
	private string _userOldTexturePath;

	// Token: 0x040018EA RID: 6378
	private string _stockTexturePath;
}
