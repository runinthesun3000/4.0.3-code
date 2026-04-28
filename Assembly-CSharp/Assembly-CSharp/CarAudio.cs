using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class CarAudio : MonoBehaviour
{
	// Token: 0x06000244 RID: 580 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
	private void Awake()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		int[] engineUpgradeList = Profile.Instance.Recipe._engineUpgradeList;
		this._gearboxLevel = engineUpgradeList[3] + 1;
		this._nitrouslevel = engineUpgradeList[7] + 1;
		int num = engineUpgradeList[0];
		num = Mathf.Clamp(num + 1, 0, this._turboMapping.Length - 1);
		this._turboLevel = this._turboMapping[num];
		this._loopingEmitters = new CarAudio.LoopingEmitter[Enum.GetValues(typeof(CarAudio.LoopingAudioType)).Length];
		if (this._revLimiter != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._revLimiter;
			this._loopingEmitters[0] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._skidding != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._skidding;
			this._loopingEmitters[1] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._braking != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._braking;
			this._loopingEmitters[2] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._superchargerWhine != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._superchargerWhine;
			this._loopingEmitters[3] = new CarAudio.LoopingEmitter(audioEmitter);
			this._superchargerWhineBasePitch = this._superchargerWhine.m_PitchST;
		}
		this._soundsEnabled = true;
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x06000246 RID: 582 RVA: 0x0000DE74 File Offset: 0x0000C074
	// (set) Token: 0x06000245 RID: 581 RVA: 0x0000DE68 File Offset: 0x0000C068
	public bool AI { private get; set; }

	// Token: 0x06000247 RID: 583 RVA: 0x0000DE7C File Offset: 0x0000C07C
	public void Shift()
	{
		if (this._soundsEnabled && !this.AI)
		{
			this._audioEmitter.Play(this._shiftLevels[this._gearboxLevel]);
			if (this._eAspirationType == CarTorque.ASPIRATION_TYPE.TURBO_CHARGED || DebugSettings.AlwaysTurbocharged)
			{
				this._audioEmitter.Play(this._turboBlowoffLevels[this._turboLevel]);
			}
		}
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public void Nitrous(int level, float volume)
	{
		if (this._soundsEnabled && this._nitrouslevel != -1)
		{
			this._audioEmitter.SetVolumeScalar(volume);
			this._audioEmitter.Play(this._nitrousLevels[Mathf.Clamp(level, 0, this._nitrousLevels.Length - 1)]);
		}
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000DF3C File Offset: 0x0000C13C
	public void StartRace()
	{
		if (this._soundsEnabled)
		{
			this.WheelSpin();
		}
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000DF50 File Offset: 0x0000C150
	private void WheelSpin()
	{
		this._audioEmitter.Play(this._wheelspin);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000DF64 File Offset: 0x0000C164
	public void LoopingAudio(CarAudio.LoopingAudioType eLAT, bool enable)
	{
		this.LoopingAudio(eLAT, enable, 1f);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000DF74 File Offset: 0x0000C174
	public void LoopingAudio(CarAudio.LoopingAudioType eLAT, bool enable, float volume)
	{
		if (this._soundsEnabled)
		{
			CarAudio.LoopingEmitter loopingEmitter = this._loopingEmitters[(int)eLAT];
			if (enable && eLAT == CarAudio.LoopingAudioType.kRevLimiter && !this.AllowRevLimiter)
			{
				return;
			}
			loopingEmitter.Play(enable);
			loopingEmitter.SetVolume(volume);
		}
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000DFBC File Offset: 0x0000C1BC
	public void EnableSounds(bool enable, CarTorque.ASPIRATION_TYPE eAspiration)
	{
		this._eAspirationType = eAspiration;
		this._soundsEnabled = enable;
		if (!enable)
		{
			foreach (CarAudio.LoopingEmitter loopingEmitter in this._loopingEmitters)
			{
				loopingEmitter.Play(false);
			}
		}
		else if (this._eAspirationType == CarTorque.ASPIRATION_TYPE.SUPER_CHARGED || DebugSettings.AlwaysSupercharged)
		{
			this.LoopingAudio(CarAudio.LoopingAudioType.kSuperCharger, true);
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x0600024E RID: 590 RVA: 0x0000E028 File Offset: 0x0000C228
	// (set) Token: 0x0600024F RID: 591 RVA: 0x0000E030 File Offset: 0x0000C230
	public bool AllowRevLimiter
	{
		get
		{
			return this._allowRevLimiter;
		}
		set
		{
			if (!value)
			{
				this._loopingEmitters[0].Play(false);
			}
			this._allowRevLimiter = value;
		}
	}

	// Token: 0x17000049 RID: 73
	// (set) Token: 0x06000250 RID: 592 RVA: 0x0000E050 File Offset: 0x0000C250
	public float RPM
	{
		set
		{
			float num = this._superchargerWhineBasePitch + value * 1f;
			this._loopingEmitters[3].SetPitch(num);
		}
	}

	// Token: 0x0400019C RID: 412
	public AudioEvent[] _shiftLevels;

	// Token: 0x0400019D RID: 413
	public AudioEvent[] _nitrousLevels;

	// Token: 0x0400019E RID: 414
	public AudioEvent[] _turboBlowoffLevels;

	// Token: 0x0400019F RID: 415
	public AudioEvent _wheelspin;

	// Token: 0x040001A0 RID: 416
	public AudioEvent _revLimiter;

	// Token: 0x040001A1 RID: 417
	public AudioEvent _skidding;

	// Token: 0x040001A2 RID: 418
	public AudioEvent _braking;

	// Token: 0x040001A3 RID: 419
	public AudioEvent _superchargerWhine;

	// Token: 0x040001A4 RID: 420
	public float _superChargerPitchSpreadST = 1f;

	// Token: 0x040001A5 RID: 421
	private CarAudio.LoopingEmitter[] _loopingEmitters;

	// Token: 0x040001A6 RID: 422
	private AudioEmitter _audioEmitter;

	// Token: 0x040001A7 RID: 423
	private int _gearboxLevel;

	// Token: 0x040001A8 RID: 424
	private int _nitrouslevel;

	// Token: 0x040001A9 RID: 425
	private int _turboLevel;

	// Token: 0x040001AA RID: 426
	private bool _soundsEnabled;

	// Token: 0x040001AB RID: 427
	private readonly int[] _turboMapping = new int[] { 0, 0, 1, 1, 2, 3 };

	// Token: 0x040001AC RID: 428
	private CarTorque.ASPIRATION_TYPE _eAspirationType;

	// Token: 0x040001AD RID: 429
	private float _superchargerWhineBasePitch;

	// Token: 0x040001AE RID: 430
	private bool _allowRevLimiter = true;

	// Token: 0x0200004C RID: 76
	[HideInInspector]
	public enum LoopingAudioType
	{
		// Token: 0x040001B1 RID: 433
		kRevLimiter,
		// Token: 0x040001B2 RID: 434
		kSkid,
		// Token: 0x040001B3 RID: 435
		kBraking,
		// Token: 0x040001B4 RID: 436
		kSuperCharger
	}

	// Token: 0x0200004D RID: 77
	private class LoopingEmitter
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0000E07C File Offset: 0x0000C27C
		public LoopingEmitter(AudioEmitter e)
		{
			this._emitter = e;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000E08C File Offset: 0x0000C28C
		public void Play(bool enable)
		{
			if (enable && !this._playing)
			{
				this._emitter.Play();
			}
			else if (!enable && this._playing)
			{
				this._emitter.FadeOut(0.5f);
			}
			this._playing = enable;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000E0E4 File Offset: 0x0000C2E4
		public void SetPitch(float pitch)
		{
			if (this._playing)
			{
				this._emitter.SetPitchST(pitch);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000E100 File Offset: 0x0000C300
		public void SetVolume(float volume)
		{
			if (this._playing)
			{
				this._emitter.SetVolumeScalar(volume);
			}
		}

		// Token: 0x040001B5 RID: 437
		public AudioEmitter _emitter;

		// Token: 0x040001B6 RID: 438
		public bool _playing;
	}
}
