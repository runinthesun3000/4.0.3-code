using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002CC RID: 716
public class RaceWarsResultsUI : ResultsUI
{
	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x06001505 RID: 5381 RVA: 0x0008A440 File Offset: 0x00088640
	// (set) Token: 0x06001506 RID: 5382 RVA: 0x0008A448 File Offset: 0x00088648
	public global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> Callback
	{
		get
		{
			return this._callback;
		}
		set
		{
			this._callback = value;
		}
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x0008A454 File Offset: 0x00088654
	private void Awake()
	{
		this._streakCap = Tuning.Instance.RaceWarsStreakCap;
		this._stepBeforeFinalStreak = Tuning.Instance.RaceWarsStepBeforeFinalStreak;
		this._smallStreakSteps = Tuning.Instance.RaceWarsSmallStreakStep;
		this._bigStreakSteps = Tuning.Instance.RaceWarsBigStreakStep;
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._streak = this._playerInfo.currentStreak;
		this._eventPoints = this._playerInfo.eventPoints;
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		if (RaceWarsManager.Instance.CurrentOpponent != null)
		{
			this._eventPointsGained = RaceWarsManager.Instance.CurrentOpponent.eventPointScore;
		}
		else
		{
			this._eventPointsGained = 0;
		}
		if (this._streak > this._stepBeforeFinalStreak)
		{
			this._steps = this._smallStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else if (this._streak == this._stepBeforeFinalStreak)
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "NormalStreak");
		}
		NGUITools.SetActive(this._streakProgressObj, true);
		this._streakProgress = Util.FindComponent<StreakProgress>(this._streakProgressObj);
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(this._steps, this.IndicatorPosition(this._streak), null, false, false, false);
		this._evPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "EvPointsVal_Label"));
		this._totalEvPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "TotalEvPointsVal_Label"));
		this._currStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "StreakVal_Label"));
		if (this._evPointsLabel != null)
		{
			this._evPointsLabel.text = this._eventPointsGained.ToString();
		}
		if (this._totalEvPointsLabel != null)
		{
			this._totalEvPointsLabel.text = (this._eventPoints - this._eventPointsGained).ToString();
		}
		this._gachaBoxTexture = Util.GetObjectExactMatch(this._streakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._newGachaBoxTexture = Util.GetObjectExactMatch(this._newStreakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._rewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x0008A798 File Offset: 0x00088998
	private int IndicatorPosition(int currentStreak)
	{
		int num = 0;
		if (currentStreak == 0)
		{
			num = 0;
		}
		else if (currentStreak % this._bigStreakSteps == 0)
		{
			num = 6;
		}
		else if (currentStreak < this._bigStreakSteps * 3)
		{
			num = currentStreak - (int)(Mathf.Floor((float)(currentStreak / this._steps)) * (float)this._steps);
		}
		else if (currentStreak > this._bigStreakSteps * 3)
		{
			num = currentStreak - this._bigStreakSteps * 3;
		}
		return num - 1;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0008A814 File Offset: 0x00088A14
	private void Start()
	{
		base.StartCoroutine(this.Begin());
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0008A824 File Offset: 0x00088A24
	private IEnumerator Begin()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		while (RaceWarsManager.Instance.Reporting)
		{
			yield return null;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		if (RaceWarsManager.Instance.ErrorReporting)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				this.OnNextClicked();
			}));
			yield break;
		}
		this.CheckMilestones();
		this.SetMileStoneLabels(this._streakProgressObj, this._streak);
		if (this._reachedStreakMStone)
		{
			int previousIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK) - 1;
			this.SetRewards(this._rewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, previousIndex));
		}
		else
		{
			this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		}
		this.ToggleButton(this._nextButton, false);
		this.ToggleButton(this._shareButton, false);
		this._menuIsSkippable = true;
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoaded));
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "ChallengeTimer");
		if (this._streak % 3 == 0)
		{
			NGUITools.SetActive(this._timerObj, false);
		}
		base.StartCoroutine(this.DoAnimations());
		yield break;
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x0008A840 File Offset: 0x00088A40
	private void CheckMilestones()
	{
		if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != 0)
		{
			this._reachedStreakMStone = true;
			if (this._streak == Tuning.Instance.RaceWarsStreakCap || this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0)
			{
				this._reachedGachaMStone = true;
			}
			else
			{
				this._reachedGachaMStone = false;
			}
		}
		else
		{
			this._reachedStreakMStone = false;
			this._reachedGachaMStone = false;
		}
		if (this._playerInfo.eventPoints >= this._playerInfo.nextPtsMStone)
		{
			this._reachedPointMStone = true;
		}
		else
		{
			this._reachedPointMStone = false;
		}
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x0008A900 File Offset: 0x00088B00
	private void OnGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaBoxTexture.mainTexture = texture;
			this._gachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x0008A94C File Offset: 0x00088B4C
	private void OnNewGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._newGachaBoxTexture.mainTexture = texture;
			this._newGachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x0008A998 File Offset: 0x00088B98
	private void SetMileStoneLabels(GameObject streakObj, int currentStreak)
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone1"));
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone2"));
		if (currentStreak > this._stepBeforeFinalStreak)
		{
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE_FINAL", new object[0]);
		}
		else if (currentStreak > this._bigStreakSteps * 2)
		{
			int stepBeforeFinalStreak = this._stepBeforeFinalStreak;
			int num = this._stepBeforeFinalStreak - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { stepBeforeFinalStreak });
		}
		else if (currentStreak > this._bigStreakSteps)
		{
			int num2 = this._bigStreakSteps * 2;
			int num3 = this._bigStreakSteps * 2 - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num3 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num2 });
		}
		else
		{
			int bigStreakSteps = this._bigStreakSteps;
			int num4 = this._bigStreakSteps - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num4 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { bigStreakSteps });
		}
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x0008AB08 File Offset: 0x00088D08
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Label"));
				UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Icon"));
				UISprite uisprite2 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_BG"));
				UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Texture"));
				NGUITools.SetActive(uilabel.gameObject, false);
				NGUITools.SetActive(uisprite.gameObject, false);
				NGUITools.SetActive(uitexture.gameObject, false);
				if (uisprite2 != null)
				{
					NGUITools.SetActive(uisprite2.gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Label"));
				UISprite uisprite3 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Icon"));
				UISprite uisprite4 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_BG"));
				UITexture uitexture2 = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Texture"));
				if (j < rewards.Count)
				{
					NGUITools.SetActive(uilabel2.gameObject, true);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, true);
					}
					uilabel2.text = rewards[j].quantity.ToString();
					if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9)
					{
						NGUITools.SetActive(uisprite3.gameObject, false);
						NGUITools.SetActive(uitexture2.gameObject, true);
						RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture2.gameObject);
						rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
						uitexture2.transform.localScale = rewards[j].GetImgScale();
					}
					else if (rewards[j].type == 8 || rewards[j].type == 7)
					{
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.atlas = this._inGameAtlas;
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
					else
					{
						uisprite3.atlas = this._screenAtlas;
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
				}
				else
				{
					NGUITools.SetActive(uilabel2.gameObject, false);
					NGUITools.SetActive(uisprite3.gameObject, false);
					NGUITools.SetActive(uitexture2.gameObject, false);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x0008AEAC File Offset: 0x000890AC
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishInitalAnimations();
		}
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x0008AECC File Offset: 0x000890CC
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		yield return new WaitForSeconds(1f);
		this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), 0.5f, 0f, !this.LostRaceWarsChallenge());
		yield return new WaitForSeconds(0.5f);
		this._streakProgress.AnimateCurrentArrow(0.125f, 0f);
		yield return new WaitForSeconds(0.125f);
		this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), 0.5f, 0f);
		yield return new WaitForSeconds(0.5f);
		this.AnimateCurrentEP();
		delay += this._animationDuration;
		this.AnimateTotalEP();
		this.AnimateStreak();
		delay += this._animationDuration;
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		this.FinishInitalAnimations();
		yield break;
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x0008AEE8 File Offset: 0x000890E8
	private void AnimateCurrentEP()
	{
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._evPointsLabel, (float)this._eventPointsGained, 0f, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._evPointsLabel);
		});
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x0008AF3C File Offset: 0x0008913C
	private void AnimateTotalEP()
	{
		int num = this._playerInfo.eventPoints - this._eventPointsGained;
		global::EB.Debug.Log(num, new object[0]);
		int num2 = this._playerInfo.eventPoints;
		global::EB.Debug.Log(num2, new object[0]);
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._totalEvPointsLabel, (float)num, (float)num2, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._totalEvPointsLabel);
		});
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x0008AFD8 File Offset: 0x000891D8
	private void AnimateStreak()
	{
		int num = this._playerInfo.currentStreak;
		int num2 = num - 1;
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._currStreakLabel, (float)num2, (float)num, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._currStreakLabel);
		});
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x0008B034 File Offset: 0x00089234
	private IEnumerator AnimateNewStreak()
	{
		GameObject frameHolder = Util.GetObjectExactMatch(base.gameObject, "FrameHolder");
		TweenScale frameAnimation = Util.FindComponent<TweenScale>(frameHolder);
		if (frameAnimation != null)
		{
			frameAnimation.Play(true);
		}
		yield return new WaitForSeconds(frameAnimation.duration);
		NGUITools.SetActive(this._newStreakProgressObj, true);
		this.SetMileStoneLabels(this._newStreakProgressObj, this._streak + 1);
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak + 1);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnNewGachaBoxLoaded));
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 1.25f);
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		base.StartCoroutine(this.SlideInOutAnimation(this._streakProgressObj, this._animationDuration * 2f, this._streakProgressObj.transform.localPosition, this._streakProgressObj.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		frameAnimation.Play(false);
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(frameAnimation.duration);
		this.ToggleButton(this._nextButton, true);
		this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		yield break;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x0008B050 File Offset: 0x00089250
	private IEnumerator ReopenScreen()
	{
		global::EB.Debug.Log("Reopening", new object[0]);
		Vector3 endPoint = new Vector3(0f, this._slider.transform.localPosition.y, this._slider.transform.localPosition.z);
		base.StartCoroutine(this.SlideInOutAnimation(this._slider, this._animationDuration, this._slider.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		if (this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0 && this._streak != 0)
		{
			yield return base.StartCoroutine(this.AnimateNewStreak());
		}
		else if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != Tuning.Instance.RaceWarsStreakCap)
		{
			yield return base.StartCoroutine(this.AnimateNewRewardSet());
		}
		else
		{
			this.ToggleButton(this._nextButton, true);
			this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		}
		yield break;
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x0008B06C File Offset: 0x0008926C
	private IEnumerator AnimateNewRewardSet()
	{
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		this.ToggleButton(this._nextButton, true);
		this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		yield break;
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x0008B088 File Offset: 0x00089288
	private IEnumerator AlphaAnimation(GameObject objectToAnimate, float duration, float startValue, float endValue)
	{
		LerpAlphaAnimation alphaAnim = Util.FindComponent<LerpAlphaAnimation>(objectToAnimate);
		if (alphaAnim == null)
		{
			alphaAnim = objectToAnimate.AddComponent<LerpAlphaAnimation>();
		}
		alphaAnim.animationDuration = duration;
		alphaAnim.startPoint = startValue;
		alphaAnim.endPoint = endValue;
		alphaAnim.BeginAnimation();
		while (alphaAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x0008B0D8 File Offset: 0x000892D8
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		TweenPosition slideAnim = objectToAnimate.AddComponent<TweenPosition>();
		slideAnim.duration = duration;
		slideAnim.from = startPoint;
		slideAnim.to = endPoint;
		slideAnim.Play(true);
		yield return new WaitForSeconds(slideAnim.duration);
		yield break;
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x0008B128 File Offset: 0x00089328
	private void FinishInitalAnimations()
	{
		base.StopCoroutine("DoAnimations");
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
		if (this.ShouldShowRewards())
		{
			base.StartCoroutine(this.ShowRewardsScreens());
		}
		else
		{
			this.ToggleButton(this._nextButton, true);
			this.ToggleButton(this._shareButton, Tuning.Instance.EnableFacebookPhotoShare);
		}
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x0008B1BC File Offset: 0x000893BC
	private IEnumerator ShowRewardsScreens()
	{
		Vector3 endPoint = this._slider.transform.localPosition - new Vector3(2000f, 0f, 0f);
		base.StartCoroutine(this.SlideInOutAnimation(this._slider, this._animationDuration, this._slider.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		base.StartCoroutine(this.ManageRewardScreens());
		yield break;
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x0008B1D8 File Offset: 0x000893D8
	private bool LostRaceWarsChallenge()
	{
		return false;
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x0008B1DC File Offset: 0x000893DC
	private new void OnNextClicked()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			RaceWarsManager.Instance.ReportReset();
		}
		if (this.Callback != null)
		{
			this.Callback(RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x0008B220 File Offset: 0x00089420
	private void ToggleButton(GameObject buttonObj, bool enable)
	{
		if (buttonObj == null)
		{
			return;
		}
		UIButton component = buttonObj.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
		}
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x0008B254 File Offset: 0x00089454
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x0008B268 File Offset: 0x00089468
	private void OnRewardsCollected()
	{
		global::EB.Debug.Log("MessageReceived", new object[0]);
		base.StartCoroutine(this.ReopenScreen());
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x0008B288 File Offset: 0x00089488
	private bool ShouldShowRewards()
	{
		return this._reachedPointMStone || this._reachedStreakMStone;
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x0008B2A0 File Offset: 0x000894A0
	private string GetGachaBoxTexture(int streak)
	{
		if (streak > Tuning.Instance.RaceWarsStepBeforeFinalStreak)
		{
			return "RaceWars_Bonusbox_T6";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep * 2)
		{
			return "RaceWars_Bonusbox_T5";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T4";
		}
		if (streak <= Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T3";
		}
		return "RaceWars_Bonusbox_T3";
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x0008B30C File Offset: 0x0008950C
	protected override void OnBackClicked()
	{
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x0008B310 File Offset: 0x00089510
	private IEnumerator ManageRewardScreens()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			ScreenManager.Instance.OpenPopup("RaceWarsFinalStreakPopupUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsFinalStreakPopupUI"))
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedStreakMStone)
		{
			RaceWarsRewardsUI._rewardType = RaceWarsManager.REWARD_TYPE.STREAK;
			ScreenManager.Instance.OpenPopup("RaceWarsRewardsUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsRewardsUI"))
			{
				yield return null;
			}
			this._reachedStreakMStone = false;
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedPointMStone)
		{
			RaceWarsRewardsUI._rewardType = RaceWarsManager.REWARD_TYPE.POINT;
			ScreenManager.Instance.OpenPopup("RaceWarsRewardsUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsRewardsUI"))
			{
				yield return null;
			}
			this._reachedStreakMStone = false;
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedGachaMStone)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsGachaRewardUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsScreenOpen("RaceWarsGachaRewardUI"))
			{
				yield return null;
			}
			this._reachedGachaMStone = false;
			yield return new WaitForEndOfFrame();
		}
		base.StartCoroutine(this.ReopenScreen());
		yield break;
	}

	// Token: 0x040014F7 RID: 5367
	private const string NEXT_TEXTURE_NAME_ENABLED = "Button_Green";

	// Token: 0x040014F8 RID: 5368
	private const string NEXT_TEXTURE_NAME_DISABLED = "Button_Grey";

	// Token: 0x040014F9 RID: 5369
	public float _animationDuration = 0.5f;

	// Token: 0x040014FA RID: 5370
	public float _animateInDelay;

	// Token: 0x040014FB RID: 5371
	private global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> _callback;

	// Token: 0x040014FC RID: 5372
	private StreakProgress _streakProgress;

	// Token: 0x040014FD RID: 5373
	private GameObject _timerObj;

	// Token: 0x040014FE RID: 5374
	private GameObject _streakProgressObj;

	// Token: 0x040014FF RID: 5375
	private GameObject _newStreakProgressObj;

	// Token: 0x04001500 RID: 5376
	private GameObject _rewardsHolder;

	// Token: 0x04001501 RID: 5377
	private GameObject _slider;

	// Token: 0x04001502 RID: 5378
	private int _maxRewards = 3;

	// Token: 0x04001503 RID: 5379
	private int _eventPointsGained;

	// Token: 0x04001504 RID: 5380
	private int _eventPoints;

	// Token: 0x04001505 RID: 5381
	private int _streak;

	// Token: 0x04001506 RID: 5382
	private int _steps;

	// Token: 0x04001507 RID: 5383
	private int _streakCap;

	// Token: 0x04001508 RID: 5384
	private int _stepBeforeFinalStreak;

	// Token: 0x04001509 RID: 5385
	private int _smallStreakSteps;

	// Token: 0x0400150A RID: 5386
	private int _bigStreakSteps;

	// Token: 0x0400150B RID: 5387
	private bool _animationStarted;

	// Token: 0x0400150C RID: 5388
	private bool _bonusAnimationStarted;

	// Token: 0x0400150D RID: 5389
	private UILabel _evPointsLabel;

	// Token: 0x0400150E RID: 5390
	private UILabel _totalEvPointsLabel;

	// Token: 0x0400150F RID: 5391
	private UILabel _currStreakLabel;

	// Token: 0x04001510 RID: 5392
	private bool _reachedStreakMStone;

	// Token: 0x04001511 RID: 5393
	private bool _reachedPointMStone;

	// Token: 0x04001512 RID: 5394
	private bool _reachedGachaMStone;

	// Token: 0x04001513 RID: 5395
	private UITexture _gachaBoxTexture;

	// Token: 0x04001514 RID: 5396
	private UITexture _newGachaBoxTexture;

	// Token: 0x04001515 RID: 5397
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001516 RID: 5398
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001517 RID: 5399
	public UIAtlas _screenAtlas;

	// Token: 0x04001518 RID: 5400
	public UIAtlas _inGameAtlas;

	// Token: 0x020002CD RID: 717
	public enum RACEWARS_RESULT_ACTION
	{
		// Token: 0x0400151A RID: 5402
		NEXT,
		// Token: 0x0400151B RID: 5403
		SHARE
	}
}
