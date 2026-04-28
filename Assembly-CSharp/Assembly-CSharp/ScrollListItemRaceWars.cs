using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000328 RID: 808
public class ScrollListItemRaceWars : MonoBehaviour
{
	// Token: 0x06001849 RID: 6217 RVA: 0x000A5F7C File Offset: 0x000A417C
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._uiCallback = base.gameObject.GetComponent<UICallback>();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "eliteCarTexture"));
		this._frameTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "frameTexture"));
		this._carTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		this._bonusIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Bonus_Icon"));
		this._piLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "PI_Label"));
		this._dragIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drag_Icon"));
		this._driftIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drift_Icon"));
		this._dragContents = Util.FindComponent<UIDragPanelContents>(base.gameObject);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.transform.localScale = new Vector3(this.imageDimensions.x, this.imageDimensions.y, 1f);
		this._boxCollider.size = this.imageDimensions;
		this._frameTexturePath = "ui_misc/Racewars_car_frame";
		TexturePoolManager.Instance.LoadTexture(this._frameTexturePath, this, new global::EB.Action<Texture2D>(this.OnFrameTexureLoaded));
		this._eliteBadgeTexturePath = "ui_misc/Elite_badge";
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x000A610C File Offset: 0x000A430C
	private void Start()
	{
		this.parentScreen = ScreenManager.Instance.FindScreen("RaceWarsChallengePopupUI", true).gameObject.GetComponent<RaceWarsChallengePopupUI>();
		this.SetClickedCallback();
		if (this._piLabel != null)
		{
			this._piLabel.text = this._myPI.ToString();
		}
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x000A6168 File Offset: 0x000A4368
	public void ToggleIcons()
	{
		if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT && this._opponentInfo != null)
		{
			if (this._opponentInfo.doubleNOS)
			{
				NGUITools.SetActive(this._bonusIcon.gameObject, true);
			}
			if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRAG)
			{
				NGUITools.SetActive(this._dragIcon.gameObject, true);
			}
			else if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				NGUITools.SetActive(this._driftIcon.gameObject, true);
			}
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x0600184C RID: 6220 RVA: 0x000A61F4 File Offset: 0x000A43F4
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x000A622C File Offset: 0x000A442C
	public void SetParameters(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName)
	{
		this._myType = carType;
		this._userTexturePath = userTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		NGUITools.SetActive(this._eliteBadgeTexture.gameObject, false);
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x000A626C File Offset: 0x000A446C
	public void LoadTextures()
	{
		this._eliteTexturePath = "ui_elite_thumbnails/" + this._myCarRecord.recipe.Name;
		if (this._myCarRecord.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this._eliteTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteCarTextureLoaded));
			if (this._myCarRecord.recipe.IsCurrentlyElite())
			{
				NGUITools.SetActive(this._eliteBadgeTexture.gameObject, true);
				TexturePoolManager.Instance.LoadTexture(this._eliteBadgeTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTexureLoaded));
			}
		}
		else if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.MYCAR || this._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT)
		{
			TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x000A636C File Offset: 0x000A456C
	private void SetClickedCallback()
	{
		if (this._uiCallback != null)
		{
			this._uiCallback.Target = this.parentScreen;
			this._uiCallback.Method = "OnCarClicked";
		}
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x000A63AC File Offset: 0x000A45AC
	private void OnDrag(Vector2 delta)
	{
		this._dragging = true;
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x000A63B8 File Offset: 0x000A45B8
	private void OnPress(bool down)
	{
		if (!down && this._dragging)
		{
			this._dragging = false;
			this.parentScreen.SendMessage("OnDrag");
		}
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x000A63F0 File Offset: 0x000A45F0
	private void OnFrameTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._frameTexture.mainTexture = texture;
			this._frameTexture.MakePixelPerfect();
			this._loadedTextures.Add(this._frameTexturePath);
		}
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x000A6434 File Offset: 0x000A4634
	private void OnEliteCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._eliteTexturePath);
		}
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x000A648C File Offset: 0x000A468C
	private void OnEliteBadgeTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._loadedTextures.Add(this._eliteBadgeTexturePath);
		}
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000A64B8 File Offset: 0x000A46B8
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._userTexturePath);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x000A6528 File Offset: 0x000A4728
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._stockTexturePath);
		}
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x000A6580 File Offset: 0x000A4780
	private void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x040018FF RID: 6399
	private BoxCollider _boxCollider;

	// Token: 0x04001900 RID: 6400
	private UICallback _uiCallback;

	// Token: 0x04001901 RID: 6401
	private UITexture _carTexture;

	// Token: 0x04001902 RID: 6402
	private UITexture _difficultyIcon;

	// Token: 0x04001903 RID: 6403
	private UITexture _frameTexture;

	// Token: 0x04001904 RID: 6404
	private UITexture _eliteBadgeTexture;

	// Token: 0x04001905 RID: 6405
	private UILabel _piLabel;

	// Token: 0x04001906 RID: 6406
	private UIDragPanelContents _dragContents;

	// Token: 0x04001907 RID: 6407
	private UISprite _dragIcon;

	// Token: 0x04001908 RID: 6408
	private UISprite _driftIcon;

	// Token: 0x04001909 RID: 6409
	private UISprite _bonusIcon;

	// Token: 0x0400190A RID: 6410
	private Vector2 imageDimensions = new Vector2(256f, 128f);

	// Token: 0x0400190B RID: 6411
	private string _frameTexturePath;

	// Token: 0x0400190C RID: 6412
	private string _userTexturePath;

	// Token: 0x0400190D RID: 6413
	private string _stockTexturePath;

	// Token: 0x0400190E RID: 6414
	private string _eliteTexturePath;

	// Token: 0x0400190F RID: 6415
	private string _eliteBadgeTexturePath;

	// Token: 0x04001910 RID: 6416
	public int _myPI;

	// Token: 0x04001911 RID: 6417
	public int _myIndex;

	// Token: 0x04001912 RID: 6418
	public string _myName = string.Empty;

	// Token: 0x04001913 RID: 6419
	public CarManager.CarRecord _myCarRecord;

	// Token: 0x04001914 RID: 6420
	public RaceWarsManager.RaceWarsOpponent _opponentInfo;

	// Token: 0x04001915 RID: 6421
	public ScrollListItemRaceWars.ITEM_TYPE _myType;

	// Token: 0x04001916 RID: 6422
	private RaceWarsChallengePopupUI parentScreen;

	// Token: 0x04001917 RID: 6423
	private bool _dragging;

	// Token: 0x04001918 RID: 6424
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x02000329 RID: 809
	public enum ITEM_TYPE
	{
		// Token: 0x0400191A RID: 6426
		OPPONENT,
		// Token: 0x0400191B RID: 6427
		MYCAR
	}
}
