using System;
using UnityEngine;

// Token: 0x02000250 RID: 592
[AddComponentMenu("NGUI/Tween/Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x06001140 RID: 4416 RVA: 0x0004CEAC File Offset: 0x0004B0AC
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0004D074 File Offset: 0x0004B274
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0004D080 File Offset: 0x0004B280
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x04000AA0 RID: 2720
	public Transform from;

	// Token: 0x04000AA1 RID: 2721
	public Transform to;

	// Token: 0x04000AA2 RID: 2722
	public bool parentWhenFinished;

	// Token: 0x04000AA3 RID: 2723
	private Transform mTrans;

	// Token: 0x04000AA4 RID: 2724
	private Vector3 mPos;

	// Token: 0x04000AA5 RID: 2725
	private Quaternion mRot;

	// Token: 0x04000AA6 RID: 2726
	private Vector3 mScale;
}
