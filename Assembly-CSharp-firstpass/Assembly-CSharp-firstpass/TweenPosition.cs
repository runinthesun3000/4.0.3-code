using System;
using UnityEngine;

// Token: 0x0200024D RID: 589
[AddComponentMenu("NGUI/Tween/Position")]
public class TweenPosition : UITweener
{
	// Token: 0x17000273 RID: 627
	// (get) Token: 0x0600112E RID: 4398 RVA: 0x0004CBBC File Offset: 0x0004ADBC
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

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x0600112F RID: 4399 RVA: 0x0004CBE4 File Offset: 0x0004ADE4
	// (set) Token: 0x06001130 RID: 4400 RVA: 0x0004CBF4 File Offset: 0x0004ADF4
	public Vector3 position
	{
		get
		{
			return this.cachedTransform.localPosition;
		}
		set
		{
			this.cachedTransform.localPosition = value;
		}
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0004CC04 File Offset: 0x0004AE04
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localPosition = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0004CC40 File Offset: 0x0004AE40
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.from = tweenPosition.position;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x04000A95 RID: 2709
	public Vector3 from;

	// Token: 0x04000A96 RID: 2710
	public Vector3 to;

	// Token: 0x04000A97 RID: 2711
	private Transform mTrans;
}
