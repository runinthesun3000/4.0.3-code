using System;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class AudioJukebox : MonoBehaviour
{
	// Token: 0x060001C6 RID: 454 RVA: 0x0000AB88 File Offset: 0x00008D88
	public void Awake()
	{
		GlobalSettings.SetUpGlobalGameSettingsGameObject();
		this.m_AudioEmitters[0] = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitters[0].m_AudioEvent = this.m_AudioEvent;
		this.m_AudioEmitters[1] = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitters[1].m_AudioEvent = this.m_AudioEvent;
		this.m_AudioEmitters[0].Stop();
		this.m_AudioEmitters[1].Stop();
		this.m_CurrentAudioEmitterID = 0;
		this.m_CycleTimer = new Timer(this.m_CycleTime, true);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000AC1C File Offset: 0x00008E1C
	public void Start()
	{
		if (this.m_IsForMusic)
		{
			bool flag = false;
			Messenger<bool>.Broadcast(GlobalSettings.GetGlobalSettingsGameObject(), "GetIsMusicMuted", ref flag);
			this.Mute(flag);
		}
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000AC50 File Offset: 0x00008E50
	public void OnEnable()
	{
		Messenger.AddListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger<bool, bool>.AddListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
		Messenger<AudioEvent>.AddListener(base.gameObject, "SetAudioJukeboxAudioEvent", new Callback<AudioEvent>(this.OnSetAudioJukeboxAudioEvent));
		Messenger.AddListener(base.gameObject, "SetAudioJukeboxAudioEventNull", new Callback(this.OnSetAudioJukeboxAudioEventNull));
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000ACD0 File Offset: 0x00008ED0
	public void OnDisable()
	{
		Messenger.RemoveListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger<bool, bool>.RemoveListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
		Messenger<AudioEvent>.RemoveListener(base.gameObject, "SetAudioJukeboxAudioEvent", new Callback<AudioEvent>(this.OnSetAudioJukeboxAudioEvent));
		Messenger.RemoveListener(base.gameObject, "SetAudioJukeboxAudioEventNull", new Callback(this.OnSetAudioJukeboxAudioEventNull));
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000AD50 File Offset: 0x00008F50
	public void Update()
	{
		if (!this._paused)
		{
			this.m_CycleTimer.Update();
			if (this.m_CycleTimer.GetIsElapsed())
			{
				this.PlayNewAudioClip();
				this.m_CycleTimer.Reset();
			}
		}
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000AD8C File Offset: 0x00008F8C
	private void OnRestart()
	{
		this._paused = false;
		this.SetAudioEvent(this.m_AudioEvent);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000ADA4 File Offset: 0x00008FA4
	private void OnMuteAudioJukebox(ref bool DoMute, ref bool OnlyIfIsForMusic)
	{
		if (!OnlyIfIsForMusic || this.m_IsForMusic)
		{
			this.Mute(DoMute);
		}
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000ADC0 File Offset: 0x00008FC0
	private void OnSetAudioJukeboxAudioEventNull()
	{
		this.SetAudioEvent(null);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000ADCC File Offset: 0x00008FCC
	private void OnSetAudioJukeboxAudioEvent(ref AudioEvent AudioEvent)
	{
		this.SetAudioEvent(AudioEvent);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000ADD8 File Offset: 0x00008FD8
	private void Mute(bool DoMute)
	{
		this.m_AudioEmitters[0].Mute(DoMute);
		this.m_AudioEmitters[1].Mute(DoMute);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000ADF8 File Offset: 0x00008FF8
	private void SetAudioEvent(AudioEvent AudioEvent)
	{
		this.m_AudioEmitters[0].m_AudioEvent = AudioEvent;
		this.m_AudioEmitters[1].m_AudioEvent = AudioEvent;
		this.PlayNewAudioClip();
		this.m_CycleTimer.Reset();
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000AE28 File Offset: 0x00009028
	private void PlayNewAudioClip()
	{
		this.FadeOutCurrentAudioEmitter(this.m_FadeOutTime);
		this.m_CurrentAudioEmitterID = ((this.m_CurrentAudioEmitterID != 0) ? 0 : 1);
		this.m_AudioEmitters[this.m_CurrentAudioEmitterID].Play();
		this.m_AudioEmitters[this.m_CurrentAudioEmitterID].FadeIn(this.m_FadeInTime);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000AE88 File Offset: 0x00009088
	private void FadeOutCurrentAudioEmitter(float FadeTime)
	{
		if (this.m_AudioEmitters[this.m_CurrentAudioEmitterID].GetIsPlaying())
		{
			this.m_AudioEmitters[this.m_CurrentAudioEmitterID].FadeOut(FadeTime);
		}
	}

	// Token: 0x0400015D RID: 349
	public AudioEvent m_AudioEvent;

	// Token: 0x0400015E RID: 350
	public float m_FadeInTime = 1f;

	// Token: 0x0400015F RID: 351
	public float m_FadeOutTime = 1f;

	// Token: 0x04000160 RID: 352
	public float m_CycleTime = 60f;

	// Token: 0x04000161 RID: 353
	public bool m_IsForMusic = true;

	// Token: 0x04000162 RID: 354
	private AudioEmitter[] m_AudioEmitters = new AudioEmitter[2];

	// Token: 0x04000163 RID: 355
	private int m_CurrentAudioEmitterID;

	// Token: 0x04000164 RID: 356
	private Timer m_CycleTimer;

	// Token: 0x04000165 RID: 357
	private bool _paused = true;
}
