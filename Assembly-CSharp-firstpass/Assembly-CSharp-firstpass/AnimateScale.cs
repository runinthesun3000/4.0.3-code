using System;
using EB;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class AnimateScale : EZAnimation
{
	// Token: 0x060000F1 RID: 241 RVA: 0x00005CEC File Offset: 0x00003EEC
	public AnimateScale()
	{
		this.type = EZAnimation.ANIM_TYPE.Scale;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00005CFC File Offset: 0x00003EFC
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00005D04 File Offset: 0x00003F04
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.end;
		}
		base._end();
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00005D3C File Offset: 0x00003F3C
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00005D78 File Offset: 0x00003F78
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
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00005E58 File Offset: 0x00004058
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00005E8C File Offset: 0x0000408C
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00005EC0 File Offset: 0x000040C0
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00005EFC File Offset: 0x000040FC
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00005F38 File Offset: 0x00004138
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
			this.Start(sub, parms.mode, sub.transform.localScale, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00006004 File Offset: 0x00004204
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localScale, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00006030 File Offset: 0x00004230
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
			this.delta = Vector3.Scale(this.start, dest) - this.start;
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
		if (this.isRT)
		{
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localScale = this.start;
		}
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000613C File Offset: 0x0000433C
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
		if (this.isRT)
		{
			global::EB.Debug.Log("STARTING ANIM WITH RT", new object[0]);
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
	}

	// Token: 0x04000094 RID: 148
	protected Vector3 start;

	// Token: 0x04000095 RID: 149
	protected Vector3 delta;

	// Token: 0x04000096 RID: 150
	protected Vector3 end;

	// Token: 0x04000097 RID: 151
	protected GameObject subject;

	// Token: 0x04000098 RID: 152
	protected Transform subTrans;

	// Token: 0x04000099 RID: 153
	protected Vector3 temp;

	// Token: 0x0400009A RID: 154
	public bool isRT;
}
