using System;
using EB;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class RunAnimClip : EZAnimation
{
	// Token: 0x0600013E RID: 318 RVA: 0x00007B40 File Offset: 0x00005D40
	public RunAnimClip()
	{
		this.type = EZAnimation.ANIM_TYPE.AnimClip;
		this.pingPong = false;
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00007B60 File Offset: 0x00005D60
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00007B68 File Offset: 0x00005D68
	public override bool Step(float timeDelta)
	{
		if (this.subject == null || this.subject.animation == null)
		{
			this._end();
			return false;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			timeDelta -= timeDelta + this.wait;
		}
		if (!this.playedYet)
		{
			if (this.duration == 0f && this.blending == 0f)
			{
				this.subject.animation.Play(this.m_clip);
			}
			else
			{
				this.subject.animation.Blend(this.m_clip, this.blending, this.duration);
			}
			this.playedYet = true;
			return true;
		}
		AnimationState animationState = this.subject.animation[this.m_clip];
		if (animationState == null || !animationState.enabled || animationState.normalizedTime >= 0.99f)
		{
			this._end();
			return false;
		}
		return true;
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00007CA0 File Offset: 0x00005EA0
	protected override void DoAnim()
	{
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00007CA4 File Offset: 0x00005EA4
	public static RunAnimClip Do(GameObject sub, string clip, float blend, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		RunAnimClip runAnimClip = (RunAnimClip)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.AnimClip);
		runAnimClip.Start(sub, clip, blend, dur, delay, startDel, del);
		return runAnimClip;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00007CD4 File Offset: 0x00005ED4
	public override bool Start(GameObject sub, AnimParams parms)
	{
		if (sub == null || sub.animation == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, parms.strVal, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00007D58 File Offset: 0x00005F58
	public void Start(GameObject sub, string clip, float blend, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		if (sub == null || sub.animation == null)
		{
			return;
		}
		this.playedYet = false;
		this.subject = sub;
		this.m_clip = clip;
		this.blending = blend;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000D6 RID: 214
	protected GameObject subject;

	// Token: 0x040000D7 RID: 215
	protected string m_clip;

	// Token: 0x040000D8 RID: 216
	protected bool waitForClip = true;

	// Token: 0x040000D9 RID: 217
	protected bool playedYet;

	// Token: 0x040000DA RID: 218
	protected float blending;
}
