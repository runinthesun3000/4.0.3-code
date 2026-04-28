using System;
using EB;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class SmoothCrash : EZAnimation
{
	// Token: 0x0600011E RID: 286 RVA: 0x00006DF4 File Offset: 0x00004FF4
	public SmoothCrash()
	{
		this.type = EZAnimation.ANIM_TYPE.SmoothCrash;
		this.pingPong = false;
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00006E0C File Offset: 0x0000500C
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00006E14 File Offset: 0x00005014
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00006E4C File Offset: 0x0000504C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.invFactor = 1f - this.factor;
		this.factor *= 6.28318548f;
		this.temp.x = this.start.x + Mathf.Sin(this.factor * this.oscillations.x) * this.magnitude.x * this.invFactor;
		this.temp.y = this.start.y + Mathf.Sin(this.factor * this.oscillations.y) * this.magnitude.y * this.invFactor;
		this.temp.z = this.start.z + Mathf.Sin(this.factor * this.oscillations.z) * this.magnitude.z * this.invFactor;
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00006F7C File Offset: 0x0000517C
	public static SmoothCrash Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		SmoothCrash smoothCrash = (SmoothCrash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.SmoothCrash);
		smoothCrash.Start(sub, mag, oscill, dur, delay, startDel, del);
		return smoothCrash;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00006FAC File Offset: 0x000051AC
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.vec2, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0000701C File Offset: 0x0000521C
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00007048 File Offset: 0x00005248
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localPosition = this.start;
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
		if (oscill.x < 0f)
		{
			oscill.x = global::UnityEngine.Random.Range(1f, -oscill.x);
		}
		if (oscill.y < 0f)
		{
			oscill.y = global::UnityEngine.Random.Range(1f, -oscill.y);
		}
		if (oscill.z < 0f)
		{
			oscill.z = global::UnityEngine.Random.Range(1f, -oscill.z);
		}
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000B4 RID: 180
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000B5 RID: 181
	protected Vector3 start;

	// Token: 0x040000B6 RID: 182
	protected Vector3 magnitude;

	// Token: 0x040000B7 RID: 183
	protected Vector3 oscillations;

	// Token: 0x040000B8 RID: 184
	protected GameObject subject;

	// Token: 0x040000B9 RID: 185
	protected Transform subTrans;

	// Token: 0x040000BA RID: 186
	protected Vector3 temp;

	// Token: 0x040000BB RID: 187
	protected float factor;

	// Token: 0x040000BC RID: 188
	protected float invFactor;
}
