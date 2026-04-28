using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002C1 RID: 705
public class PrestigeUI : ConfirmationWithTexutreAndPriceUI
{
	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06001481 RID: 5249 RVA: 0x000858DC File Offset: 0x00083ADC
	// (set) Token: 0x06001482 RID: 5250 RVA: 0x000858E4 File Offset: 0x00083AE4
	public int FromClass
	{
		get
		{
			return this._fromClass;
		}
		set
		{
			this._fromClass = Mathf.Max(1, value);
			this._toClass = Mathf.Min(Tuning.Instance.TierColors.Length, value + 1);
			this._fromColor = Tuning.Instance.TierColors[this._fromClass - 1];
			this._toColor = Tuning.Instance.TierColors[this._toClass - 1];
		}
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x0008595C File Offset: 0x00083B5C
	protected override void OnAwake()
	{
		this._fromClassLabel = Util.GetObjectExactMatch(base.gameObject, "FromLevelLabel").GetComponent<UILabel>();
		this._toClassLabel = Util.GetObjectExactMatch(base.gameObject, "ToLevelLabel").GetComponent<UILabel>();
		this._eliteLicense = Util.GetObjectExactMatch(base.gameObject, "EliteLicense");
		this._eliteLicenseLabel = Util.GetObjectExactMatch(this._eliteLicense, "LicenseLabel").GetComponent<UILabel>();
		this._eliteLicenseTextureHolder = Util.GetObjectExactMatch(base.gameObject, "EliteTextureHolder");
		this._description = Util.GetObjectExactMatch(base.gameObject, "LabelDesc").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		this._gachaIconTexture = Util.GetObjectExactMatch(objectExactMatch, "Background").GetComponent<UITexture>();
		NGUITools.SetActive(this._eliteLicenseTextureHolder, false);
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._checkboxes.Add(engine_UPGRADE_CATEGORY, Util.GetObjectExactMatch(base.gameObject, "CheckBox_" + engine_UPGRADE_CATEGORY.ToString()).GetComponent<CheckboxWidget>());
		}
		this.InitEliteLicense();
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x00085AD0 File Offset: 0x00083CD0
	public void SetDescriptionLockedColor()
	{
		this._description.color = this.LockedTextColor;
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x00085AE4 File Offset: 0x00083CE4
	public void SetupCategoryCheckboxes(bool enable, CarDB.Recipe recipe, CarEngineUpgrade carEngineUpgrade)
	{
		NGUITools.SetActive(this._checkboxes[CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE].transform.parent.gameObject, enable);
		if (!enable)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] < carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1)
			{
				this._checkboxes[engine_UPGRADE_CATEGORY].UnCheck();
			}
			else
			{
				this._checkboxes[engine_UPGRADE_CATEGORY].Check();
			}
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x00085BBC File Offset: 0x00083DBC
	public void SetupLevelLabels()
	{
		Util.GetObjectExactMatch(this._fromClassLabel.transform.parent.gameObject, "bg").GetComponent<UISlicedSprite>().color = new Color(this._fromColor.r, this._fromColor.g, this._fromColor.b, 0.32f);
		Util.GetObjectExactMatch(this._toClassLabel.transform.parent.gameObject, "bg").GetComponent<UISlicedSprite>().color = new Color(this._toColor.r, this._toColor.g, this._toColor.b, 1f);
		this._fromClassLabel.text = this._fromClass.ToString();
		this._toClassLabel.text = this._toClass.ToString();
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x00085CA0 File Offset: 0x00083EA0
	public void SetupDescriptions(bool enable, string carName, string descA, string descB, string descC, string descD, string descE)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelCarName", carName);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescA", descA);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescB", descB);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescC", descC);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescD", descD);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescE", descE);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Descriptions"), enable);
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x00085D30 File Offset: 0x00083F30
	public void SetupEliteLicense(int curLicense, int promotionTier)
	{
		NGUITools.SetActive(this._eliteLicense, true);
		this._licenseTexture = Util.GetObjectExactMatch(base.gameObject, "LicenseTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_misc/Promote_license", this, new global::EB.Action<Texture2D>(this.OnLicenseTextureLoaded));
		for (int i = 1; i <= Profile.Instance.Recipe.RequiredEliteLicenses; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._eliteLicense, "Progress" + i);
			NGUITools.SetActive(objectExactMatch, true);
		}
		for (int i = 0; i < curLicense; i++)
		{
			this.ToggleLicenseComplete(i + 1, true);
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._checkboxes[engine_UPGRADE_CATEGORY].OverrideCheckedLabelColor = Color.white;
		}
		if (curLicense >= Profile.Instance.Recipe.RequiredEliteLicenses)
		{
			base.StartCoroutine("AnimateGlows");
		}
		this._eliteLicenseLabel.text = "ID_UI_RACEWARS_PROMO_LICENSE";
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x00085E90 File Offset: 0x00084090
	public void OverrideMainTexture()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TextureHolder"), false);
		NGUITools.SetActive(this._eliteLicenseTextureHolder, true);
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		string text = "ui_gacha/gacha_garage_icon";
		NGUITools.SetActive(objectExactMatch, true);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGachaTextureLoaded));
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch);
		uibuttonTextureOnClick.onButtonClick += this.OnGachaClicked;
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "MidBar");
		UISprite component = Util.GetObjectExactMatch(objectExactMatch2, "PI_Icon").GetComponent<UISprite>();
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch2, "PI_Label").GetComponent<UILabel>();
		UISprite component3 = Util.GetObjectExactMatch(objectExactMatch2, "bg").GetComponent<UISprite>();
		UILabel component4 = Util.GetObjectExactMatch(objectExactMatch2, "FromLevelLabel").GetComponent<UILabel>();
		this._eliteIconTexture = Util.GetObjectExactMatch(objectExactMatch2, "EliteIcon").GetComponent<UITexture>();
		component3.color = this._fromColor;
		component4.text = this._fromClass.ToString();
		this.recipe = Profile.Instance.Recipe;
		component.color = this._fromColor;
		component2.text = CarStatsDisplayHelper.Instance.GetPI(Profile.Instance.QuarterMileTime, (float)this.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)this.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES)).ToString();
		TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "BottomLabel");
		Util.GetObjectExactMatch(objectExactMatch3, "CarNameLabel").GetComponent<UILabel>().text = carMetaData.friendlyName;
		TexturePoolManager.Instance.LoadTexture(this.EliteThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x0008607C File Offset: 0x0008427C
	private void OnCarTextureLoaded(Texture2D t)
	{
		if (t != null)
		{
			Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "CarTexture").GetComponent<UITexture>().mainTexture = t;
			this._textures.Add(t.name);
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x000860C4 File Offset: 0x000842C4
	private void OnGachaTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaIconTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x000860F0 File Offset: 0x000842F0
	private void OnEliteIconLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteIconTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite icon texture", new object[0]);
		}
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x0008613C File Offset: 0x0008433C
	private void OnLicenseTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._licenseTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite license texutre", new object[0]);
		}
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x00086188 File Offset: 0x00084388
	private void OnGachaClicked(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
		ScreenManager.Instance.OpenScreen("GachaUI", false);
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x000861B8 File Offset: 0x000843B8
	private void InitEliteLicense()
	{
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			this.ToggleLicenseComplete(i + 1, false);
		}
		NGUITools.SetActive(this._eliteLicense, false);
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x000861F0 File Offset: 0x000843F0
	private void ToggleLicenseComplete(int licenseIndex, bool complete)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LicenseProgress");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "Progress" + licenseIndex);
		if (objectExactMatch2 != null)
		{
			if (complete)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BG"), false);
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BlueBar"), true);
			}
			else
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BG"), true);
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BlueBar"), false);
			}
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x00086280 File Offset: 0x00084480
	private IEnumerator AnimateGlows()
	{
		float showRate = 0.1f;
		float hideRate = 0.1f;
		float duration = 0.6f;
		float timer = 0f;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Glows"), true);
		GameObject topGlow = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
		GameObject bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
		Color finalColor = topGlow.GetComponent<UISprite>().color;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Glows"), true);
		topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		if (topGlow != null)
		{
			AnimatePosition.Do(topGlow, EZAnimation.ANIM_MODE.By, new Vector3(-350f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		if (bottomGlow != null)
		{
			AnimatePosition.Do(bottomGlow, EZAnimation.ANIM_MODE.By, new Vector3(350f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		while (topGlow.GetComponent<UISprite>().color.a < 1f)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float newAlpha = topGlow.GetComponent<UISprite>().color.a + showRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSeconds(duration - (timer + 0.1f));
		while (topGlow.GetComponent<UISprite>().color.a > 0f)
		{
			float newAlpha2 = topGlow.GetComponent<UISprite>().color.a - hideRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06001492 RID: 5266 RVA: 0x0008629C File Offset: 0x0008449C
	private string StockThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this.recipe.Name;
		}
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x06001493 RID: 5267 RVA: 0x000862B4 File Offset: 0x000844B4
	private string EliteThumbnailTexturePath
	{
		get
		{
			return "ui_elite_thumbnails/" + this.recipe.Name;
		}
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x000862CC File Offset: 0x000844CC
	private new void OnDestroy()
	{
		this.UnloadTextures();
		CarStatsDisplayHelper.Instance.Init();
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x000862E0 File Offset: 0x000844E0
	private void UnloadTextures()
	{
		foreach (string text in this._textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		this._textures.Clear();
	}

	// Token: 0x0400145F RID: 5215
	public Color LockedTextColor;

	// Token: 0x04001460 RID: 5216
	private UILabel _fromClassLabel;

	// Token: 0x04001461 RID: 5217
	private UILabel _toClassLabel;

	// Token: 0x04001462 RID: 5218
	private UILabel _eliteLicenseLabel;

	// Token: 0x04001463 RID: 5219
	private UILabel _description;

	// Token: 0x04001464 RID: 5220
	private UITexture _gachaIconTexture;

	// Token: 0x04001465 RID: 5221
	private UITexture _eliteIconTexture;

	// Token: 0x04001466 RID: 5222
	private UITexture _licenseTexture;

	// Token: 0x04001467 RID: 5223
	private GameObject _eliteLicense;

	// Token: 0x04001468 RID: 5224
	private GameObject _eliteLicenseTextureHolder;

	// Token: 0x04001469 RID: 5225
	private Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CheckboxWidget> _checkboxes = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CheckboxWidget>();

	// Token: 0x0400146A RID: 5226
	private List<string> _textures = new List<string>();

	// Token: 0x0400146B RID: 5227
	private int _fromClass;

	// Token: 0x0400146C RID: 5228
	private Color _fromColor;

	// Token: 0x0400146D RID: 5229
	private int _toClass;

	// Token: 0x0400146E RID: 5230
	private Color _toColor;

	// Token: 0x0400146F RID: 5231
	private CarDB.Recipe recipe;
}
