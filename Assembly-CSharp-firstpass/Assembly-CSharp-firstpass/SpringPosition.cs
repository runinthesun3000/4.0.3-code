using System;
using UnityEngine;

// Token: 0x02000248 RID: 584
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : IgnoreTimeScale
{
	// Token: 0x06001111 RID: 4369 RVA: 0x0004C460 File Offset: 0x0004A660
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0004C470 File Offset: 0x0004A670
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? Time.deltaTime : base.UpdateRealTimeDelta());
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.position).magnitude)
			{
				this.mTrans.position = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.001f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).magnitude)
			{
				this.mTrans.localPosition = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0004C688 File Offset: 0x0004A888
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.mThreshold = 0f;
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x04000A7B RID: 2683
	public Vector3 target = Vector3.zero;

	// Token: 0x04000A7C RID: 2684
	public float strength = 10f;

	// Token: 0x04000A7D RID: 2685
	public bool worldSpace;

	// Token: 0x04000A7E RID: 2686
	public bool ignoreTimeScale;

	// Token: 0x04000A7F RID: 2687
	public GameObject eventReceiver;

	// Token: 0x04000A80 RID: 2688
	public string callWhenFinished;

	// Token: 0x04000A81 RID: 2689
	public SpringPosition.OnFinished onFinished;

	// Token: 0x04000A82 RID: 2690
	private Transform mTrans;

	// Token: 0x04000A83 RID: 2691
	private float mThreshold;

	// Token: 0x02000317 RID: 791
	// (Invoke) Token: 0x0600163A RID: 5690
	public delegate void OnFinished(SpringPosition spring);
}
