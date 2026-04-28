using System;
using EB;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class PunchRotation : EZAnimation
{
	// Token: 0x0600010E RID: 270 RVA: 0x000067A4 File Offset: 0x000049A4
	public PunchRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchRotation;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000067B4 File Offset: 0x000049B4
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000067BC File Offset: 0x000049BC
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000111 RID: 273 RVA: 0x000067F4 File Offset: 0x000049F4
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
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x000068C8 File Offset: 0x00004AC8
	public static PunchRotation Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchRotation punchRotation = (PunchRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchRotation);
		punchRotation.Start(sub, mag, dur, delay, startDel, del);
		return punchRotation;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x000068F8 File Offset: 0x00004AF8
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00006960 File Offset: 0x00004B60
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, dur, delay, startDel, del);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00006988 File Offset: 0x00004B88
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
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

	// Token: 0x040000A7 RID: 167
	protected Vector3 start;

	// Token: 0x040000A8 RID: 168
	protected Vector3 magnitude;

	// Token: 0x040000A9 RID: 169
	protected GameObject subject;

	// Token: 0x040000AA RID: 170
	protected Transform subTrans;

	// Token: 0x040000AB RID: 171
	protected Vector3 temp;

	// Token: 0x040000AC RID: 172
	protected float factor;
}
