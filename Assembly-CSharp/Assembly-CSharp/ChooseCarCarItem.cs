using System;
using EB;
using UnityEngine;

// Token: 0x020002A1 RID: 673
public class ChooseCarCarItem : MonoBehaviour
{
	// Token: 0x0600133A RID: 4922 RVA: 0x0007A0AC File Offset: 0x000782AC
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this._checkTexture = Util.GetObjectExactMatch(base.gameObject, "CheckTexture").GetComponent<UITexture>();
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "LabelPI").GetComponent<UILabel>();
		this._maxPiLabel = Util.GetObjectExactMatch(base.gameObject, "LabelMaxPI").GetComponent<UILabel>();
		this._nameLabel = Util.GetObjectExactMatch(base.gameObject, "NameLabel").GetComponent<UILabel>();
		this._logoIcon = Util.GetObjectExactMatch(base.gameObject, "LogoIcon").GetComponent<UISprite>();
		this._selectionHolder = Util.GetObjectExactMatch(base.gameObject, "SelectionHolder");
		this.Deselect();
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x0007A178 File Offset: 0x00078378
	public void Init(CarDB.CarMetaData metaData, int saleIndex = -1)
	{
		this._carMetaData = metaData;
		this._saleIndex = saleIndex;
		this._piLabel.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(CarDB.GetRecipe(metaData)).ToString();
		this._maxPiLabel.text = "/" + CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(metaData).ToString();
		this._nameLabel.text = metaData.friendlyName;
		this._logoIcon.spriteName = metaData.logoSpriteName;
		this._logoIcon.MakePixelPerfect();
		this._logoIcon.transform.localScale *= 0.63f;
		TexturePoolManager.Instance.LoadTexture("ui_misc/checkmark", this, new global::EB.Action<Texture2D>(this.OnCheckmarkTextureLoaded));
		this.UpdateCarThumbnail(this._carMetaData);
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x0007A254 File Offset: 0x00078454
	public void Select()
	{
		this._selectionHolder.SetActive(true);
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x0007A264 File Offset: 0x00078464
	public void Deselect()
	{
		this._selectionHolder.SetActive(false);
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x0007A274 File Offset: 0x00078474
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x0007A2AC File Offset: 0x000784AC
	public void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x0007A2F0 File Offset: 0x000784F0
	public void OnCheckmarkTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load checkmark texture!", new object[0]);
			return;
		}
		this._checkTexture.mainTexture = texture;
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x0007A31C File Offset: 0x0007851C
	public void OnTextureFadeInComplete(UITweener tweener)
	{
		global::UnityEngine.Object.Destroy(tweener);
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x0007A324 File Offset: 0x00078524
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/checkmark");
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x0007A348 File Offset: 0x00078548
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06001344 RID: 4932 RVA: 0x0007A350 File Offset: 0x00078550
	public CarDB.CarMetaData CarMetaData
	{
		get
		{
			return this._carMetaData;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06001345 RID: 4933 RVA: 0x0007A358 File Offset: 0x00078558
	public int SaleIndex
	{
		get
		{
			return this._saleIndex;
		}
	}

	// Token: 0x04001322 RID: 4898
	private GameObject _selectionHolder;

	// Token: 0x04001323 RID: 4899
	private string _curTexturePath;

	// Token: 0x04001324 RID: 4900
	private UITexture _thumbnailTexture;

	// Token: 0x04001325 RID: 4901
	private UITexture _checkTexture;

	// Token: 0x04001326 RID: 4902
	private UISprite _logoIcon;

	// Token: 0x04001327 RID: 4903
	private UILabel _piLabel;

	// Token: 0x04001328 RID: 4904
	private UILabel _maxPiLabel;

	// Token: 0x04001329 RID: 4905
	private UILabel _nameLabel;

	// Token: 0x0400132A RID: 4906
	private CarDB.CarMetaData _carMetaData;

	// Token: 0x0400132B RID: 4907
	private int _saleIndex = -1;
}
