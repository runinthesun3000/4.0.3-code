using System;
using EB;
using UnityEngine;

// Token: 0x02000318 RID: 792
public class LoopingScaleAnimation : MonoBehaviour
{
	// Token: 0x060017DF RID: 6111 RVA: 0x000A4010 File Offset: 0x000A2210
	private void Start()
	{
		this.AnimatePulse(null);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x000A401C File Offset: 0x000A221C
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimatePulse(null);
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000A402C File Offset: 0x000A222C
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x000A4038 File Offset: 0x000A2238
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._growing = true;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x000A406C File Offset: 0x000A226C
	public void TogglePause(bool paused)
	{
		if (paused)
		{
			this.ForceStopAnimation();
		}
		else
		{
			this.StartAnimation();
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000A4088 File Offset: 0x000A2288
	private void AnimatePulse(EZAnimation anim)
	{
		if (!this._animating)
		{
			return;
		}
		this._growing = !this._growing;
		if (this._growing)
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._smallScale, this._largeScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
		else
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._largeScale, this._smallScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000A4144 File Offset: 0x000A2344
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x0400188B RID: 6283
	private EZAnimation.ANIM_MODE _animMode = EZAnimation.ANIM_MODE.FromTo;

	// Token: 0x0400188C RID: 6284
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x0400188D RID: 6285
	public Vector3 _smallScale = new Vector3(0.9f, 0.9f, 0.9f);

	// Token: 0x0400188E RID: 6286
	public Vector3 _largeScale = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x0400188F RID: 6287
	public float _duration = 1f;

	// Token: 0x04001890 RID: 6288
	public float _delay;

	// Token: 0x04001891 RID: 6289
	private bool _growing = true;

	// Token: 0x04001892 RID: 6290
	private bool _animating = true;

	// Token: 0x04001893 RID: 6291
	private AnimateScale _curAnimation;
}
