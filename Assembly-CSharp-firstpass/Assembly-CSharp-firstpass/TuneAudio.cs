using System;
using EB;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class TuneAudio : EZAnimation
{
	// Token: 0x0600014F RID: 335 RVA: 0x00008120 File Offset: 0x00006320
	public TuneAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.TuneAudio;
		this.pingPong = false;
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00008138 File Offset: 0x00006338
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00008140 File Offset: 0x00006340
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00008178 File Offset: 0x00006378
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x000081B0 File Offset: 0x000063B0
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
		}
		this.subject.pitch = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00008204 File Offset: 0x00006404
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00008238 File Offset: 0x00006438
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000826C File Offset: 0x0000646C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.subject = (AudioSource)sub.GetComponent(typeof(AudioSource));
		if (this.subject == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(this.subject, parms.mode, parms.floatVal, parms.floatVal2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(this.subject, parms.mode, this.subject.pitch, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00008370 File Offset: 0x00006570
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.pitch, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00008398 File Offset: 0x00006598
	public void Start(AudioSource sub, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = dest;
		}
		else
		{
			this.delta = dest - this.start;
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.Stop(this.subject, this.type, mode == EZAnimation.ANIM_MODE.By);
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subject.pitch = this.start;
		}
	}

	// Token: 0x040000DF RID: 223
	protected float start;

	// Token: 0x040000E0 RID: 224
	protected AudioSource subject;

	// Token: 0x040000E1 RID: 225
	protected float delta;

	// Token: 0x040000E2 RID: 226
	protected float end;
}
