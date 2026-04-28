using System;
using EB;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class AnimatePosition : EZAnimation
{
	// Token: 0x060000E4 RID: 228 RVA: 0x00005814 File Offset: 0x00003A14
	public AnimatePosition()
	{
		this.type = EZAnimation.ANIM_TYPE.Translate;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00005824 File Offset: 0x00003A24
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x0000582C File Offset: 0x00003A2C
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.end;
		}
		base._end();
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00005864 File Offset: 0x00003A64
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000058A0 File Offset: 0x00003AA0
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00005980 File Offset: 0x00003B80
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x000059B4 File Offset: 0x00003BB4
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000059E8 File Offset: 0x00003BE8
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00005A24 File Offset: 0x00003C24
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00005A5C File Offset: 0x00003C5C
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
			this.Start(sub, parms.mode, sub.transform.localPosition, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00005B28 File Offset: 0x00003D28
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localPosition, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00005B54 File Offset: 0x00003D54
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
			this.subTrans.localPosition = this.start;
		}
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00005C4C File Offset: 0x00003E4C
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
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
	}

	// Token: 0x0400008D RID: 141
	protected Vector3 start;

	// Token: 0x0400008E RID: 142
	protected Vector3 delta;

	// Token: 0x0400008F RID: 143
	protected Vector3 end;

	// Token: 0x04000090 RID: 144
	protected GameObject subject;

	// Token: 0x04000091 RID: 145
	protected Transform subTrans;

	// Token: 0x04000092 RID: 146
	protected Vector3 temp;

	// Token: 0x04000093 RID: 147
	public bool isRT;
}
