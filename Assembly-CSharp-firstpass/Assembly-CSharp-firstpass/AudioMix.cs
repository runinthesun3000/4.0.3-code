using System;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class AudioMix : MonoBehaviour
{
	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B374 File Offset: 0x00009574
	// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000B37C File Offset: 0x0000957C
	public bool ActivateAtStart
	{
		get
		{
			return this.m_ActivateAtStart;
		}
		set
		{
			this.m_ActivateAtStart = value;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B388 File Offset: 0x00009588
	// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B390 File Offset: 0x00009590
	public AudioCategory[] AudioCategories
	{
		get
		{
			return this.m_AudioCategories;
		}
		set
		{
			this.m_AudioCategories = value;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B39C File Offset: 0x0000959C
	// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B3A4 File Offset: 0x000095A4
	public float VolumeDB
	{
		get
		{
			return this.m_VolumeDB;
		}
		set
		{
			this.m_VolumeDB = value;
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B3B0 File Offset: 0x000095B0
	// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B3B8 File Offset: 0x000095B8
	public int Priority
	{
		get
		{
			return this.m_Priority;
		}
		set
		{
			this.m_Priority = value;
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B3C4 File Offset: 0x000095C4
	// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000B3CC File Offset: 0x000095CC
	public float FadeInTime
	{
		get
		{
			return this.m_FadeInTime;
		}
		set
		{
			this.m_FadeInTime = value;
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000B3D8 File Offset: 0x000095D8
	// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000B3E0 File Offset: 0x000095E0
	public float FadeOutTime
	{
		get
		{
			return this.m_FadeOutTime;
		}
		set
		{
			this.m_FadeOutTime = value;
		}
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000B3EC File Offset: 0x000095EC
	public void Awake()
	{
		AudioMixer.SetUpAudioMixerGameObject();
		this.m_Priority = Mathf.Clamp(this.m_Priority, 0, 255);
		this.m_FadeInTime = Mathf.Max(new float[] { this.m_FadeInTime, 0f, this.m_FadeInTime });
		this.m_FadeOutTime = Mathf.Max(new float[] { this.m_FadeOutTime, 0f, this.m_FadeOutTime });
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000B45C File Offset: 0x0000965C
	public void Start()
	{
		if (this.m_ActivateAtStart)
		{
			AudioMix audioMix = this;
			Messenger<AudioMix>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "ActivateAudioMix", ref audioMix);
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000B488 File Offset: 0x00009688
	public void OnDestroy()
	{
		if (AudioMixer.Exists())
		{
			AudioMix audioMix = this;
			bool flag = true;
			Messenger<AudioMix, bool>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "DeactivateAudioMix", ref audioMix, ref flag);
		}
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000B4B8 File Offset: 0x000096B8
	public void Activate()
	{
		this.m_ReferenceCount++;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000B4C8 File Offset: 0x000096C8
	public void Deactivate(bool Force)
	{
		if (Force)
		{
			this.m_ReferenceCount = 1;
		}
		if (this.m_ReferenceCount > 0)
		{
			this.m_ReferenceCount--;
		}
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000B4F4 File Offset: 0x000096F4
	public bool GetIsActive()
	{
		return this.m_ReferenceCount > 0;
	}

	// Token: 0x04000170 RID: 368
	public bool m_ActivateAtStart = true;

	// Token: 0x04000171 RID: 369
	public AudioCategory[] m_AudioCategories;

	// Token: 0x04000172 RID: 370
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x04000173 RID: 371
	[HideInInspector]
	public int m_Priority = 128;

	// Token: 0x04000174 RID: 372
	public float m_FadeInTime;

	// Token: 0x04000175 RID: 373
	public float m_FadeOutTime;

	// Token: 0x04000176 RID: 374
	private int m_ReferenceCount;
}
