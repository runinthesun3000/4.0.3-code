using System;
using UnityEngine;

// Token: 0x02000246 RID: 582
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x0600110B RID: 4363 RVA: 0x0004C268 File Offset: 0x0004A468
	private void Awake()
	{
		this._widget = base.GetComponent<UIWidget>();
		this._panel = base.GetComponent<UIPanel>();
		if (this._widget != null)
		{
			this._widget.alpha = this._fromAlpha;
		}
		if (this._panel != null)
		{
			this._panel.alpha = this._fromAlpha;
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0004C2D4 File Offset: 0x0004A4D4
	private void Update()
	{
		if (!this._animate)
		{
			return;
		}
		if (this._startDelay > 0f && this._curDelayedTime < this._startDelay)
		{
			this._curDelayedTime += Time.deltaTime;
			return;
		}
		float num = Mathf.Clamp01(Mathf.Lerp(this._fromAlpha, this._toAlpha, this._curTime / this._duration));
		if (this._widget != null)
		{
			this._widget.alpha = num;
		}
		if (this._panel != null)
		{
			this._panel.alpha = num;
		}
		if (num == this._toAlpha)
		{
			if (this._totalLoopAnimation == 0f && !this._infinit)
			{
				this._animate = false;
			}
			else
			{
				if (!this._infinit)
				{
					this._totalLoopAnimation -= 1f;
				}
				this._curTime = 0f;
				float toAlpha = this._toAlpha;
				this._toAlpha = this._fromAlpha;
				this._fromAlpha = toAlpha;
			}
		}
		this._curTime += Time.deltaTime;
	}

	// Token: 0x04000A6E RID: 2670
	public float _fromAlpha = 1f;

	// Token: 0x04000A6F RID: 2671
	public float _toAlpha = 1f;

	// Token: 0x04000A70 RID: 2672
	public float _duration = 1f;

	// Token: 0x04000A71 RID: 2673
	public float _startDelay;

	// Token: 0x04000A72 RID: 2674
	public float _totalLoopAnimation;

	// Token: 0x04000A73 RID: 2675
	public bool _infinit;

	// Token: 0x04000A74 RID: 2676
	private bool _animate = true;

	// Token: 0x04000A75 RID: 2677
	private UIWidget _widget;

	// Token: 0x04000A76 RID: 2678
	private UIPanel _panel;

	// Token: 0x04000A77 RID: 2679
	private float _curTime;

	// Token: 0x04000A78 RID: 2680
	private float _curDelayedTime;
}
