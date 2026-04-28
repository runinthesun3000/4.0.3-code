using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x02000252 RID: 594
public abstract class UITweener : IgnoreTimeScale
{
	// Token: 0x1700027B RID: 635
	// (get) Token: 0x0600114A RID: 4426 RVA: 0x0004D290 File Offset: 0x0004B490
	public float amountPerDelta
	{
		get
		{
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs((this.duration <= 0f) ? 1000f : (1f / this.duration));
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x0600114B RID: 4427 RVA: 0x0004D2F4 File Offset: 0x0004B4F4
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x0600114C RID: 4428 RVA: 0x0004D2FC File Offset: 0x0004B4FC
	public Direction direction
	{
		get
		{
			return (this.mAmountPerDelta >= 0f) ? Direction.Forward : Direction.Reverse;
		}
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x0004D318 File Offset: 0x0004B518
	protected override void OnEnable()
	{
		base.OnEnable();
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x0004D334 File Offset: 0x0004B534
	private void Start()
	{
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
		this.Update();
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0004D350 File Offset: 0x0004B550
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? global::UnityEngine.Time.deltaTime : base.UpdateRealTimeDelta());
		if (global::UnityEngine.Time.realtimeSinceStartup < this.mStartTime)
		{
			return;
		}
		this.mFactor += this.amountPerDelta * num;
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			if (this.onFinished != null)
			{
				this.onFinished(this);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
			}
			if ((this.mFactor == 1f && this.mAmountPerDelta > 0f) || (this.mFactor == 0f && this.mAmountPerDelta < 0f))
			{
				base.enabled = false;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0004D554 File Offset: 0x0004B754
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.57079637f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.57079637f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.28318548f) / 6.28318548f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve == null) ? num : this.animationCurve.Evaluate(num), isFinished);
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0004D6A8 File Offset: 0x0004B8A8
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0004D740 File Offset: 0x0004B940
	public void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		base.enabled = true;
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0004D770 File Offset: 0x0004B970
	public void Reset()
	{
		this.mFactor = ((this.mAmountPerDelta >= 0f) ? 0f : 1f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0004D7B0 File Offset: 0x0004B9B0
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x06001155 RID: 4437
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06001156 RID: 4438 RVA: 0x0004D7F8 File Offset: 0x0004B9F8
	public static T Begin<T>(GameObject go, float duration) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t == null)
		{
			t = go.AddComponent<T>();
		}
		t.duration = duration;
		t.mFactor = 0f;
		t.mAmountPerDelta = Mathf.Abs(t.mAmountPerDelta);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.onFinished = null;
		t.enabled = true;
		return t;
	}

	// Token: 0x04000AAA RID: 2730
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x04000AAB RID: 2731
	public UITweener.Method method;

	// Token: 0x04000AAC RID: 2732
	public UITweener.Style style;

	// Token: 0x04000AAD RID: 2733
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x04000AAE RID: 2734
	public bool ignoreTimeScale = true;

	// Token: 0x04000AAF RID: 2735
	public float delay;

	// Token: 0x04000AB0 RID: 2736
	public float duration = 1f;

	// Token: 0x04000AB1 RID: 2737
	public bool steeperCurves;

	// Token: 0x04000AB2 RID: 2738
	public int tweenGroup;

	// Token: 0x04000AB3 RID: 2739
	public GameObject eventReceiver;

	// Token: 0x04000AB4 RID: 2740
	public string callWhenFinished;

	// Token: 0x04000AB5 RID: 2741
	private float mStartTime;

	// Token: 0x04000AB6 RID: 2742
	private float mDuration;

	// Token: 0x04000AB7 RID: 2743
	private float mAmountPerDelta = 1f;

	// Token: 0x04000AB8 RID: 2744
	private float mFactor;

	// Token: 0x02000253 RID: 595
	public enum Method
	{
		// Token: 0x04000ABA RID: 2746
		Linear,
		// Token: 0x04000ABB RID: 2747
		EaseIn,
		// Token: 0x04000ABC RID: 2748
		EaseOut,
		// Token: 0x04000ABD RID: 2749
		EaseInOut,
		// Token: 0x04000ABE RID: 2750
		BounceIn,
		// Token: 0x04000ABF RID: 2751
		BounceOut
	}

	// Token: 0x02000254 RID: 596
	public enum Style
	{
		// Token: 0x04000AC1 RID: 2753
		Once,
		// Token: 0x04000AC2 RID: 2754
		Loop,
		// Token: 0x04000AC3 RID: 2755
		PingPong
	}
}
