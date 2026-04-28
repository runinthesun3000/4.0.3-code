using System;
using UnityEngine;

// Token: 0x0200024E RID: 590
[AddComponentMenu("NGUI/Tween/Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06001134 RID: 4404 RVA: 0x0004CC90 File Offset: 0x0004AE90
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06001135 RID: 4405 RVA: 0x0004CCB8 File Offset: 0x0004AEB8
	// (set) Token: 0x06001136 RID: 4406 RVA: 0x0004CCC8 File Offset: 0x0004AEC8
	public Quaternion rotation
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x0004CCD8 File Offset: 0x0004AED8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localRotation = Quaternion.Slerp(Quaternion.Euler(this.from), Quaternion.Euler(this.to), factor);
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0004CD0C File Offset: 0x0004AF0C
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration);
		tweenRotation.from = tweenRotation.rotation.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x04000A98 RID: 2712
	public Vector3 from;

	// Token: 0x04000A99 RID: 2713
	public Vector3 to;

	// Token: 0x04000A9A RID: 2714
	private Transform mTrans;
}
