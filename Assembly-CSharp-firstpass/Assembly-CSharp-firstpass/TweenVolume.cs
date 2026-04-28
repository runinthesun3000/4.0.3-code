using System;
using EB;
using UnityEngine;

// Token: 0x02000251 RID: 593
[AddComponentMenu("NGUI/Tween/Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x17000279 RID: 633
	// (get) Token: 0x06001144 RID: 4420 RVA: 0x0004D0D8 File Offset: 0x0004B2D8
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.audio;
				if (this.mSource == null)
				{
					this.mSource = base.GetComponentInChildren<AudioSource>();
					if (this.mSource == null)
					{
						global::EB.Debug.LogError("TweenVolume needs an AudioSource to work with", new object[] { this });
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06001145 RID: 4421 RVA: 0x0004D154 File Offset: 0x0004B354
	// (set) Token: 0x06001146 RID: 4422 RVA: 0x0004D164 File Offset: 0x0004B364
	public float volume
	{
		get
		{
			return this.audioSource.volume;
		}
		set
		{
			this.audioSource.volume = value;
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0004D174 File Offset: 0x0004B374
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.volume = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = this.mSource.volume > 0.01f;
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x0004D1BC File Offset: 0x0004B3BC
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration);
		tweenVolume.from = tweenVolume.volume;
		tweenVolume.to = targetVolume;
		if (duration <= 0f)
		{
			tweenVolume.Sample(1f, true);
			tweenVolume.enabled = false;
		}
		return tweenVolume;
	}

	// Token: 0x04000AA7 RID: 2727
	public float from;

	// Token: 0x04000AA8 RID: 2728
	public float to = 1f;

	// Token: 0x04000AA9 RID: 2729
	private AudioSource mSource;
}
