using System;
using UnityEngine;

// Token: 0x02000249 RID: 585
[AddComponentMenu("NGUI/Tween/Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06001115 RID: 4373 RVA: 0x0004C704 File Offset: 0x0004A904
	// (set) Token: 0x06001116 RID: 4374 RVA: 0x0004C750 File Offset: 0x0004A950
	public float alpha
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.alpha;
			}
			if (this.mPanel != null)
			{
				return this.mPanel.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.alpha = value;
			}
			else if (this.mPanel != null)
			{
				this.mPanel.alpha = value;
			}
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0004C79C File Offset: 0x0004A99C
	private void Awake()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		if (this.mPanel == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x0004C7C8 File Offset: 0x0004A9C8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.alpha = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x0004C7E4 File Offset: 0x0004A9E4
	public static TweenAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration);
		tweenAlpha.from = tweenAlpha.alpha;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x04000A84 RID: 2692
	public float from = 1f;

	// Token: 0x04000A85 RID: 2693
	public float to = 1f;

	// Token: 0x04000A86 RID: 2694
	private Transform mTrans;

	// Token: 0x04000A87 RID: 2695
	private UIWidget mWidget;

	// Token: 0x04000A88 RID: 2696
	private UIPanel mPanel;
}
