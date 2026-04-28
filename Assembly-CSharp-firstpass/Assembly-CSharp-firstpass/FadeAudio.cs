using System;
using EB;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class FadeAudio : EZAnimation
{
	// Token: 0x06000145 RID: 325 RVA: 0x00007DD0 File Offset: 0x00005FD0
	public FadeAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.FadeAudio;
		this.pingPong = false;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007DE8 File Offset: 0x00005FE8
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00007DF0 File Offset: 0x00005FF0
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00007E28 File Offset: 0x00006028
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00007E60 File Offset: 0x00006060
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
		}
		this.subject.volume = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00007EB4 File Offset: 0x000060B4
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00007EE8 File Offset: 0x000060E8
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00007F1C File Offset: 0x0000611C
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
			this.Start(this.subject, parms.mode, this.subject.volume, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00008020 File Offset: 0x00006220
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.volume, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00008048 File Offset: 0x00006248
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
			this.subject.volume = this.start;
		}
	}

	// Token: 0x040000DB RID: 219
	protected float start;

	// Token: 0x040000DC RID: 220
	protected AudioSource subject;

	// Token: 0x040000DD RID: 221
	protected float delta;

	// Token: 0x040000DE RID: 222
	protected float end;
}
