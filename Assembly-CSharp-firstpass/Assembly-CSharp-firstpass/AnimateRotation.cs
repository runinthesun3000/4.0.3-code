using System;
using EB;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class AnimateRotation : EZAnimation
{
	// Token: 0x060000D9 RID: 217 RVA: 0x000053B8 File Offset: 0x000035B8
	public AnimateRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.Rotate;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000053C8 File Offset: 0x000035C8
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x000053D0 File Offset: 0x000035D0
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.end;
		}
		base._end();
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005408 File Offset: 0x00003608
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00005444 File Offset: 0x00003644
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.temp.x = this.interpolator(this.timeElapsed, this.start.x, this.delta.x, this.interval);
		this.temp.y = this.interpolator(this.timeElapsed, this.start.y, this.delta.y, this.interval);
		this.temp.z = this.interpolator(this.timeElapsed, this.start.z, this.delta.z, this.interval);
		this.subTrans.localEulerAngles = this.temp;
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005524 File Offset: 0x00003724
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00005558 File Offset: 0x00003758
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x0000558C File Offset: 0x0000378C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(sub, parms.mode, parms.vec, parms.vec2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(sub, parms.mode, sub.transform.localEulerAngles, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00005658 File Offset: 0x00003858
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localEulerAngles, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00005684 File Offset: 0x00003884
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		if (sub == null)
		{
			return;
		}
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = dest;
		}
		else
		{
			this.delta = new Vector3(dest.x - this.start.x, dest.y - this.start.y, dest.z - this.start.z);
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localEulerAngles = this.start;
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00005790 File Offset: 0x00003990
	public void Start()
	{
		if (this.subject == null)
		{
			return;
		}
		this.direction = 1f;
		this.timeElapsed = 0f;
		this.wait = this.m_wait;
		if (this.m_mode == EZAnimation.ANIM_MODE.By)
		{
			this.start = this.subject.transform.localEulerAngles;
			this.end = this.start + this.delta;
		}
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04000087 RID: 135
	protected Vector3 start;

	// Token: 0x04000088 RID: 136
	protected Vector3 delta;

	// Token: 0x04000089 RID: 137
	protected Vector3 end;

	// Token: 0x0400008A RID: 138
	protected GameObject subject;

	// Token: 0x0400008B RID: 139
	protected Transform subTrans;

	// Token: 0x0400008C RID: 140
	protected Vector3 temp;
}
