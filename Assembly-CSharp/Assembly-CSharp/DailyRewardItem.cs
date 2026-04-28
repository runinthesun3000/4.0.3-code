using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000307 RID: 775
public class DailyRewardItem : MonoBehaviour
{
	// Token: 0x170002CA RID: 714
	// (get) Token: 0x0600177F RID: 6015 RVA: 0x000A1A34 File Offset: 0x0009FC34
	// (set) Token: 0x06001780 RID: 6016 RVA: 0x000A1A3C File Offset: 0x0009FC3C
	public DailyRewardManager.LoginReward RewardData { get; private set; }

	// Token: 0x06001781 RID: 6017 RVA: 0x000A1A48 File Offset: 0x0009FC48
	private void Awake()
	{
		this._loadedTextures = new List<string>();
		this._dayLabel = Util.GetObjectExactMatch(base.gameObject, "DaysLabel").GetComponent<UILabel>();
		this._quantity = Util.GetObjectExactMatch(base.gameObject, "RewardQtyLabel").GetComponent<UILabel>();
		this._prizeTexture = Util.GetObjectExactMatch(base.gameObject, "RewardTexture").GetComponent<UITexture>();
		this._prizeSprite = Util.GetObjectExactMatch(base.gameObject, "RewardSprite").GetComponent<UISprite>();
		this._bgGlow = Util.GetObjectExactMatch(base.gameObject, "BGGlow").GetComponent<UISprite>();
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border").GetComponent<UISprite>();
		this._collectableGlow = Util.GetObjectExactMatch(base.gameObject, "CollectableGlow").GetComponent<UISprite>();
		this._collectedLabel = Util.GetObjectExactMatch(base.gameObject, "CollectedLabel");
		this._completeFlag = Util.GetObjectExactMatch(base.gameObject, "CompleteFlag");
		this._piPanel = Util.GetObjectExactMatch(base.gameObject, "PI");
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "PI_Label").GetComponent<UILabel>();
		this._piIcon = Util.GetObjectExactMatch(base.gameObject, "PI_Icon").GetComponent<UISprite>();
		this._piBG = Util.GetObjectExactMatch(base.gameObject, "PI_BG").GetComponent<UISprite>();
		NGUITools.SetActive(this._collectableGlow.gameObject, false);
		NGUITools.SetActive(this._collectedLabel, false);
		NGUITools.SetActive(this._completeFlag, false);
		NGUITools.SetActive(this._prizeTexture.gameObject, false);
		NGUITools.SetActive(this._prizeSprite.gameObject, false);
		NGUITools.SetActive(this._piPanel, false);
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x000A1C08 File Offset: 0x0009FE08
	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._loadedTextureName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._loadedTextureName);
		}
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x000A1C38 File Offset: 0x0009FE38
	public void SetAsCollected()
	{
		NGUITools.SetActive(this._collectedLabel, true);
		NGUITools.SetActive(this._completeFlag, true);
		this._border.color = Color.white;
		this._dayLabel.color = Color.white;
		this.SetAsInactive(90f);
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x000A1C88 File Offset: 0x0009FE88
	public void AnimateToCenter()
	{
		NGUITools.SetActive(this._dayLabel.gameObject, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Container");
		TweenPosition component = base.gameObject.GetComponent<TweenPosition>();
		TweenPosition component2 = Util.GetObjectExactMatch(base.gameObject, "Container").GetComponent<TweenPosition>();
		Vector3 vector = new Vector3(0f - base.gameObject.transform.parent.transform.localPosition.x, 60f, -250f);
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, base.gameObject.transform.localPosition.y, -250f);
		component.from = base.gameObject.transform.localPosition;
		component.to = new Vector3(vector.x, base.gameObject.transform.localPosition.y, base.gameObject.transform.localPosition.z);
		component.enabled = true;
		component2.from = objectExactMatch.transform.localPosition;
		component2.to = new Vector3(objectExactMatch.transform.localPosition.x, vector.y, objectExactMatch.transform.localPosition.z);
		component2.enabled = true;
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x000A1E14 File Offset: 0x000A0014
	public void SetupItem(DailyRewardManager.LoginReward rewardData, int itemAlphaValue)
	{
		this.RewardData = rewardData;
		this._dayLabel.text = Localizer.Format("ID_UI_DAILY_REWARD_DAY", new object[] { rewardData.Day + DailyRewardManager.Instance.LoginOffset });
		this._quantity.text = Localizer.FormatNumber((float)rewardData.RewardItem.Quantity, true);
		this._alphaValue = (float)itemAlphaValue;
		if (rewardData.State == DailyRewardManager.RewardState.COLLECTABLE)
		{
			this._border.color = this.CollectColor;
			this._dayLabel.color = this.CollectColor;
			if (rewardData.RewardItem.Type != "car")
			{
				NGUITools.SetActive(this._collectableGlow.gameObject, true);
			}
		}
		if (rewardData.State == DailyRewardManager.RewardState.COLLECTED)
		{
			NGUITools.SetActive(this._collectedLabel, true);
			NGUITools.SetActive(this._completeFlag, true);
		}
		if (rewardData.RewardItem.Type == "car")
		{
			this.SetCarMode();
		}
		else
		{
			string rewardTextureName = rewardData.RewardTextureName;
			if (!string.IsNullOrEmpty(rewardTextureName))
			{
				this._loadedTextureName = rewardTextureName;
				TexturePoolManager.Instance.LoadTexture(this._loadedTextureName, this, new global::EB.Action<Texture2D>(this.OnPrizeTextureLoaded));
			}
			this._bgGlow.color = rewardData.RewardBackgroundColour;
			this._quantity.color = rewardData.RewardQuantityColour;
			NGUITools.SetActive(this._prizeTexture.gameObject, true);
		}
		if (rewardData.State == DailyRewardManager.RewardState.LOCKED || rewardData.State == DailyRewardManager.RewardState.COLLECTED)
		{
			this.SetAsInactive(-1f);
		}
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x000A1FB0 File Offset: 0x000A01B0
	private void SetCarMode()
	{
		if (string.IsNullOrEmpty(DailyRewardManager.Instance.ChasePrizeName))
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "bg");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "PI_Label");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "PI_Icon");
		UIAnchor component = this._completeFlag.GetComponent<UIAnchor>();
		NGUITools.SetActive(objectExactMatch, false);
		NGUITools.SetActive(this._bgGlow.gameObject, false);
		NGUITools.SetActive(this._quantity.gameObject, false);
		NGUITools.SetActive(this._prizeSprite.gameObject, false);
		NGUITools.SetActive(this._prizeTexture.gameObject, true);
		NGUITools.SetActive(this._piPanel, true);
		component.relativeOffset.x = 0.074f;
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData("car_attribute_" + this.RewardData.RewardItem.Data);
		string text = "ui_thumbnails/" + carMetaData.name;
		CarDB.Recipe recipe = CarDB.GetRecipe(carMetaData);
		objectExactMatch2.GetComponent<UILabel>().text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe).ToString();
		objectExactMatch3.GetComponent<UISprite>().color = Tuning.Instance.TierColors[carMetaData.carClass];
		objectExactMatch2.GetComponent<UILabel>().color = Tuning.Instance.TierColors[carMetaData.carClass];
		UIGrid component2 = base.gameObject.transform.parent.GetComponent<UIGrid>();
		if (component2 != null)
		{
			float cellWidth = base.gameObject.transform.parent.GetComponent<UIGrid>().cellWidth;
		}
		TexturePoolManager.Instance.LoadTexture(text, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
		{
			if (t != null)
			{
				this._prizeTexture.mainTexture = t;
				this._prizeTexture.gameObject.transform.localScale = new Vector3(332f, 166f, 1f);
				this._prizeTexture.gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			}
		}));
		this._border.transform.localScale = this._carPrizeBorderSize;
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x000A2198 File Offset: 0x000A0398
	private void SetAsInactive(float overrideAlpha = -1f)
	{
		if (overrideAlpha > -1f)
		{
			this._alphaValue = overrideAlpha;
		}
		this._dayLabel.color = new Color(this._dayLabel.color.r, this._dayLabel.color.g, this._dayLabel.color.b, this._alphaValue / 255f);
		this._border.color = new Color(this._border.color.r, this._border.color.g, this._border.color.b, this._alphaValue / 255f);
		this._prizeTexture.color = new Color(this._prizeTexture.color.r, this._prizeTexture.color.g, this._prizeTexture.color.b, this._alphaValue / 255f);
		this._prizeSprite.color = new Color(this._prizeSprite.color.r, this._prizeSprite.color.g, this._prizeSprite.color.b, this._alphaValue / 255f);
		this._bgGlow.color = new Color(this._bgGlow.color.r, this._bgGlow.color.g, this._bgGlow.color.b, this._alphaValue / 255f);
		this._quantity.color = new Color(this._quantity.color.r, this._quantity.color.g, this._quantity.color.b, this._alphaValue / 255f);
		this._piBG.color = new Color(this._piBG.color.r, this._piBG.color.g, this._piBG.color.b, this._alphaValue / 255f);
		this._piIcon.color = new Color(this._piIcon.color.r, this._piIcon.color.g, this._piIcon.color.b, this._alphaValue / 255f);
		this._piLabel.color = new Color(this._piLabel.color.r, this._piLabel.color.g, this._piLabel.color.b, this._alphaValue / 255f);
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x000A24CC File Offset: 0x000A06CC
	private void OnPrizeTextureLoaded(Texture2D t)
	{
		if (t != null)
		{
			this._prizeTexture.mainTexture = t;
		}
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x000A24E8 File Offset: 0x000A06E8
	private void OnShowInfo()
	{
		if (this.OnClickForInfo != null)
		{
			this.OnClickForInfo(this.RewardData);
		}
	}

	// Token: 0x04001805 RID: 6149
	public Color CollectColor;

	// Token: 0x04001806 RID: 6150
	public global::EB.Action<DailyRewardManager.LoginReward> OnClickForInfo;

	// Token: 0x04001807 RID: 6151
	private GameObject _collectedLabel;

	// Token: 0x04001808 RID: 6152
	private GameObject _completeFlag;

	// Token: 0x04001809 RID: 6153
	private GameObject _piPanel;

	// Token: 0x0400180A RID: 6154
	private UILabel _dayLabel;

	// Token: 0x0400180B RID: 6155
	private UILabel _quantity;

	// Token: 0x0400180C RID: 6156
	private UILabel _piLabel;

	// Token: 0x0400180D RID: 6157
	private UISprite _piIcon;

	// Token: 0x0400180E RID: 6158
	private UISprite _piBG;

	// Token: 0x0400180F RID: 6159
	private UITexture _prizeTexture;

	// Token: 0x04001810 RID: 6160
	private UISprite _bgGlow;

	// Token: 0x04001811 RID: 6161
	private UISprite _border;

	// Token: 0x04001812 RID: 6162
	private UISprite _collectableGlow;

	// Token: 0x04001813 RID: 6163
	private UISprite _prizeSprite;

	// Token: 0x04001814 RID: 6164
	private List<string> _loadedTextures;

	// Token: 0x04001815 RID: 6165
	private string _loadedTextureName = string.Empty;

	// Token: 0x04001816 RID: 6166
	private float _alphaValue;

	// Token: 0x04001817 RID: 6167
	private Vector3 _prizeBorderSize = new Vector3(176f, 176f, 1f);

	// Token: 0x04001818 RID: 6168
	private Vector3 _carPrizeBorderSize = new Vector3(342f, 176f, 1f);
}
