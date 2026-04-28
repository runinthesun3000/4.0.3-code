using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002D3 RID: 723
public class PreResultsUI : MonoBehaviour
{
	// Token: 0x0600154B RID: 5451 RVA: 0x0008C154 File Offset: 0x0008A354
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x0008C170 File Offset: 0x0008A370
	private void Start()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.SetupMessage();
		this._raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		this.ToggleLabels();
		this._toPlay = this._win;
		this._toPlayMusic = this._winMusic;
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this.LColorBox0.gameObject.SetActive(false);
			this.LGrayBox0.gameObject.SetActive(false);
			this.LGrayBox1.gameObject.SetActive(false);
			this.RColorBox0.gameObject.SetActive(false);
			this.RColorBox1.gameObject.SetActive(false);
			this.RGrayBox0.gameObject.SetActive(false);
		}
		else
		{
			this.OrigPos = new Vector3[this.Boxes.Length];
			int num = 0;
			foreach (GameObject gameObject in this.Boxes)
			{
				this.OrigPos[num] = gameObject.transform.localPosition;
				if (gameObject.name.StartsWith("L"))
				{
					gameObject.transform.localPosition = new Vector3(-300f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				}
				else
				{
					gameObject.transform.localPosition = new Vector3(300f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				}
				num++;
			}
			base.StartCoroutine("AnimateBoxes");
		}
		if (this._raceType == RaceDB.RACE_TYPE.DRAG)
		{
			this._resultsUIToOpen = ResultsUI.ResultType.DRAG;
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRIFT || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._resultsUIToOpen = ((!this._raceType.Equals(RaceDB.RACE_TYPE.DRIFT)) ? ResultsUI.ResultType.DRIFT_LAP : ResultsUI.ResultType.DRIFT);
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.HEIST)
		{
			this._resultsUIToOpen = ResultsUI.ResultType.HEIST;
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_HEIST_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_HEIST_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE || this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._resultsUIToOpen = ResultsUI.ResultType.WAREHOUSE;
			}
			else
			{
				this._resultsUIToOpen = ResultsUI.ResultType.LAP;
			}
			this._targetTimelbl.text = "ID_UI_PRERESULT_WH_TT";
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_WIN";
			}
			else
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_LOSE";
				this._colorBG.color = this._failColor;
				this._WHlbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "camera_flash_sprite");
			objectExactMatch.SetActive(true);
			AnimatedAlpha animatedAlpha = objectExactMatch.AddComponent<AnimatedAlpha>();
			animatedAlpha._fromAlpha = 1f;
			animatedAlpha._toAlpha = 0f;
			animatedAlpha._duration = 0.0025f;
			animatedAlpha._startDelay = 0f;
			animatedAlpha.enabled = true;
			this._resultsUIToOpen = ResultsUI.ResultType.SPEED_TRAP;
			this._targetTimelbl.text = "ID_UI_PRERESULT_ST_TT";
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_WIN";
			}
			else
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_LOSE";
				this._colorBG.color = this._failColor;
				this._WHlbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x0008C7FC File Offset: 0x0008A9FC
	private void ToggleLabels()
	{
		if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE || this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._dragDriftMessageLbl.gameObject.SetActive(false);
			this._targetTimelbl.gameObject.SetActive(true);
			this._WHlbl.gameObject.SetActive(true);
		}
		else
		{
			this._dragDriftMessageLbl.gameObject.SetActive(true);
			this._targetTimelbl.gameObject.SetActive(false);
			this._WHlbl.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x0008C898 File Offset: 0x0008AA98
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x0008C910 File Offset: 0x0008AB10
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x0008C9B8 File Offset: 0x0008ABB8
	private IEnumerator DoStamp()
	{
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = this._stampDelay;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		NGUITools.SetActive(this._stampObj, true);
		StampAnimation stampAnim = this._stampObj.GetComponent<StampAnimation>();
		if (stampAnim != null)
		{
			stampAnim.Begin(this.TimeScale, false);
		}
		yield return new WaitForSeconds(this.TimeScale);
		this.GlowObject(this._dragDriftMessageLbl.gameObject);
		this.GlowObject(this._WHlbl.gameObject);
		yield break;
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x0008C9D4 File Offset: 0x0008ABD4
	private void GlowObject(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		float num = 0.4f;
		float num2 = 1f;
		float num3 = 1.5f;
		float num4 = 1f;
		float num5 = 0f;
		GameObject gameObject = global::UnityEngine.Object.Instantiate(obj) as GameObject;
		gameObject.name = obj.name + "GlowClone";
		gameObject.transform.parent = obj.transform.parent;
		gameObject.transform.localPosition = obj.transform.localPosition;
		gameObject.transform.localScale = obj.transform.localScale;
		gameObject.transform.localRotation = obj.transform.localRotation;
		UITweener[] components = gameObject.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale * num2;
		tweenScale.to = gameObject.transform.localScale * num3;
		tweenScale.duration = num;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = num4;
		tweenAlpha.to = num5;
		tweenAlpha.duration = num;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0008CB64 File Offset: 0x0008AD64
	private IEnumerator DoGlowAnimation()
	{
		global::EB.Debug.Log("DoGlowAnimation", new object[0]);
		Color colEnd = this._outerFlare1.renderer.material.GetColor("_Color");
		Color colStart = new Color(colEnd.r, colEnd.g, colEnd.b, 0f);
		global::EB.Debug.Log("Setting glow colors to " + colStart.ToString(), new object[0]);
		this._outerFlare1.renderer.material.SetColor("_Color", colStart);
		this._outerFlare2.renderer.material.SetColor("_Color", colStart);
		if (RaceManager.Instance.HasPlayerWon())
		{
			this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			this._waitTimeDuration = this._glowTranslationDelay;
			while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
			{
				yield return new WaitForEndOfFrame();
			}
			AnimatePosition.DoRT(this._outerFlare1, EZAnimation.ANIM_MODE.By, Vector3.left * 1500f, new EZAnimation.Interpolator(EZAnimation.linear), this._glowTranslationDuration * this.TimeScale, this._glowTranslationDelay * this.TimeScale - 0.75f, null, null);
			AnimatePosition.DoRT(this._outerFlare2, EZAnimation.ANIM_MODE.By, Vector3.right * 1500f, new EZAnimation.Interpolator(EZAnimation.linear), this._glowTranslationDuration * this.TimeScale, this._glowTranslationDelay * this.TimeScale - 0.75f, null, null);
			float halfDuration = this._glowTranslationDuration * this.TimeScale / 2f;
			FadeRenderer.Do(this._outerFlare1, colStart, colEnd, halfDuration - 0.5f, this._glowTranslationDelay * this.TimeScale - 0.5f, true);
			FadeRenderer.Do(this._outerFlare2, colStart, colEnd, halfDuration - 0.5f, this._glowTranslationDelay * this.TimeScale - 0.5f, true);
			this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			this._waitTimeDuration = this._glowTranslationDuration;
			while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
			{
				yield return new WaitForEndOfFrame();
			}
			FadeRenderer.Do(this._outerFlare1, colEnd, colStart, halfDuration - 0.3f, 0f, true);
			FadeRenderer.Do(this._outerFlare2, colEnd, colStart, halfDuration - 0.3f, 0f, true);
		}
		yield break;
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x0008CB80 File Offset: 0x0008AD80
	private IEnumerator AnimateFeedbackLbl()
	{
		global::EB.Debug.Log("TIME TO AnimateFeedbackLbl UI: " + global::UnityEngine.Time.time, new object[0]);
		if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			yield return new WaitForSeconds(0.05f);
		}
		this._audioEmitter.Play(this._toPlay);
		this._audioEmitter.Play(this._toPlayMusic);
		float timeMultiplier = this.TimeScale;
		GameObject letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_up");
		this.AnimateLetterBox(letterBox, Vector3.down);
		letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_down");
		this.AnimateLetterBox(letterBox, Vector3.up);
		if (RaceManager.Instance.FlipCarFail)
		{
			float timer = 0f;
			while (timer < 3f)
			{
				if (global::UnityEngine.Time.timeScale != 0f)
				{
					timer += global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
				}
				else
				{
					timer += global::UnityEngine.Time.deltaTime;
				}
				yield return new WaitForEndOfFrame();
			}
		}
		base.StartCoroutine("DoStamp");
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, this._animateScale1OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale1Duration * timeMultiplier, this._animateScale1Delay, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, this._animateScale2OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale2Duration * timeMultiplier, this._animateScale2Delay, null, null);
		base.StartCoroutine("DoGlowAnimation");
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 2f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = true;
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 7f;
		base.StartCoroutine("AnimateBoxesOut");
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = false;
		base.StartCoroutine("AnimateOut");
		yield break;
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x0008CB9C File Offset: 0x0008AD9C
	private IEnumerator AnimateBoxes()
	{
		yield return new WaitForEndOfFrame();
		int i = 0;
		foreach (GameObject box in this.Boxes)
		{
			AnimatePosition.Do(box, EZAnimation.ANIM_MODE.FromTo, this.OrigPos[i], new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.5f, global::UnityEngine.Random.Range(2f, 2.75f), null, null);
			i++;
		}
		yield return new WaitForSeconds(3.15f);
		float LmovementDifference = -0.1f;
		float LOrigDifference = LmovementDifference;
		float RmovementDifference = 0.1f;
		float ROrigDifference = RmovementDifference;
		for (;;)
		{
			foreach (GameObject box2 in this.Boxes)
			{
				if (box2.name.StartsWith("L"))
				{
					RmovementDifference = ROrigDifference;
					box2.transform.localPosition += new Vector3(LmovementDifference, 0f, 0f);
					LmovementDifference += LmovementDifference / 4f;
				}
				else
				{
					LmovementDifference = LOrigDifference;
					box2.transform.localPosition += new Vector3(RmovementDifference, 0f, 0f);
					RmovementDifference += RmovementDifference / 4f;
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x0008CBB8 File Offset: 0x0008ADB8
	private IEnumerator AnimateBoxesOut()
	{
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration - 0.5f)
		{
			yield return new WaitForEndOfFrame();
		}
		foreach (GameObject box in this.Boxes)
		{
			UISlicedSprite sp = Util.FindComponent<UISlicedSprite>(box);
			float alpha = sp.color.a;
			AnimatedAlpha aa = box.AddComponent<AnimatedAlpha>();
			aa._fromAlpha = alpha;
			aa._toAlpha = 0f;
			aa._duration = 0.5f;
			aa._startDelay = 0f;
			aa.enabled = true;
		}
		yield break;
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x0008CBD4 File Offset: 0x0008ADD4
	private IEnumerator AnimateOut()
	{
		float timeMultiplier = this.TimeScale;
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale1.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0f, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale2.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.1f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._stampObj, EZAnimation.ANIM_MODE.To, new Vector3(this._stampObj.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.2f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._greyBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._greyBG.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f * timeMultiplier, 0f, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 0.4f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 1f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		global::EB.Debug.Log("TIME TO BRING IN RESULTS UI: " + global::UnityEngine.Time.time, new object[0]);
		this.OpenResultsUI();
		yield break;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x0008CBF0 File Offset: 0x0008ADF0
	private void OpenResultsUI()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("ResultsUI", false);
		gameObject.GetComponent<ResultsUI>().SetParameters(this._resultsUIToOpen);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOpenResultsUI", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x0008CC3C File Offset: 0x0008AE3C
	private void OpenResultsUIImmediate()
	{
		if (!ScreenManager.Instance.IsScreenOpen("ResultsUI"))
		{
			base.StopAllCoroutines();
			this._resultsUIFromSequence = true;
			this.OpenResultsUI();
		}
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x0008CC68 File Offset: 0x0008AE68
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x0008CC74 File Offset: 0x0008AE74
	private void Update()
	{
		if ((Input.touchCount > 0 || Input.GetMouseButtonDown(0)) && this._canSkip && !this._resultsUIFromSequence && ScreenManager.Instance.GetScreen("PauseUI") == null)
		{
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StopCoroutine("DoStamp");
			base.StopCoroutine("DoGlowAnimation");
			base.StopCoroutine("AnimateBoxes");
			this._canSkip = false;
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x0600155B RID: 5467 RVA: 0x0008CD08 File Offset: 0x0008AF08
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x0400153B RID: 5435
	public UILabel _dragDriftMessageLbl;

	// Token: 0x0400153C RID: 5436
	public UILabel _targetTimelbl;

	// Token: 0x0400153D RID: 5437
	public UILabel _WHlbl;

	// Token: 0x0400153E RID: 5438
	public UISprite _greyBG;

	// Token: 0x0400153F RID: 5439
	public UISprite _colorBG;

	// Token: 0x04001540 RID: 5440
	public UISprite _stripeBG;

	// Token: 0x04001541 RID: 5441
	public GameObject _discBG;

	// Token: 0x04001542 RID: 5442
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04001543 RID: 5443
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04001544 RID: 5444
	private Vector3 _messageLblOrigScale;

	// Token: 0x04001545 RID: 5445
	private Vector3 _greyBGOrigScale;

	// Token: 0x04001546 RID: 5446
	private RaceDB.RACE_TYPE _raceType;

	// Token: 0x04001547 RID: 5447
	private ResultsUI.ResultType _resultsUIToOpen;

	// Token: 0x04001548 RID: 5448
	private bool _canSkip;

	// Token: 0x04001549 RID: 5449
	public AudioEvent _win;

	// Token: 0x0400154A RID: 5450
	public AudioEvent _lose;

	// Token: 0x0400154B RID: 5451
	public AudioEvent _winMusic;

	// Token: 0x0400154C RID: 5452
	public AudioEvent _loseMusic;

	// Token: 0x0400154D RID: 5453
	private AudioEvent _toPlay;

	// Token: 0x0400154E RID: 5454
	private AudioEvent _toPlayMusic;

	// Token: 0x0400154F RID: 5455
	private AudioEmitter _audioEmitter;

	// Token: 0x04001550 RID: 5456
	private bool _resultsUIFromSequence;

	// Token: 0x04001551 RID: 5457
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04001552 RID: 5458
	public float _letterBoxSlideDelay;

	// Token: 0x04001553 RID: 5459
	public GameObject _animateScale1;

	// Token: 0x04001554 RID: 5460
	public GameObject _animateScale2;

	// Token: 0x04001555 RID: 5461
	public GameObject _stampObj;

	// Token: 0x04001556 RID: 5462
	public float _animateScale1Delay = 2f;

	// Token: 0x04001557 RID: 5463
	public float _animateScale1Duration = 0.5f;

	// Token: 0x04001558 RID: 5464
	public float _animateScale2Delay = 2.2f;

	// Token: 0x04001559 RID: 5465
	public float _animateScale2Duration = 0.5f;

	// Token: 0x0400155A RID: 5466
	public float _stampDelay = 2f;

	// Token: 0x0400155B RID: 5467
	public float _flameDelay = 4f;

	// Token: 0x0400155C RID: 5468
	public float _flameDuration = 0.5f;

	// Token: 0x0400155D RID: 5469
	public float _glowTranslationDelay = 3f;

	// Token: 0x0400155E RID: 5470
	public float _glowTranslationDuration = 1f;

	// Token: 0x0400155F RID: 5471
	public GameObject _outerFlare1;

	// Token: 0x04001560 RID: 5472
	public GameObject _outerFlare2;

	// Token: 0x04001561 RID: 5473
	public Color _failColor = Color.red;

	// Token: 0x04001562 RID: 5474
	public UISprite RColorBox0;

	// Token: 0x04001563 RID: 5475
	public UISprite RColorBox1;

	// Token: 0x04001564 RID: 5476
	public UISprite RGrayBox0;

	// Token: 0x04001565 RID: 5477
	public UISprite LColorBox0;

	// Token: 0x04001566 RID: 5478
	public UISprite LGrayBox0;

	// Token: 0x04001567 RID: 5479
	public UISprite LGrayBox1;

	// Token: 0x04001568 RID: 5480
	public UISlicedSprite _topBlur;

	// Token: 0x04001569 RID: 5481
	public UISlicedSprite _bottomBlur;

	// Token: 0x0400156A RID: 5482
	public UISlicedSprite _dropShadow;

	// Token: 0x0400156B RID: 5483
	public GameObject[] Boxes;

	// Token: 0x0400156C RID: 5484
	private Vector3[] OrigPos;

	// Token: 0x0400156D RID: 5485
	private float _timeScaleOverride;

	// Token: 0x0400156E RID: 5486
	private float _waitStartTime;

	// Token: 0x0400156F RID: 5487
	private float _waitTimeDuration;
}
