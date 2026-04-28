using System;
using UnityEngine;

// Token: 0x0200024F RID: 591
[AddComponentMenu("NGUI/Tween/Scale")]
public class TweenScale : UITweener
{
	// Token: 0x17000277 RID: 631
	// (get) Token: 0x0600113A RID: 4410 RVA: 0x0004CD84 File Offset: 0x0004AF84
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

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x0600113B RID: 4411 RVA: 0x0004CDAC File Offset: 0x0004AFAC
	// (set) Token: 0x0600113C RID: 4412 RVA: 0x0004CDBC File Offset: 0x0004AFBC
	public Vector3 scale
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0004CDCC File Offset: 0x0004AFCC
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localScale = this.from * (1f - factor) + this.to * factor;
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x0004CE5C File Offset: 0x0004B05C
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration);
		tweenScale.from = tweenScale.scale;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x04000A9B RID: 2715
	public Vector3 from = Vector3.one;

	// Token: 0x04000A9C RID: 2716
	public Vector3 to = Vector3.one;

	// Token: 0x04000A9D RID: 2717
	public bool updateTable;

	// Token: 0x04000A9E RID: 2718
	private Transform mTrans;

	// Token: 0x04000A9F RID: 2719
	private UITable mTable;
}
