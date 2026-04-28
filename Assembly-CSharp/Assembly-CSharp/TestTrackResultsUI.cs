using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002EB RID: 747
public class TestTrackResultsUI : ResultsUI
{
	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x0600164D RID: 5709 RVA: 0x000987C8 File Offset: 0x000969C8
	// (set) Token: 0x0600164E RID: 5710 RVA: 0x000987D0 File Offset: 0x000969D0
	public global::EB.Action<TestTrackResultsUI.TEST_TRACK_RESULT_ACTION> Callback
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

	// Token: 0x0600164F RID: 5711 RVA: 0x000987DC File Offset: 0x000969DC
	private void Awake()
	{
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._rankLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRankVal").GetComponent<UILabel>();
		this._epLabel = Util.GetObjectExactMatch(base.gameObject, "LabelEPVal").GetComponent<UILabel>();
		this._epTotalLabel = Util.GetObjectExactMatch(base.gameObject, "LabelTotalEPVal").GetComponent<UILabel>();
		this._gachaGlowLarge = Util.GetObjectExactMatch(base.gameObject, "GachaGlowLarge");
		this._gachaGlow = Util.GetObjectExactMatch(base.gameObject, "GachaGlow");
		this._gachaBoxTexture = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<UITexture>();
		this._classFlag = Util.GetObjectExactMatch(base.gameObject, "FLAG");
		this._classTitle = Util.GetObjectExactMatch(base.gameObject, "FLAG_title");
		NGUITools.SetActive(this._gachaGlowLarge, false);
		NGUITools.SetActive(this._gachaGlow, false);
		this._completeRacesLabel = Util.GetObjectExactMatch(base.gameObject, "CompletedRacesLabel").GetComponent<UILabel>();
		this._streakProgress = Util.GetObjectExactMatch(base.gameObject, "StreakProgress").GetComponent<StreakProgress>();
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(6, TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId) - 1, null, false, false, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Share_btn");
		NGUITools.SetActive(objectExactMatch, true);
		this._originalPositions["MiddleBox"] = Util.GetObjectExactMatch(base.gameObject, "MiddleBox").transform.localPosition;
		this._originalPositions["TopInfo"] = Util.GetObjectExactMatch(base.gameObject, "TopInfo").transform.localPosition;
		this._originalPositions["BottomBox"] = Util.GetObjectExactMatch(base.gameObject, "BottomBox").transform.localPosition;
		this._originalPositions["Share_btn"] = Util.GetObjectExactMatch(base.gameObject, "Share_btn").transform.localPosition;
		this._originalPositions["Next_btn"] = Util.GetObjectExactMatch(base.gameObject, "Next_btn").transform.localPosition;
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		foreach (GameObject gameObject in this._newPositions)
		{
			gameObject.transform.localPosition = gameObject.transform.localPosition + Vector3.left * 3000f;
		}
		MapManager.Class @class = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaBoxTexture = this.GetGachaBoxTexture(@class);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaBoxTexture, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoaded));
		Color color = Tuning.Instance.TierColors[Mathf.Clamp(@class - MapManager.Class.ONE, 0, 10)];
		this._classFlag.GetComponent<UISprite>().color = color;
		UILabel component = this._classTitle.GetComponent<UILabel>();
		int num = (int)@class;
		component.text = num.ToString();
		Util.GetObjectExactMatch(base.gameObject, "FreeSpinLabel").GetComponent<UILabel>().color = color;
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			objectExactMatch.collider.enabled = false;
			UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId))
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Share_btn"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Next_btn"), false);
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00098C94 File Offset: 0x00096E94
	private void Start()
	{
		this.calculateRewards();
		this._menuIsSkippable = true;
		int num = Mathf.Max(0, TournamentManager.Instance.GetTestEventTotalEP() - this._newEventPointsReward);
		this._epLabel.text = "0";
		this._epTotalLabel.text = Localizer.FormatNumber((float)num, true);
		this._completeRacesLabel.text = (TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId) - 1).ToString();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTestTrackResultsUIOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x00098D38 File Offset: 0x00096F38
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x00098D58 File Offset: 0x00096F58
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		base.CalculateNewXpAndLevel();
		this._streakProgress.ForceFinishAnimations();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x00098DBC File Offset: 0x00096FBC
	private void OnGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaBoxTexture.mainTexture = texture;
			this._gachaBoxTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00098DE4 File Offset: 0x00096FE4
	private void calculateRewards()
	{
		int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		MapManager.Class @class = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		this._newEventPointsReward = TournamentManager.Instance.GetEPForTestTrack(@class, carProgress - 1);
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x00098E2C File Offset: 0x0009702C
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		float delay = 0.5f;
		int currentProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		base.StartCoroutine("AnimateIn");
		yield return new WaitForSeconds(this._animateInDelay);
		this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay);
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._completeRacesLabel, (float)(currentProgress - 1), (float)currentProgress, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._completeRacesLabel);
		});
		this._streakProgress.AnimateCurrentCircle(this._streakProgress.WinColor);
		if (currentProgress >= 6)
		{
			GameObject drawCircle = Util.GetObjectExactMatch(base.gameObject, "DrawInFront");
			NGUITools.SetActive(drawCircle, true);
			base.StartCoroutine("AnimateGachaShine");
		}
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay);
		this.AnimateCurrentEP();
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay / 2f);
		this.AnimateTotalEP();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		yield return new WaitForSeconds(delay);
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && !this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
		yield break;
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x00098E48 File Offset: 0x00097048
	private void AnimateCurrentEP()
	{
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._epLabel, 0f, (float)this._newEventPointsReward, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._epLabel);
		});
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00098E9C File Offset: 0x0009709C
	private void AnimateTotalEP()
	{
		int testEventTotalEP = TournamentManager.Instance.GetTestEventTotalEP();
		int num = testEventTotalEP - this._newEventPointsReward;
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._epTotalLabel, (float)num, (float)testEventTotalEP, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._epTotalLabel);
		});
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00098EF8 File Offset: 0x000970F8
	private IEnumerator AnimateGachaShine()
	{
		Vector3 fullScale = this._gachaGlowLarge.transform.localScale;
		float xScale = this._gachaGlowLarge.transform.localScale.x;
		float yScale = this._gachaGlowLarge.transform.localScale.y;
		float timer = 0f;
		float _pulseTime = 1f;
		float newXScale = 0f;
		float newYScale = 0f;
		NGUITools.SetActive(this._gachaGlow, true);
		NGUITools.SetActive(this._gachaGlowLarge, true);
		this._gachaGlowLarge.transform.localScale = Vector3.forward;
		for (;;)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float visTimer = timer % _pulseTime;
			timer %= _pulseTime * 2f;
			if (!(this._gachaGlowLarge != null))
			{
				break;
			}
			if (timer > 1f)
			{
				newXScale = xScale - xScale * visTimer;
				newYScale = yScale - yScale * visTimer;
				this._gachaGlowLarge.transform.localScale = new Vector3(newXScale, newYScale, 1f);
				if (newXScale <= 10f || newYScale <= 10f)
				{
					break;
				}
			}
			else
			{
				newXScale = xScale * visTimer;
				newYScale = yScale * visTimer;
				this._gachaGlowLarge.transform.localScale = new Vector3(newXScale, newYScale, 1f);
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00098F14 File Offset: 0x00097114
	private IEnumerator StartBonusStampAnimation()
	{
		if (this._bonusAnimationStarted)
		{
			yield return null;
		}
		this._bonusAnimationStarted = true;
		yield break;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00098F30 File Offset: 0x00097130
	private IEnumerator AnimateOut()
	{
		if (!this._xpAnimFinished)
		{
			yield return null;
		}
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		List<GameObject> animateObjects = new List<GameObject>();
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnAnimOutComplete);
		yield return new WaitForSeconds(delaySpacer);
		foreach (GameObject obj in animateObjects)
		{
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 newPos = currentPos + Vector3.left * 3000f;
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, newPos, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.4f, curDelay, null, cb);
			curDelay += delaySpacer;
			cb = null;
		}
		yield break;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00098F4C File Offset: 0x0009714C
	public IEnumerator AnimateIn()
	{
		this._animateInDelay = 0f;
		float delaySpacer = 0.2f;
		List<GameObject> animateObjects = new List<GameObject>();
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && !this._firstAnimateIn)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Share_btn"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Next_btn"), true);
		}
		this._firstAnimateIn = false;
		foreach (GameObject obj in animateObjects)
		{
			Vector3 currentPos = obj.transform.localPosition + Vector3.left * 3000f;
			Vector3 nextPos = this._originalPositions[obj.name];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, this._animateInDelay, null, null);
			this._animateInDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00098F68 File Offset: 0x00097168
	private void OnAnimOutComplete(EZAnimation anim)
	{
		if (TournamentCarUseTracker.Instance.IsSetCarProgressInProgress(Profile.Instance.ActiveCarId))
		{
			Coroutines.SetTimeout(SafeAction.Wrap(this, delegate
			{
				this.OnAnimOutComplete(null);
			}), 1000);
		}
		else
		{
			string prizeForCarProgress = TournamentCarUseTracker.Instance.GetPrizeForCarProgress(Profile.Instance.ActiveCarId, false);
			if (!string.IsNullOrEmpty(prizeForCarProgress))
			{
				ScreenManager.Instance.OpenScreen("TestTrackPayoutUI", true);
			}
			else
			{
				this.OnNextClicked();
			}
		}
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x00098FF0 File Offset: 0x000971F0
	protected override void OnBackClicked()
	{
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x00098FF4 File Offset: 0x000971F4
	private string GetGachaBoxTexture(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return "RaceWars_Bonusbox_T1";
		case MapManager.Class.TWO:
			return "RaceWars_Bonusbox_T2";
		case MapManager.Class.THREE:
			return "RaceWars_Bonusbox_T3";
		case MapManager.Class.FOUR:
			return "RaceWars_Bonusbox_T4";
		case MapManager.Class.FIVE:
			return "RaceWars_Bonusbox_T5";
		case MapManager.Class.SIX:
			return "RaceWars_Bonusbox_T6";
		default:
			return "RaceWars_Bonusbox_T1";
		}
	}

	// Token: 0x0600165F RID: 5727 RVA: 0x00099054 File Offset: 0x00097254
	private new void OnNextClicked()
	{
		if (this.Callback != null)
		{
			this.Callback(TestTrackResultsUI.TEST_TRACK_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00099070 File Offset: 0x00097270
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x0400169C RID: 5788
	public float _animationDuration = 1f;

	// Token: 0x0400169D RID: 5789
	public float _animateInDelay;

	// Token: 0x0400169E RID: 5790
	private global::EB.Action<TestTrackResultsUI.TEST_TRACK_RESULT_ACTION> _callback;

	// Token: 0x0400169F RID: 5791
	private StreakProgress _streakProgress;

	// Token: 0x040016A0 RID: 5792
	private int _newEventPointsReward;

	// Token: 0x040016A1 RID: 5793
	private bool _animationStarted;

	// Token: 0x040016A2 RID: 5794
	private bool _bonusAnimationStarted;

	// Token: 0x040016A3 RID: 5795
	private bool _animateTransitionStarted;

	// Token: 0x040016A4 RID: 5796
	private bool _firstAnimateIn = true;

	// Token: 0x040016A5 RID: 5797
	private UILabel _rankLabel;

	// Token: 0x040016A6 RID: 5798
	private UILabel _epLabel;

	// Token: 0x040016A7 RID: 5799
	private UILabel _epTotalLabel;

	// Token: 0x040016A8 RID: 5800
	private GameObject _gachaGlow;

	// Token: 0x040016A9 RID: 5801
	private GameObject _gachaGlowLarge;

	// Token: 0x040016AA RID: 5802
	private UITexture _gachaBoxTexture;

	// Token: 0x040016AB RID: 5803
	private GameObject _classFlag;

	// Token: 0x040016AC RID: 5804
	private GameObject _classTitle;

	// Token: 0x040016AD RID: 5805
	private UILabel _completeRacesLabel;

	// Token: 0x040016AE RID: 5806
	private Dictionary<string, Vector3> _originalPositions = new Dictionary<string, Vector3>();

	// Token: 0x040016AF RID: 5807
	private List<GameObject> _newPositions = new List<GameObject>();

	// Token: 0x020002EC RID: 748
	public enum TEST_TRACK_RESULT_ACTION
	{
		// Token: 0x040016B1 RID: 5809
		NEXT,
		// Token: 0x040016B2 RID: 5810
		SHARE
	}
}
