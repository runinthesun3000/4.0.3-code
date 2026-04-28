using System;
using EB;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class AudioEvent : MonoBehaviour
{
	// Token: 0x060001BF RID: 447 RVA: 0x0000A844 File Offset: 0x00008A44
	public bool GetHasAudioClips()
	{
		return this.m_AudioClips != null && 0 != this.m_AudioClips.Length;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000A864 File Offset: 0x00008A64
	public bool PrimeAudioSource(AudioSource audioSource)
	{
		if (!this.GetHasAudioClips())
		{
			global::EB.Debug.LogError(base.name + ": No AudioClips to play!", new object[0]);
			return false;
		}
		if (null == this.m_AudioCategory)
		{
			global::EB.Debug.LogError(base.name + ": No AudioCategory assigned!", new object[0]);
			return false;
		}
		audioSource.clip = null;
		if (this.m_ChanceToNotPlay == 0 || global::UnityEngine.Random.Range(1, 100) > this.m_ChanceToNotPlay)
		{
			int num;
			switch (this.GetSelectMode())
			{
			case AudioEvent.SelectMode.Sequential:
				num = (this.m_LastPlayedAudioClipIndex + 1) % this.m_AudioClips.Length;
				audioSource.clip = this.m_AudioClips[num];
				break;
			case AudioEvent.SelectMode.Random:
				num = global::UnityEngine.Random.Range(0, this.m_AudioClips.Length);
				audioSource.clip = this.m_AudioClips[num];
				break;
			case AudioEvent.SelectMode.RandomNoRepeat:
			{
				num = this.m_LastPlayedAudioClipIndex;
				int num2 = 0;
				do
				{
					num = global::UnityEngine.Random.Range(0, this.m_AudioClips.Length);
					num2++;
				}
				while (num == this.m_LastPlayedAudioClipIndex && num2 < 32);
				audioSource.clip = this.m_AudioClips[num];
				break;
			}
			default:
				global::EB.Debug.LogError(string.Concat(new object[] { base.name, ": Invalid SelectMode ", this.m_SelectMode, " !" }), new object[0]);
				return false;
			}
			this.m_LastPlayedAudioClipIndex = num;
			audioSource.volume = this.SelectVolumeScalar();
			audioSource.pitch = this.SelectPitchScalar();
			audioSource.loop = this.m_Loop;
			audioSource.priority = this.m_Priority;
			audioSource.dopplerLevel = this.m_DopplerLevel;
			audioSource.rolloffMode = this.m_RolloffMode;
			audioSource.minDistance = this.m_MinDistance;
			audioSource.maxDistance = Mathf.Max(this.m_MaxDistance, this.m_MinDistance * 1.01f);
		}
		return true;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000AA50 File Offset: 0x00008C50
	public float GetAudioCategoryVolumeScalar()
	{
		if (null == this.m_AudioCategory)
		{
			return 1f;
		}
		return this.m_AudioCategory.GetVolumeScalar();
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000AA80 File Offset: 0x00008C80
	private AudioEvent.SelectMode GetSelectMode()
	{
		AudioEvent.SelectMode selectMode = AudioEvent.SelectMode.Sequential;
		if (this.m_AudioClips.Length > 1)
		{
			selectMode = this.m_SelectMode;
		}
		return selectMode;
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000AAA8 File Offset: 0x00008CA8
	private float SelectVolumeScalar()
	{
		float num = global::UnityEngine.Random.Range(-Mathf.Abs(this.m_VolumeDBRandomDelta), Mathf.Abs(this.m_VolumeDBRandomDelta));
		return Utilities.VolumeDecibelsToScalar(Mathf.Clamp(this.m_VolumeDB + num, -80f, 0f));
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000AAF0 File Offset: 0x00008CF0
	private float SelectPitchScalar()
	{
		float num = global::UnityEngine.Random.Range(-Mathf.Abs(this.m_PitchSTRandomDelta), Mathf.Abs(this.m_PitchSTRandomDelta));
		return Utilities.PitchSemitonesToScalar(Mathf.Clamp(this.m_PitchST + num, -48f, 48f));
	}

	// Token: 0x04000148 RID: 328
	public AudioClip[] m_AudioClips;

	// Token: 0x04000149 RID: 329
	public AudioEvent.SelectMode m_SelectMode = AudioEvent.SelectMode.RandomNoRepeat;

	// Token: 0x0400014A RID: 330
	public AudioCategory m_AudioCategory;

	// Token: 0x0400014B RID: 331
	[HideInInspector]
	public int m_ChanceToNotPlay;

	// Token: 0x0400014C RID: 332
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x0400014D RID: 333
	[HideInInspector]
	public float m_VolumeDBRandomDelta;

	// Token: 0x0400014E RID: 334
	[HideInInspector]
	public float m_FadeInTime;

	// Token: 0x0400014F RID: 335
	[HideInInspector]
	public float m_FadeOutTime;

	// Token: 0x04000150 RID: 336
	[HideInInspector]
	public float m_PitchST;

	// Token: 0x04000151 RID: 337
	[HideInInspector]
	public float m_PitchSTRandomDelta;

	// Token: 0x04000152 RID: 338
	public bool m_Loop;

	// Token: 0x04000153 RID: 339
	[HideInInspector]
	public int m_Priority = 128;

	// Token: 0x04000154 RID: 340
	[HideInInspector]
	public float m_DopplerLevel;

	// Token: 0x04000155 RID: 341
	[HideInInspector]
	public float m_MinDistance = 1f;

	// Token: 0x04000156 RID: 342
	[HideInInspector]
	public float m_MaxDistance = 10f;

	// Token: 0x04000157 RID: 343
	public AudioRolloffMode m_RolloffMode;

	// Token: 0x04000158 RID: 344
	private int m_LastPlayedAudioClipIndex = -1;

	// Token: 0x0200002E RID: 46
	public enum SelectMode
	{
		// Token: 0x0400015A RID: 346
		Sequential,
		// Token: 0x0400015B RID: 347
		Random,
		// Token: 0x0400015C RID: 348
		RandomNoRepeat
	}
}
