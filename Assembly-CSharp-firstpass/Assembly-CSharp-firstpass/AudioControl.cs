using System;
using EB;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class AudioControl : MonoBehaviour
{
	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000186 RID: 390 RVA: 0x0000989C File Offset: 0x00007A9C
	// (set) Token: 0x06000187 RID: 391 RVA: 0x000098A4 File Offset: 0x00007AA4
	public static AudioControl Instance { get; private set; }

	// Token: 0x06000188 RID: 392 RVA: 0x000098AC File Offset: 0x00007AAC
	private void Awake()
	{
		AudioControl.Instance = this;
		this._audioMix = base.GetComponent<AudioMix>();
		AudioControl.Instance._MusicLevel = Options.Music;
		AudioControl.Instance._SFXLevel = Options.SFX;
		RevEngineModel.GlobalVolume = AudioControl.SFXLevel;
		this._utilityOneshot = base.GetComponent<AudioEmitter>();
		this._pauseMix = Util.GetObjectExactMatch(base.gameObject, "PauseMix").GetComponent<AudioMix>();
		this._muteMix = Util.GetObjectExactMatch(base.gameObject, "MuteMix").GetComponent<AudioMix>();
		global::EB.Debug.Log(string.Format("AudioControl on startup : output sample rate {0}Hz", AudioSettings.outputSampleRate), new object[0]);
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600018A RID: 394 RVA: 0x00009968 File Offset: 0x00007B68
	// (set) Token: 0x06000189 RID: 393 RVA: 0x00009954 File Offset: 0x00007B54
	public static float MusicLevel
	{
		get
		{
			return (!(AudioControl.Instance != null)) ? Options.Music : AudioControl.Instance._MusicLevel;
		}
		set
		{
			AudioControl.Instance._MusicLevel = value;
			Options.Music = value;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600018C RID: 396 RVA: 0x000099F0 File Offset: 0x00007BF0
	// (set) Token: 0x0600018B RID: 395 RVA: 0x0000999C File Offset: 0x00007B9C
	private float _MusicLevel
	{
		get
		{
			return this._musicLevel;
		}
		set
		{
			foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
			{
				if (audioCategory.name.EndsWith("MX"))
				{
					audioCategory.Modulate = value;
				}
			}
			this._musicLevel = value;
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600018E RID: 398 RVA: 0x00009A14 File Offset: 0x00007C14
	// (set) Token: 0x0600018D RID: 397 RVA: 0x000099F8 File Offset: 0x00007BF8
	public static float SFXLevel
	{
		get
		{
			return (!(AudioControl.Instance != null)) ? Options.SFX : AudioControl.Instance._SFXLevel;
		}
		set
		{
			AudioControl.Instance._SFXLevel = value;
			Options.SFX = value;
			RevEngineModel.GlobalVolume = value;
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000190 RID: 400 RVA: 0x00009A9C File Offset: 0x00007C9C
	// (set) Token: 0x0600018F RID: 399 RVA: 0x00009A48 File Offset: 0x00007C48
	private float _SFXLevel
	{
		get
		{
			return this._sfxLevel;
		}
		set
		{
			foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
			{
				if (!audioCategory.name.EndsWith("MX"))
				{
					audioCategory.Modulate = value;
				}
			}
			this._sfxLevel = value;
		}
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00009AA4 File Offset: 0x00007CA4
	public static void Pause(bool pause)
	{
		if (pause != AudioControl.Paused)
		{
			bool flag = true;
			if (pause)
			{
				Messenger<AudioMix>.BroadcastToAllListeners("ActivateAudioMix", ref AudioControl.Instance._pauseMix);
			}
			else
			{
				Messenger<AudioMix, bool>.BroadcastToAllListeners("DeactivateAudioMix", ref AudioControl.Instance._pauseMix, ref flag);
			}
			AudioControl.Paused = pause;
		}
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00009AFC File Offset: 0x00007CFC
	public static void Mute(bool mute)
	{
		if (mute != AudioControl.Muted)
		{
			bool flag = true;
			if (mute)
			{
				Messenger<AudioMix>.BroadcastToAllListeners("ActivateAudioMix", ref AudioControl.Instance._muteMix);
			}
			else
			{
				Messenger<AudioMix, bool>.BroadcastToAllListeners("DeactivateAudioMix", ref AudioControl.Instance._muteMix, ref flag);
			}
			AudioControl.Muted = mute;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000193 RID: 403 RVA: 0x00009B54 File Offset: 0x00007D54
	// (set) Token: 0x06000194 RID: 404 RVA: 0x00009B5C File Offset: 0x00007D5C
	private static bool Paused { get; set; }

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000195 RID: 405 RVA: 0x00009B64 File Offset: 0x00007D64
	// (set) Token: 0x06000196 RID: 406 RVA: 0x00009B6C File Offset: 0x00007D6C
	private static bool Muted { get; set; }

	// Token: 0x06000197 RID: 407 RVA: 0x00009B74 File Offset: 0x00007D74
	private void _Pause(bool pause)
	{
		foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
		{
			if (!audioCategory.name.EndsWith("MX"))
			{
				audioCategory.Muted = pause;
			}
		}
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00009BC4 File Offset: 0x00007DC4
	public static void EnableJukebox(bool enable)
	{
		if (enable)
		{
			Messenger.BroadcastToAllListeners("Restart");
		}
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00009BD8 File Offset: 0x00007DD8
	public static void PlaySoftCurrencyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._softCurrencyUp);
		}
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00009C10 File Offset: 0x00007E10
	public static void PlayHardCurrencyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._hardCurrencyUp);
		}
	}

	// Token: 0x0600019B RID: 411 RVA: 0x00009C48 File Offset: 0x00007E48
	public static void PlayEnergyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._energyUp);
		}
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00009C80 File Offset: 0x00007E80
	public static void PlayOutOfFuel()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._outOfFuel);
		}
	}

	// Token: 0x0400011D RID: 285
	public AudioEvent _softCurrencyUp;

	// Token: 0x0400011E RID: 286
	public AudioEvent _hardCurrencyUp;

	// Token: 0x0400011F RID: 287
	public AudioEvent _energyUp;

	// Token: 0x04000120 RID: 288
	public AudioEvent _energyFull;

	// Token: 0x04000121 RID: 289
	public AudioEvent _outOfFuel;

	// Token: 0x04000122 RID: 290
	public static bool IsSlowDevice;

	// Token: 0x04000123 RID: 291
	private AudioEmitter _utilityOneshot;

	// Token: 0x04000124 RID: 292
	private AudioMix _pauseMix;

	// Token: 0x04000125 RID: 293
	private AudioMix _muteMix;

	// Token: 0x04000126 RID: 294
	private AudioMix _audioMix;

	// Token: 0x04000127 RID: 295
	private float _musicLevel;

	// Token: 0x04000128 RID: 296
	private float _sfxLevel;
}
