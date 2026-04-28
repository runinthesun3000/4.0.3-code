using System;
using EB;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class PunchScale : EZAnimation
{
	// Token: 0x06000106 RID: 262 RVA: 0x000064C8 File Offset: 0x000046C8
	public PunchScale()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchScale;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x000064D8 File Offset: 0x000046D8
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000064E0 File Offset: 0x000046E0
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.start;
		}
		base._end();
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00006518 File Offset: 0x00004718
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.temp.x = this.start.x + EZAnimation.punch(this.magnitude.x, this.factor);
		this.temp.y = this.start.y + EZAnimation.punch(this.magnitude.y, this.factor);
		this.temp.z = this.start.z + EZAnimation.punch(this.magnitude.z, this.factor);
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000065E8 File Offset: 0x000047E8
	public static PunchScale Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchScale punchScale = (PunchScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchScale);
		punchScale.Start(sub, mag, dur, delay, startDel, del);
		return punchScale;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00006618 File Offset: 0x00004818
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localScale, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00006680 File Offset: 0x00004880
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localScale, mag, dur, delay, startDel, del);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000066A8 File Offset: 0x000048A8
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localScale = this.start;
		if (mag.x < 0f)
		{
			mag.x = global::UnityEngine.Random.Range(1f, -mag.x);
		}
		if (mag.y < 0f)
		{
			mag.y = global::UnityEngine.Random.Range(1f, -mag.y);
		}
		if (mag.z < 0f)
		{
			mag.z = global::UnityEngine.Random.Range(1f, -mag.z);
		}
		this.magnitude = mag;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000A1 RID: 161
	protected Vector3 start;

	// Token: 0x040000A2 RID: 162
	protected Vector3 magnitude;

	// Token: 0x040000A3 RID: 163
	protected GameObject subject;

	// Token: 0x040000A4 RID: 164
	protected Transform subTrans;

	// Token: 0x040000A5 RID: 165
	protected Vector3 temp;

	// Token: 0x040000A6 RID: 166
	protected float factor;
}
