using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class AudioEmitter : MonoBehaviour
{
	// Token: 0x0600019E RID: 414 RVA: 0x00009CE4 File Offset: 0x00007EE4
	public void Awake()
	{
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.volume = 1f;
		this.AddAudioSourceTracker(audioSource);
		this.m_FadeTimer = new Timer(0f, true);
		this.m_VolumeScalar = Utilities.VolumeDecibelsToScalar(this.m_InitialVolumeDB);
		this.m_PitchScalar = Utilities.PitchSemitonesToScalar(this.m_InitialPitchST);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00009D4C File Offset: 0x00007F4C
	public void Start()
	{
		if (this.m_PlayAtStart)
		{
			this.Play();
		}
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00009D60 File Offset: 0x00007F60
	public void OnDestroy()
	{
		for (int i = 1; i < this.m_AudioSourceTrackers.Count; i++)
		{
			AudioEmitter.AudioSourceTracker audioSourceTracker = this.m_AudioSourceTrackers[i];
			if (null != audioSourceTracker.m_AudioSource)
			{
				global::UnityEngine.Object.Destroy(audioSourceTracker.m_AudioSource.gameObject);
			}
		}
		this.m_AudioSourceTrackers.Clear();
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00009DC4 File Offset: 0x00007FC4
	public void Update()
	{
		this.UpdateAudioSources();
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00009DCC File Offset: 0x00007FCC
	public void Update(float TimeDelta)
	{
		this.UpdateAudioSources(TimeDelta);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00009DD8 File Offset: 0x00007FD8
	public void SetVolumeScalar(float VolumeScalar)
	{
		this.m_VolumeScalar = AudioControl.SFXLevel * Mathf.Clamp(VolumeScalar, 0.0001f, 1f);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x00009DF8 File Offset: 0x00007FF8
	public void SetVolumeDB(float VolumeDB)
	{
		this.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(VolumeDB));
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x00009E08 File Offset: 0x00008008
	public void SetPitchScalar(float PitchScalar)
	{
		this.m_PitchScalar = Mathf.Clamp(PitchScalar, 0.0625f, 16f);
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x00009E20 File Offset: 0x00008020
	public float PitchScalar
	{
		get
		{
			return this.m_PitchScalar;
		}
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x00009E28 File Offset: 0x00008028
	public void SetPitchST(float PitchST)
	{
		this.SetPitchScalar(Utilities.PitchSemitonesToScalar(PitchST));
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x00009E38 File Offset: 0x00008038
	public bool Play()
	{
		return this.SelectAndPlayAudioClip();
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00009E40 File Offset: 0x00008040
	public bool Play(AudioEvent NewAudioEvent)
	{
		this.m_AudioEvent = NewAudioEvent;
		return this.Play();
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00009E50 File Offset: 0x00008050
	public bool Stop(bool OnlyLoops, bool AllowNativeFadeOut)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			if (null != audioSourceTracker.m_AudioSource && (!OnlyLoops || audioSourceTracker.m_AudioSource.loop))
			{
				if (null != audioSourceTracker.m_AudioEvent && AllowNativeFadeOut && audioSourceTracker.m_AudioEvent.m_FadeOutTime > 0f)
				{
					this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.Out, audioSourceTracker.m_AudioEvent.m_FadeOutTime);
				}
				else
				{
					audioSourceTracker.m_AudioSource.Stop();
				}
			}
		}
		return true;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00009F34 File Offset: 0x00008134
	public bool Stop(bool OnlyLoops)
	{
		return this.Stop(OnlyLoops, true);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00009F40 File Offset: 0x00008140
	public bool Stop()
	{
		return this.Stop(false, true);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00009F4C File Offset: 0x0000814C
	public bool FadeIn(float FadeTime)
	{
		this.SetFade(this.m_FadeTimer, ref this.m_FadeState, AudioEmitter.FadeState.In, FadeTime);
		this.UpdateAudioSources();
		return true;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00009F6C File Offset: 0x0000816C
	public bool FadeOut(float FadeTime)
	{
		this.SetFade(this.m_FadeTimer, ref this.m_FadeState, AudioEmitter.FadeState.Out, FadeTime);
		this.UpdateAudioSources();
		return true;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00009F8C File Offset: 0x0000818C
	public bool GetIsPlaying(AudioEvent TestAudioEvent)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			if (null != audioSourceTracker.m_AudioSource && (AudioListener.pause || audioSourceTracker.m_AudioSource.isPlaying) && (null == TestAudioEvent || (null != audioSourceTracker.m_AudioEvent && TestAudioEvent.GetInstanceID() == audioSourceTracker.m_AudioEvent.GetInstanceID())))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000A054 File Offset: 0x00008254
	public bool GetIsPlaying()
	{
		return this.GetIsPlaying(null);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000A060 File Offset: 0x00008260
	public void Mute(bool DoMute)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			audioSourceTracker.m_AudioSource.mute = DoMute;
		}
		this.m_IsMuted = DoMute;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000A0D4 File Offset: 0x000082D4
	private AudioEmitter.AudioSourceTracker AddAudioSourceTracker(AudioSource AudioSourceToTrack)
	{
		AudioEmitter.AudioSourceTracker audioSourceTracker = new AudioEmitter.AudioSourceTracker();
		audioSourceTracker.m_AudioSource = AudioSourceToTrack;
		audioSourceTracker.m_NativeVolumeScalar = AudioSourceToTrack.volume;
		audioSourceTracker.m_NativePitchScalar = AudioSourceToTrack.pitch;
		this.m_AudioSourceTrackers.Add(audioSourceTracker);
		return audioSourceTracker;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000A114 File Offset: 0x00008314
	private void RemoveAudioSourceTracker(int AudioSourceTrackerIndex)
	{
		this.m_AudioSourceTrackers.RemoveAt(AudioSourceTrackerIndex);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000A124 File Offset: 0x00008324
	private void SetFade(Timer FadeTimer, ref AudioEmitter.FadeState CurrentFadeState, AudioEmitter.FadeState NewFadeState, float FadeTime)
	{
		if (NewFadeState == AudioEmitter.FadeState.None)
		{
			FadeTimer.Elapse();
			CurrentFadeState = AudioEmitter.FadeState.None;
		}
		else
		{
			FadeTime = Mathf.Max(FadeTime, 0.0001f);
			float length = FadeTimer.GetLength();
			float elapsed = FadeTimer.GetElapsed();
			float remaining = FadeTimer.GetRemaining();
			FadeTimer.SetLength(FadeTime);
			if (NewFadeState == AudioEmitter.FadeState.In)
			{
				if (CurrentFadeState == AudioEmitter.FadeState.Out)
				{
					FadeTimer.SetRemaining(elapsed / length * FadeTime);
				}
				else if (CurrentFadeState == AudioEmitter.FadeState.In)
				{
					FadeTimer.SetRemaining(remaining / length * FadeTime);
				}
				else
				{
					FadeTimer.Reset();
				}
				CurrentFadeState = AudioEmitter.FadeState.In;
			}
			else if (NewFadeState == AudioEmitter.FadeState.Out)
			{
				if (CurrentFadeState == AudioEmitter.FadeState.In)
				{
					FadeTimer.SetRemaining(elapsed / length * FadeTime);
				}
				else if (CurrentFadeState == AudioEmitter.FadeState.Out)
				{
					FadeTimer.SetRemaining(remaining / length * FadeTime);
				}
				else
				{
					FadeTimer.Reset();
				}
				CurrentFadeState = AudioEmitter.FadeState.Out;
			}
		}
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000A1FC File Offset: 0x000083FC
	private bool SelectAndPlayAudioClip()
	{
		bool flag = false;
		if (null != this.m_AudioEvent && this.m_AudioEvent.GetHasAudioClips())
		{
			AudioSource audioSource = null;
			AudioEmitter.AudioSourceTracker audioSourceTracker = null;
			switch (this.m_PlayMode)
			{
			case AudioEmitter.PlayMode.Interrupt:
				audioSourceTracker = this.m_AudioSourceTrackers[0];
				audioSourceTracker.m_AudioSource.Stop();
				audioSourceTracker.m_FadeState = AudioEmitter.FadeState.None;
				audioSource = audioSourceTracker.m_AudioSource;
				if (!this.m_AudioEvent.PrimeAudioSource(audioSource))
				{
					global::EB.Debug.LogError(base.name + ":  Failed to prime AudioSource using AudioEvent " + this.m_AudioEvent.name, new object[0]);
				}
				else
				{
					flag = true;
				}
				audioSourceTracker.m_NativeVolumeScalar = audioSource.volume;
				audioSourceTracker.m_NativePitchScalar = audioSource.pitch;
				break;
			case AudioEmitter.PlayMode.Stack:
			case AudioEmitter.PlayMode.Breadcrumb:
			case AudioEmitter.PlayMode.Orphan:
			{
				GameObject gameObject = new GameObject(base.gameObject.name + "_AudioEmitter");
				audioSource = gameObject.AddComponent<AudioSource>();
				if (!this.m_AudioEvent.PrimeAudioSource(audioSource))
				{
					global::EB.Debug.LogError(base.name + ":  Failed to prime AudioSource using AudioEvent " + this.m_AudioEvent.name, new object[0]);
					global::UnityEngine.Object.Destroy(gameObject);
				}
				else if (null == audioSource.clip)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					audioSource.volume = this.m_AudioEvent.m_AudioCategory.GetVolumeScalar();
					if (this.m_PlayMode != AudioEmitter.PlayMode.Orphan)
					{
						audioSourceTracker = this.AddAudioSourceTracker(audioSource);
					}
					if (this.m_PlayMode == AudioEmitter.PlayMode.Stack)
					{
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.localPosition = Vector3.zero;
					}
					else
					{
						gameObject.transform.Translate(base.transform.position, Space.World);
					}
					flag = true;
				}
				break;
			}
			default:
				global::EB.Debug.LogError("Invalid SourceMode " + this.m_PlayMode + " !", new object[0]);
				break;
			}
			if (flag && null != audioSource.clip)
			{
				if (this.m_PlayMode == AudioEmitter.PlayMode.Orphan)
				{
					AudioSource audioSource2 = audioSource;
					float volume = audioSource2.volume;
					float volumeScalar = this.m_VolumeScalar;
					audioSource.volume = volumeScalar;
					audioSource2.volume = volume * volumeScalar;
					audioSource.Play();
					global::UnityEngine.Object.Destroy(audioSource.gameObject, audioSource.clip.length);
				}
				else
				{
					audioSourceTracker.m_AudioEvent = this.m_AudioEvent;
					if (this.m_AudioEvent.m_FadeInTime > 0f)
					{
						this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.In, this.m_AudioEvent.m_FadeInTime);
					}
					else
					{
						this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.None, this.m_AudioEvent.m_FadeInTime);
					}
					float fadeVolumeScalar = AudioEmitter.GetFadeVolumeScalar(this.m_FadeState, this.m_FadeTimer);
					float fadeVolumeScalar2 = AudioEmitter.GetFadeVolumeScalar(audioSourceTracker.m_FadeState, audioSourceTracker.m_FadeTimer);
					audioSource.volume = this.m_VolumeScalar * audioSourceTracker.m_NativeVolumeScalar * audioSourceTracker.m_AudioEvent.GetAudioCategoryVolumeScalar() * fadeVolumeScalar * fadeVolumeScalar2;
					audioSource.pitch = this.m_PitchScalar * audioSourceTracker.m_NativePitchScalar;
					audioSource.mute = this.m_IsMuted;
					audioSource.Play();
				}
			}
		}
		return flag;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000A534 File Offset: 0x00008734
	private static float GetFadeVolumeScalar(AudioEmitter.FadeState FadeState, Timer FadeTimer)
	{
		float num = 1f;
		switch (FadeState)
		{
		case AudioEmitter.FadeState.None:
			num = 1f;
			break;
		case AudioEmitter.FadeState.In:
			num = FadeTimer.GetElapsedRatio();
			break;
		case AudioEmitter.FadeState.Out:
			num = FadeTimer.GetRemainingRatio();
			break;
		}
		return num;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000A584 File Offset: 0x00008784
	private void HousecleanAudioSources()
	{
		for (int i = this.m_AudioSourceTrackers.Count - 1; i > 0; i--)
		{
			AudioEmitter.AudioSourceTracker audioSourceTracker = this.m_AudioSourceTrackers[i];
			if (null != audioSourceTracker.m_AudioSource && !AudioListener.pause && !audioSourceTracker.m_AudioSource.isPlaying)
			{
				global::UnityEngine.Object.Destroy(audioSourceTracker.m_AudioSource.gameObject);
				audioSourceTracker.m_AudioSource = null;
			}
			if (null == audioSourceTracker.m_AudioSource)
			{
				this.RemoveAudioSourceTracker(i);
			}
		}
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000A618 File Offset: 0x00008818
	private void UpdateAudioSources(float TimeDelta)
	{
		if (this.m_FadeTimer == null)
		{
			global::EB.Debug.Log("FADE TIMER NULL)", new object[0]);
			return;
		}
		this.HousecleanAudioSources();
		this.m_FadeTimer.Update(TimeDelta);
		float fadeVolumeScalar = AudioEmitter.GetFadeVolumeScalar(this.m_FadeState, this.m_FadeTimer);
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			audioSourceTracker.m_FadeTimer.Update(TimeDelta);
			float fadeVolumeScalar2 = AudioEmitter.GetFadeVolumeScalar(audioSourceTracker.m_FadeState, audioSourceTracker.m_FadeTimer);
			audioSourceTracker.m_AudioSource.volume = this.m_VolumeScalar * audioSourceTracker.m_NativeVolumeScalar * fadeVolumeScalar * fadeVolumeScalar2;
			if (null != audioSourceTracker.m_AudioEvent)
			{
				audioSourceTracker.m_AudioSource.volume *= audioSourceTracker.m_AudioEvent.GetAudioCategoryVolumeScalar();
			}
			audioSourceTracker.m_AudioSource.mute = this.m_IsMuted;
			if (audioSourceTracker.m_FadeState == AudioEmitter.FadeState.Out && audioSourceTracker.m_FadeTimer.GetIsElapsed())
			{
				audioSourceTracker.m_AudioSource.Stop();
				audioSourceTracker.m_FadeState = AudioEmitter.FadeState.None;
			}
			audioSourceTracker.m_AudioSource.pitch = this.m_PitchScalar * audioSourceTracker.m_NativePitchScalar;
		}
		if (this.m_FadeState == AudioEmitter.FadeState.Out && this.m_FadeTimer.GetIsElapsed())
		{
			this.Stop(false, false);
			this.m_FadeState = AudioEmitter.FadeState.None;
		}
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000A7A4 File Offset: 0x000089A4
	private void UpdateAudioSources()
	{
		this.UpdateAudioSources(global::UnityEngine.Time.deltaTime);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000A7B4 File Offset: 0x000089B4
	private void OnClick()
	{
		if (!this.IgnoreOnClickMessages)
		{
			this.Play();
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060001BB RID: 443 RVA: 0x0000A7C8 File Offset: 0x000089C8
	// (set) Token: 0x060001BC RID: 444 RVA: 0x0000A7D0 File Offset: 0x000089D0
	public bool IgnoreOnClickMessages { get; set; }

	// Token: 0x0400012C RID: 300
	private const string s_ClonedAudioSourceGameObjectNameSuffix = "_AudioEmitter";

	// Token: 0x0400012D RID: 301
	public bool m_PlayAtStart;

	// Token: 0x0400012E RID: 302
	public AudioEvent m_AudioEvent;

	// Token: 0x0400012F RID: 303
	public AudioEmitter.PlayMode m_PlayMode;

	// Token: 0x04000130 RID: 304
	[HideInInspector]
	public float m_InitialVolumeDB;

	// Token: 0x04000131 RID: 305
	[HideInInspector]
	public float m_InitialPitchST;

	// Token: 0x04000132 RID: 306
	private float m_VolumeScalar = 1f;

	// Token: 0x04000133 RID: 307
	private float m_PitchScalar = 1f;

	// Token: 0x04000134 RID: 308
	private List<AudioEmitter.AudioSourceTracker> m_AudioSourceTrackers = new List<AudioEmitter.AudioSourceTracker>();

	// Token: 0x04000135 RID: 309
	private Timer m_FadeTimer;

	// Token: 0x04000136 RID: 310
	private AudioEmitter.FadeState m_FadeState;

	// Token: 0x04000137 RID: 311
	private bool m_IsMuted;

	// Token: 0x0200002A RID: 42
	public enum PlayMode
	{
		// Token: 0x0400013A RID: 314
		Interrupt,
		// Token: 0x0400013B RID: 315
		Stack,
		// Token: 0x0400013C RID: 316
		Breadcrumb,
		// Token: 0x0400013D RID: 317
		Orphan
	}

	// Token: 0x0200002B RID: 43
	public enum FadeState
	{
		// Token: 0x0400013F RID: 319
		None,
		// Token: 0x04000140 RID: 320
		In,
		// Token: 0x04000141 RID: 321
		Out
	}

	// Token: 0x0200002C RID: 44
	private class AudioSourceTracker
	{
		// Token: 0x04000142 RID: 322
		public AudioEvent m_AudioEvent;

		// Token: 0x04000143 RID: 323
		public AudioSource m_AudioSource;

		// Token: 0x04000144 RID: 324
		public float m_NativeVolumeScalar = 1f;

		// Token: 0x04000145 RID: 325
		public float m_NativePitchScalar = 1f;

		// Token: 0x04000146 RID: 326
		public Timer m_FadeTimer = new Timer(0f, true);

		// Token: 0x04000147 RID: 327
		public AudioEmitter.FadeState m_FadeState;
	}
}
