using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002C8 RID: 712
public class RaceWarsInfoTab : MonoBehaviour
{
	// Token: 0x060014E1 RID: 5345 RVA: 0x00088DC4 File Offset: 0x00086FC4
	private void Awake()
	{
		this._rewardInfoHolder = Util.GetObjectExactMatch(this._body, "RewardHolder");
		this._rankInfoHolder = Util.GetObjectExactMatch(this._body, "RankInfoHolder");
		this._pointInfoHolder = Util.GetObjectExactMatch(this._body, "NextPrizeHolder");
		this._positionExpand = Util.FindComponent<TweenPosition>(this._expandButton);
		this._scaleBG = Util.FindComponent<TweenScale>(Util.GetObjectExactMatch(this._body, "BG"));
		this._alphaReward = Util.FindComponent<TweenAlpha>(this._rewardInfoHolder);
		this._alphaRank = Util.FindComponent<TweenAlpha>(this._rankInfoHolder);
		this._alphaPoint = Util.FindComponent<TweenAlpha>(this._pointInfoHolder);
		this._nextPointMStone = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Points"));
		this._nextRewardTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "NextReward_Texture"));
		this._nextRewardSprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "NextReward_Sprite"));
		this._rewardAmount = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Amount"));
		this._rankValue = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_RankValue"));
		if (Profile.Instance.Language == Language.French || Profile.Instance.Language == Language.Italian || Profile.Instance.Language == Language.Spanish || Profile.Instance.Language == Language.Portuguese || Profile.Instance.Language == Language.Russian)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Title"));
			uilabel.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_NextPrizeIn"));
			uilabel2.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_NextPrize"));
			uilabel3.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel4 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Rank"));
			uilabel4.transform.localScale = this._smallerLabelScaleForLoc;
		}
		this._scaleBG.transform.localScale = new Vector3(this._scaleBG.transform.localScale.x, 1f);
		this._rankInfoHolder.GetComponent<UIPanel>().alpha = 0f;
		this._pointInfoHolder.GetComponent<UIPanel>().alpha = 0f;
		this._rewardInfoHolder.GetComponent<UIPanel>().alpha = 0f;
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00089058 File Offset: 0x00087258
	private void Start()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		int num = this._playerInfo.nextPtsMStone - this._playerInfo.eventPoints;
		if (num > 0)
		{
			this._nextPointMStone.text = num.ToString();
		}
		else
		{
			this._nextPointMStone.text = "--";
		}
		if (this._playerInfo.nextPtsRewards != null && this._playerInfo.nextPtsRewards.Count > 0)
		{
			this.SetReward(this._playerInfo.nextPtsRewards[0]);
		}
		else
		{
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._rewardAmount.gameObject, false);
		}
		if (this._playerInfo.rank <= 0)
		{
			this._rankValue.text = "--";
		}
		else
		{
			this._rankValue.text = this._playerInfo.rank.ToString();
		}
		UIAnchor component = base.gameObject.GetComponent<UIAnchor>();
		if (component != null)
		{
			component.relativeOffset.y = ((!CheckForSale.SaleOn()) ? (-0.16f) : (-0.2f));
		}
		UISlicedSprite component2 = this._expandButton.GetComponent<UISlicedSprite>();
		if (component2 != null)
		{
			component2.color = Color.white;
		}
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x000891E0 File Offset: 0x000873E0
	private void Update()
	{
		this.UpdateTimeRemaining();
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x000891E8 File Offset: 0x000873E8
	private void UpdateTimeRemaining()
	{
		if (!RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
		int num = RaceWarsManager.Instance.RaceWarsEventEndTime - global::EB.Time.Now;
		int num2 = num / 86400;
		if (num <= 0)
		{
			num = 0;
			num2 = 0;
		}
		string text = Localizer.FormatTime(num % 86400, true);
		UIUtils.SetLabelContents(base.gameObject, "Label_Time", Localizer.Format("ID_UI_RACEWARS_INFO_TIME_LEFT", new object[] { num2, text }));
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00089264 File Offset: 0x00087464
	private void SetReward(RaceWarsManager.MileStoneReward reward)
	{
		if (reward == null)
		{
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._rewardAmount.gameObject, false);
			return;
		}
		NGUITools.SetActive(this._rewardAmount.gameObject, true);
		this._rewardAmount.text = reward.quantity.ToString();
		if (reward.type == 2 || reward.type == 3 || reward.type == 9)
		{
			NGUITools.SetActive(this._nextRewardTexture.gameObject, true);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			TexturePoolManager.Instance.LoadTexture(reward.GetRewardIconName(), this, new global::EB.Action<Texture2D>(this.OnRewardTextureLoaded));
			this._nextRewardTexture.transform.localScale = reward.GetImgScale();
		}
		else if (reward.type == 8 || reward.type == 7)
		{
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, true);
			this._nextRewardSprite.atlas = this._inGameAtlas;
			this._nextRewardSprite.spriteName = reward.GetRewardIconName();
			this._nextRewardSprite.transform.localScale = reward.GetImgScale();
		}
		else
		{
			this._nextRewardSprite.atlas = this._screenAtlas;
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, true);
			this._nextRewardSprite.spriteName = reward.GetRewardIconName();
			this._nextRewardSprite.transform.localScale = reward.GetImgScale();
		}
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00089428 File Offset: 0x00087628
	private void OnRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._nextRewardTexture.mainTexture = texture;
		}
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00089444 File Offset: 0x00087644
	private void OnRWnfoClicked()
	{
		ScreenManager.OpenWebView(ScreenManager.PageType.RaceWarsLeaderboard, false);
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00089450 File Offset: 0x00087650
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._rewardTextureName);
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00089464 File Offset: 0x00087664
	public void OnSeeMoreClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this._tabOpen = !this._tabOpen;
		base.StartCoroutine(this.AnimateTab(this._tabOpen));
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000894A0 File Offset: 0x000876A0
	private IEnumerator AnimateTab(bool open)
	{
		this._allowInput = false;
		this._positionExpand.duration = this._animationDuration;
		this._scaleBG.duration = this._animationDuration;
		this._positionExpand.Play(open);
		this._scaleBG.Play(open);
		if (open)
		{
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaRank.Play(open);
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaPoint.Play(open);
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaReward.Play(open);
		}
		else
		{
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaReward.Play(open);
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaPoint.Play(open);
			yield return new WaitForSeconds(this._animationDuration * 0.1f);
			this._alphaRank.Play(open);
		}
		yield return new WaitForSeconds(this._animationDuration * 0.7f);
		this._scaleBG.gameObject.collider.enabled = open;
		UILabel expandLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._expandButton, "Label"));
		expandLabel.text = ((!this._tabOpen) ? "ID_UI_RACEWARS_INFO_SEE_MORE" : "ID_UI_RACEWARS_INFO_CLOSE");
		this._allowInput = true;
		yield break;
	}

	// Token: 0x040014B3 RID: 5299
	private const int secondsInDay = 86400;

	// Token: 0x040014B4 RID: 5300
	public GameObject _header;

	// Token: 0x040014B5 RID: 5301
	public GameObject _body;

	// Token: 0x040014B6 RID: 5302
	public GameObject _expandButton;

	// Token: 0x040014B7 RID: 5303
	private GameObject _rewardInfoHolder;

	// Token: 0x040014B8 RID: 5304
	private GameObject _rankInfoHolder;

	// Token: 0x040014B9 RID: 5305
	private GameObject _pointInfoHolder;

	// Token: 0x040014BA RID: 5306
	private UILabel _nextPointMStone;

	// Token: 0x040014BB RID: 5307
	private UILabel _rewardAmount;

	// Token: 0x040014BC RID: 5308
	private UILabel _rankValue;

	// Token: 0x040014BD RID: 5309
	private UITexture _nextRewardTexture;

	// Token: 0x040014BE RID: 5310
	private UISprite _nextRewardSprite;

	// Token: 0x040014BF RID: 5311
	private string _rewardTextureName;

	// Token: 0x040014C0 RID: 5312
	public float _animationDuration = 0.5f;

	// Token: 0x040014C1 RID: 5313
	private TweenPosition _positionExpand;

	// Token: 0x040014C2 RID: 5314
	private TweenScale _scaleBG;

	// Token: 0x040014C3 RID: 5315
	private TweenAlpha _alphaReward;

	// Token: 0x040014C4 RID: 5316
	private TweenAlpha _alphaRank;

	// Token: 0x040014C5 RID: 5317
	private TweenAlpha _alphaPoint;

	// Token: 0x040014C6 RID: 5318
	private bool _allowInput = true;

	// Token: 0x040014C7 RID: 5319
	private bool _tabOpen;

	// Token: 0x040014C8 RID: 5320
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x040014C9 RID: 5321
	private Vector3 _smallerLabelScaleForLoc = new Vector3(18f, 18f, 1f);

	// Token: 0x040014CA RID: 5322
	public UIAtlas _screenAtlas;

	// Token: 0x040014CB RID: 5323
	public UIAtlas _inGameAtlas;
}
