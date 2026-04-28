using System;
using UnityEngine;

// Token: 0x02000236 RID: 566
[AddComponentMenu("NGUI/Internal/Ignore TimeScale Behaviour")]
public class IgnoreTimeScale : MonoBehaviour
{
	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06001044 RID: 4164 RVA: 0x00047CFC File Offset: 0x00045EFC
	public float realTimeDelta
	{
		get
		{
			return this.mTimeDelta;
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00047D04 File Offset: 0x00045F04
	protected virtual void OnEnable()
	{
		this.mTimeStarted = true;
		this.mTimeDelta = 0f;
		this.mTimeStart = Time.realtimeSinceStartup;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00047D24 File Offset: 0x00045F24
	protected float UpdateRealTimeDelta()
	{
		if (this.mTimeStarted)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup - this.mTimeStart;
			this.mActual += Mathf.Max(0f, num);
			this.mTimeDelta = 0.001f * Mathf.Round(this.mActual * 1000f);
			this.mActual -= this.mTimeDelta;
			if (this.mTimeDelta > 1f)
			{
				this.mTimeDelta = 1f;
			}
			this.mTimeStart = realtimeSinceStartup;
		}
		else
		{
			this.mTimeStarted = true;
			this.mTimeStart = Time.realtimeSinceStartup;
			this.mTimeDelta = 0f;
		}
		return this.mTimeDelta;
	}

	// Token: 0x04000A03 RID: 2563
	private float mTimeStart;

	// Token: 0x04000A04 RID: 2564
	private float mTimeDelta;

	// Token: 0x04000A05 RID: 2565
	private float mActual;

	// Token: 0x04000A06 RID: 2566
	private bool mTimeStarted;
}
