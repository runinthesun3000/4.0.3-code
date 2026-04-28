using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000252 RID: 594
public class BlownManifoldUI : MonoBehaviour
{
	// Token: 0x06000FC2 RID: 4034 RVA: 0x0005EBE8 File Offset: 0x0005CDE8
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x0005EC04 File Offset: 0x0005CE04
	private void Start()
	{
		this.SetupMessage();
		this.ToggleLabels();
		this._dragDriftMessageLbl.text = "ID_UI_RESULTS_DRAG_WIN";
		this._colorBG.color = this._winColor;
		this._dragDriftMessageLbl.color = this._winColor;
		this._stripeBG.color = this._winColor;
		this._topBlur.color = this._winColor;
		this._bottomBlur.color = this._winColor;
		this._dropShadow.color = this._winColor;
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0005ECA0 File Offset: 0x0005CEA0
	private void ToggleLabels()
	{
		this._dragDriftMessageLbl.gameObject.SetActive(true);
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x0005ECB4 File Offset: 0x0005CEB4
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x0005ED2C File Offset: 0x0005CF2C
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x0005EDD4 File Offset: 0x0005CFD4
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

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0005EDF0 File Offset: 0x0005CFF0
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

	// Token: 0x06000FC9 RID: 4041 RVA: 0x0005EF80 File Offset: 0x0005D180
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

	// Token: 0x06000FCA RID: 4042 RVA: 0x0005EF9C File Offset: 0x0005D19C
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

	// Token: 0x06000FCB RID: 4043 RVA: 0x0005EFB8 File Offset: 0x0005D1B8
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x0005EFC4 File Offset: 0x0005D1C4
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

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0005F04C File Offset: 0x0005D24C
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x04000FC3 RID: 4035
	public UILabel _dragDriftMessageLbl;

	// Token: 0x04000FC4 RID: 4036
	public UISprite _greyBG;

	// Token: 0x04000FC5 RID: 4037
	public UISprite _colorBG;

	// Token: 0x04000FC6 RID: 4038
	public UISprite _stripeBG;

	// Token: 0x04000FC7 RID: 4039
	public GameObject _discBG;

	// Token: 0x04000FC8 RID: 4040
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04000FC9 RID: 4041
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04000FCA RID: 4042
	private Vector3 _messageLblOrigScale;

	// Token: 0x04000FCB RID: 4043
	private Vector3 _greyBGOrigScale;

	// Token: 0x04000FCC RID: 4044
	private bool _canSkip;

	// Token: 0x04000FCD RID: 4045
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04000FCE RID: 4046
	public float _letterBoxSlideDelay;

	// Token: 0x04000FCF RID: 4047
	public GameObject _animateScale1;

	// Token: 0x04000FD0 RID: 4048
	public GameObject _animateScale2;

	// Token: 0x04000FD1 RID: 4049
	public GameObject _stampObj;

	// Token: 0x04000FD2 RID: 4050
	public float _animateScale1Delay = 2f;

	// Token: 0x04000FD3 RID: 4051
	public float _animateScale1Duration = 0.5f;

	// Token: 0x04000FD4 RID: 4052
	public float _animateScale2Delay = 2.2f;

	// Token: 0x04000FD5 RID: 4053
	public float _animateScale2Duration = 0.5f;

	// Token: 0x04000FD6 RID: 4054
	public float _stampDelay = 2f;

	// Token: 0x04000FD7 RID: 4055
	public float _flameDelay = 4f;

	// Token: 0x04000FD8 RID: 4056
	public float _flameDuration = 0.5f;

	// Token: 0x04000FD9 RID: 4057
	public float _glowTranslationDelay = 3f;

	// Token: 0x04000FDA RID: 4058
	public float _glowTranslationDuration = 1f;

	// Token: 0x04000FDB RID: 4059
	public Color _failColor = Color.red;

	// Token: 0x04000FDC RID: 4060
	public Color _winColor = Color.green;

	// Token: 0x04000FDD RID: 4061
	public UISlicedSprite _topBlur;

	// Token: 0x04000FDE RID: 4062
	public UISlicedSprite _bottomBlur;

	// Token: 0x04000FDF RID: 4063
	public UISlicedSprite _dropShadow;

	// Token: 0x04000FE0 RID: 4064
	private float _timeScaleOverride;

	// Token: 0x04000FE1 RID: 4065
	private float _waitStartTime;

	// Token: 0x04000FE2 RID: 4066
	private float _waitTimeDuration;
}
