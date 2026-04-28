using System;
using EB;
using UnityEngine;

// Token: 0x020002DC RID: 732
public class LanguageItem : MonoBehaviour
{
	// Token: 0x060015C0 RID: 5568 RVA: 0x00094038 File Offset: 0x00092238
	private void Awake()
	{
		this._background = Util.GetObjectExactMatch(base.gameObject, "Background").GetComponent<UISlicedSprite>();
		this._background_dropShadow = Util.GetObjectExactMatch(base.gameObject, "BG_Dropshadow").GetComponent<UISlicedSprite>();
		this._iconTexture = Util.GetObjectExactMatch(base.gameObject, "Icon").GetComponent<UITexture>();
		this._curLanCheckMark = Util.GetObjectExactMatch(base.gameObject, "CurLanCheckMark");
		NGUITools.SetActive(this._curLanCheckMark, false);
		if (this._language == Language.English)
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_US", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_UK", this, new global::EB.Action<Texture2D>(this.OnSecondaryTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/" + this._language, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x00094130 File Offset: 0x00092330
	public void Select()
	{
		this.OnClicked();
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x00094138 File Offset: 0x00092338
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x00094180 File Offset: 0x00092380
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "Icon2").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
			component.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x000941D0 File Offset: 0x000923D0
	private void OnClicked()
	{
		base.transform.parent.BroadcastMessage("OnLanguageItemClicked", this._language);
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x00094200 File Offset: 0x00092400
	private void OnLanguageItemClicked(Language language)
	{
		if (this._language == language)
		{
			this._background.color = new Color(1f, 1f, 1f, 0.15f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, true);
			NGUITools.SetActive(this._curLanCheckMark, true);
		}
		else
		{
			this._background.color = new Color(1f, 1f, 1f, 1f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, false);
			NGUITools.SetActive(this._curLanCheckMark, false);
		}
	}

	// Token: 0x04001600 RID: 5632
	public Language _language;

	// Token: 0x04001601 RID: 5633
	private UISlicedSprite _background;

	// Token: 0x04001602 RID: 5634
	private UISlicedSprite _background_dropShadow;

	// Token: 0x04001603 RID: 5635
	private UITexture _iconTexture;

	// Token: 0x04001604 RID: 5636
	private GameObject _curLanCheckMark;
}
