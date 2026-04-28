using System;
using EB;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class CrashRotation : EZAnimation
{
	// Token: 0x0600012E RID: 302 RVA: 0x000074E4 File Offset: 0x000056E4
	public CrashRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.CrashRotation;
		this.pingPong = false;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000074FC File Offset: 0x000056FC
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00007504 File Offset: 0x00005704
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000753C File Offset: 0x0000573C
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
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00007670 File Offset: 0x00005870
	public static CrashRotation Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		CrashRotation crashRotation = (CrashRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.CrashRotation);
		crashRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return crashRotation;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x000076A0 File Offset: 0x000058A0
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.vec2, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00007710 File Offset: 0x00005910
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000773C File Offset: 0x0000593C
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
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
		this.magnitude = mag;
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000C5 RID: 197
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000C6 RID: 198
	protected Vector3 start;

	// Token: 0x040000C7 RID: 199
	protected Vector3 magnitude;

	// Token: 0x040000C8 RID: 200
	protected Vector3 oscillations;

	// Token: 0x040000C9 RID: 201
	protected GameObject subject;

	// Token: 0x040000CA RID: 202
	protected Transform subTrans;

	// Token: 0x040000CB RID: 203
	protected Vector3 temp;

	// Token: 0x040000CC RID: 204
	protected float factor;

	// Token: 0x040000CD RID: 205
	protected float invFactor;
}
