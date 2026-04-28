using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000253 RID: 595
public class BlownManifoldUILose : MonoBehaviour
{
	// Token: 0x06000FD0 RID: 4048 RVA: 0x0005F118 File Offset: 0x0005D318
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0005F134 File Offset: 0x0005D334
	private void Start()
	{
		this.SetupMessage();
		this.ToggleLabels();
		this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
		this._colorBG.color = this._failColor;
		this._dragDriftMessageLbl.color = this._failColor;
		this._stripeBG.color = this._failColor;
		this._topBlur.color = this._failColor;
		this._bottomBlur.color = this._failColor;
		this._dropShadow.color = this._failColor;
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x0005F1D0 File Offset: 0x0005D3D0
	private void ToggleLabels()
	{
		this._dragDriftMessageLbl.gameObject.SetActive(true);
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x0005F25C File Offset: 0x0005D45C
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0005F304 File Offset: 0x0005D504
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
		yield break;
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x0005F320 File Offset: 0x0005D520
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

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0005F4B0 File Offset: 0x0005D6B0
	private IEnumerator AnimateFeedbackLbl()
	{
		global::EB.Debug.Log("TIME TO AnimateFeedbackLbl UI: " + global::UnityEngine.Time.time, new object[0]);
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
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 2f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = true;
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 7f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = false;
		base.StartCoroutine("AnimateOut");
		yield break;
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x0005F4CC File Offset: 0x0005D6CC
	private IEnumerator AnimateOut()
	{
		float timeMultiplier = this.TimeScale;
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale1.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0f, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale2.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.1f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._stampObj, EZAnimation.ANIM_MODE.To, new Vector3(this._stampObj.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.2f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._greyBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._greyBG.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f * timeMultiplier, 0f, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 0.4f;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnBlowManifoldFinished", typeof(SequenceEvent_GameEvent));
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
		yield break;
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x0005F4E8 File Offset: 0x0005D6E8
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0005F4F4 File Offset: 0x0005D6F4
	private void Update()
	{
		if ((Input.touchCount > 0 || Input.GetMouseButtonDown(0)) && this._canSkip && ScreenManager.Instance.GetScreen("PauseUI") == null)
		{
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StopCoroutine("DoStamp");
			base.StopCoroutine("DoGlowAnimation");
			base.StopCoroutine("AnimateBoxes");
			this._canSkip = false;
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0005F57C File Offset: 0x0005D77C
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x04000FE4 RID: 4068
	public UILabel _dragDriftMessageLbl;

	// Token: 0x04000FE5 RID: 4069
	public UISprite _greyBG;

	// Token: 0x04000FE6 RID: 4070
	public UISprite _colorBG;

	// Token: 0x04000FE7 RID: 4071
	public UISprite _stripeBG;

	// Token: 0x04000FE8 RID: 4072
	public GameObject _discBG;

	// Token: 0x04000FE9 RID: 4073
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04000FEA RID: 4074
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04000FEB RID: 4075
	private Vector3 _messageLblOrigScale;

	// Token: 0x04000FEC RID: 4076
	private Vector3 _greyBGOrigScale;

	// Token: 0x04000FED RID: 4077
	private bool _canSkip;

	// Token: 0x04000FEE RID: 4078
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04000FEF RID: 4079
	public float _letterBoxSlideDelay;

	// Token: 0x04000FF0 RID: 4080
	public GameObject _animateScale1;

	// Token: 0x04000FF1 RID: 4081
	public GameObject _animateScale2;

	// Token: 0x04000FF2 RID: 4082
	public GameObject _stampObj;

	// Token: 0x04000FF3 RID: 4083
	public float _animateScale1Delay = 2f;

	// Token: 0x04000FF4 RID: 4084
	public float _animateScale1Duration = 0.5f;

	// Token: 0x04000FF5 RID: 4085
	public float _animateScale2Delay = 2.2f;

	// Token: 0x04000FF6 RID: 4086
	public float _animateScale2Duration = 0.5f;

	// Token: 0x04000FF7 RID: 4087
	public float _stampDelay = 2f;

	// Token: 0x04000FF8 RID: 4088
	public float _flameDelay = 4f;

	// Token: 0x04000FF9 RID: 4089
	public float _flameDuration = 0.5f;

	// Token: 0x04000FFA RID: 4090
	public float _glowTranslationDelay = 3f;

	// Token: 0x04000FFB RID: 4091
	public float _glowTranslationDuration = 1f;

	// Token: 0x04000FFC RID: 4092
	public Color _failColor = Color.red;

	// Token: 0x04000FFD RID: 4093
	public UISlicedSprite _topBlur;

	// Token: 0x04000FFE RID: 4094
	public UISlicedSprite _bottomBlur;

	// Token: 0x04000FFF RID: 4095
	public UISlicedSprite _dropShadow;

	// Token: 0x04001000 RID: 4096
	private float _timeScaleOverride;

	// Token: 0x04001001 RID: 4097
	private float _waitStartTime;

	// Token: 0x04001002 RID: 4098
	private float _waitTimeDuration;
}
