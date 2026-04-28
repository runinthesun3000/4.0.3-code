using System;
using System.IO;
using CrankcaseAudio;
using CrankcaseAudio.IO;
using EB;
using Rev;
using UnityEngine;

// Token: 0x0200029D RID: 669
public class RevEngineModel : MonoBehaviour
{
	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06001394 RID: 5012 RVA: 0x0005C6EC File Offset: 0x0005A8EC
	// (set) Token: 0x06001393 RID: 5011 RVA: 0x0005C6DC File Offset: 0x0005A8DC
	public float Throttle
	{
		get
		{
			return this.GetParam(DspParam.THROTTLE);
		}
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06001396 RID: 5014 RVA: 0x0005C708 File Offset: 0x0005A908
	// (set) Token: 0x06001395 RID: 5013 RVA: 0x0005C6F8 File Offset: 0x0005A8F8
	public float RPM
	{
		get
		{
			return this.GetParam(DspParam.RPM);
		}
		set
		{
			this.SetParam(DspParam.RPM, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06001398 RID: 5016 RVA: 0x0005C728 File Offset: 0x0005A928
	// (set) Token: 0x06001397 RID: 5015 RVA: 0x0005C714 File Offset: 0x0005A914
	public int Gear
	{
		get
		{
			return (int)this.GetParam(DspParam.GEAR);
		}
		set
		{
			this.SetParam(DspParam.GEAR, (float)Mathf.Clamp(value, 1, 7));
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x0600139A RID: 5018 RVA: 0x0005C740 File Offset: 0x0005A940
	// (set) Token: 0x06001399 RID: 5017 RVA: 0x0005C734 File Offset: 0x0005A934
	public float Velocity
	{
		get
		{
			return this.GetParam(DspParam.SPEED);
		}
		set
		{
			this.SetParam(DspParam.SPEED, value);
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x0600139B RID: 5019 RVA: 0x0005C74C File Offset: 0x0005A94C
	// (set) Token: 0x0600139C RID: 5020 RVA: 0x0005C754 File Offset: 0x0005A954
	public bool isAICar { get; set; }

	// Token: 0x170002E7 RID: 743
	// (set) Token: 0x0600139D RID: 5021 RVA: 0x0005C760 File Offset: 0x0005A960
	public static float GlobalVolume
	{
		set
		{
			RevEngineModel._sGlobalSFXVolume = value;
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600139F RID: 5023 RVA: 0x0005C778 File Offset: 0x0005A978
	// (set) Token: 0x0600139E RID: 5022 RVA: 0x0005C768 File Offset: 0x0005A968
	public float Volume
	{
		get
		{
			return this._volume;
		}
		set
		{
			this._volume = Mathf.Clamp01(value);
		}
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0005C780 File Offset: 0x0005A980
	public void CopyFrom(RevEngineModel fromData)
	{
		this._defaultEngineSoundModFileName = fromData._defaultEngineSoundModFileName;
		this._defaultMaxVolume = fromData._defaultMaxVolume;
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x060013A2 RID: 5026 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
	// (set) Token: 0x060013A1 RID: 5025 RVA: 0x0005C79C File Offset: 0x0005A99C
	public float MaxVolume
	{
		get
		{
			return this._maxVolume;
		}
		set
		{
			this._maxVolume = value;
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x0005C7B0 File Offset: 0x0005A9B0
	public void ToggleMute(bool muteON)
	{
		global::EB.Debug.Log("[RevEngineModel] ENGINE RECEIVED MUTEON " + muteON, new object[0]);
		this._muted = muteON;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x0005C7E0 File Offset: 0x0005A9E0
	private void Start()
	{
		if (AudioSettings.speakerMode != AudioSpeakerMode.Mono)
		{
			AudioSettings.speakerMode = AudioSpeakerMode.Mono;
		}
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x0005C7F4 File Offset: 0x0005A9F4
	public void Initialize(string engineSoundModFileName, float volume)
	{
		this.isAICar = base.transform.root.tag == "AI";
		this.MaxVolume = volume;
		if (string.IsNullOrEmpty(engineSoundModFileName))
		{
			engineSoundModFileName = this._defaultEngineSoundModFileName;
		}
		string text = "Bundles/audio/engineSound/" + engineSoundModFileName;
		TextAsset textAsset = Assets.Load(text, typeof(TextAsset)) as TextAsset;
		if (textAsset != null)
		{
			this._file = engineSoundModFileName;
			DateTime now = DateTime.Now;
			using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
			{
				using (global::CrankcaseAudio.IO.BinaryReader binaryReader = new global::CrankcaseAudio.IO.BinaryReader(memoryStream))
				{
					this._hdr = new AccelDecelModelFileHeader();
					this._hdr.Deserialize(binaryReader);
				}
			}
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"[RevEngineModel] Decoded \"",
				engineSoundModFileName,
				"\" Time: ",
				(DateTime.Now - now).TotalSeconds
			}), new object[0]);
			this._physics = new PhysicsSimulation(this._hdr.mVehiclePhysicsControlData);
			this._engine = new EngineSimulator(this._hdr);
			this._model = new AccelDecelModel(this._hdr, AudioControl.IsSlowDevice);
			int num = (int)this._hdr.AccelRamp.SamplingRate;
			AudioSettings.outputSampleRate = num;
			AudioSettings.speakerMode = AudioSpeakerMode.Mono;
			this._audioInfo = new RevEngineModel.AudioInfo
			{
				HwSampleRate = AudioSettings.outputSampleRate,
				FileSampleRate = (int)this._hdr.AccelRamp.SamplingRate,
				Channels = (int)AudioSettings.speakerMode,
				ResampleScale = (float)num / (float)AudioSettings.outputSampleRate,
				NeedResample = (AudioSettings.outputSampleRate != num)
			};
			AudioClip audioClip = AudioClip.Create("rev", 1, 1, num, false, false, new AudioClip.PCMReaderCallback(this.OnRead));
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			audioSource.bypassEffects = false;
			audioSource.bypassListenerEffects = true;
			audioSource.bypassReverbZones = true;
			audioSource.loop = true;
			audioSource.clip = audioClip;
			audioSource.Play();
			this.Update();
		}
		else
		{
			global::EB.Debug.LogError("[RevEngineModel] Failed to load " + text + ": " + engineSoundModFileName, new object[0]);
		}
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x0005CA88 File Offset: 0x0005AC88
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0005CA8C File Offset: 0x0005AC8C
	private void OnApplicationPause(bool paused)
	{
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0005CA90 File Offset: 0x0005AC90
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		float[] array = data;
		if (channels != 1 || this._audioInfo.NeedResample)
		{
			int num2 = Mathf.CeilToInt((float)num * this._audioInfo.ResampleScale);
			if (RevEngineModel._buffer.Length != num2)
			{
				RevEngineModel._buffer = new float[num2];
				global::EB.Debug.Log(string.Format("[RevEngineModel] New Buffer: Date Length:{0}->{5}, HwSample:{1}, FileSampleRate:{2} ResampleScale:{3}, NeedResample:{4}, Channel:{6}", new object[]
				{
					data.Length,
					this._audioInfo.HwSampleRate,
					this._audioInfo.FileSampleRate,
					this._audioInfo.ResampleScale,
					this._audioInfo.NeedResample,
					num2,
					channels
				}), new object[0]);
			}
			array = RevEngineModel._buffer;
		}
		if (this._model != null)
		{
			this._model.Write(array, array.Length);
		}
		if (this._audioInfo.NeedResample)
		{
			for (int i = 0; i < data.Length; i += this._audioInfo.Channels)
			{
				float num3 = (float)i * this._audioInfo.ResampleScale;
				int num4 = Mathf.Min(Mathf.FloorToInt(num3), array.Length - 1);
				int num5 = Mathf.Min(num4 + 1, array.Length - 1);
				data[i] = Mathf.Lerp(array[num4], array[num5], this._audioInfo.ResampleScale);
				for (int j = 1; j < this._audioInfo.Channels; j++)
				{
					data[i + j] = data[i];
				}
			}
		}
		else if (channels == 2)
		{
			int num6 = 0;
			for (int k = 0; k < num; k++)
			{
				data[num6++] = array[k];
				data[num6++] = array[k];
			}
		}
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x0005CC70 File Offset: 0x0005AE70
	private void Update()
	{
		if (this._model != null)
		{
			float deltaTime = global::UnityEngine.Time.deltaTime;
			this._modelParams = this._engine.Update(this._engineParams, deltaTime);
			this._modelParams.Volume = ((!this._muted) ? (this._volume * RevEngineModel._sGlobalSFXVolume) : 0f);
			this._model.Update(this._modelParams);
		}
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0005CCE4 File Offset: 0x0005AEE4
	private void OnDestroy()
	{
		this.DestroyRevDSP();
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0005CCEC File Offset: 0x0005AEEC
	private void DestroyRevDSP()
	{
		global::UnityEngine.Object.Destroy(base.GetComponent<AudioSource>());
		this._model = null;
		this._engine = null;
		this._physics = null;
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x0005CD1C File Offset: 0x0005AF1C
	private void SetParam(DspParam p, float value)
	{
		switch (p)
		{
		case DspParam.VOLUME:
			this._engineParams.Volume = value;
			return;
		case DspParam.THROTTLE:
			this._engineParams.Throttle = value;
			return;
		case DspParam.RPM:
			this._engineParams.Rpm = value;
			return;
		case DspParam.GEAR:
			this._engineParams.Gear = (int)value;
			return;
		case DspParam.SPEED:
			this._engineParams.Velocity = value;
			return;
		}
		global::EB.Debug.LogError("[RevEngineModel] DSP unknown set params", new object[0]);
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0005CDBC File Offset: 0x0005AFBC
	private float GetParam(DspParam p)
	{
		switch (p)
		{
		case DspParam.VOLUME:
			return this._engineParams.Volume;
		case DspParam.THROTTLE:
			return this._engineParams.Throttle;
		case DspParam.RPM:
			return this._engineParams.Rpm;
		case DspParam.GEAR:
			return (float)this._engineParams.Gear;
		case DspParam.SPEED:
			return this._engineParams.Velocity;
		}
		global::EB.Debug.LogError("[RevEngineModel] DSP unknown set params", new object[0]);
		return 0f;
	}

	// Token: 0x04000D00 RID: 3328
	public string _defaultEngineSoundModFileName = string.Empty;

	// Token: 0x04000D01 RID: 3329
	public float _defaultMaxVolume = 0.5f;

	// Token: 0x04000D02 RID: 3330
	private static float _sGlobalSFXVolume = 1f;

	// Token: 0x04000D03 RID: 3331
	private static float[] _buffer = new float[22528];

	// Token: 0x04000D04 RID: 3332
	private float _volume;

	// Token: 0x04000D05 RID: 3333
	private float _maxVolume = 0.5f;

	// Token: 0x04000D06 RID: 3334
	private bool _muted;

	// Token: 0x04000D07 RID: 3335
	private string _file = string.Empty;

	// Token: 0x04000D08 RID: 3336
	private RevEngineModel.AudioInfo _audioInfo;

	// Token: 0x04000D09 RID: 3337
	private AccelDecelModelFileHeader _hdr;

	// Token: 0x04000D0A RID: 3338
	private PhysicsSimulation _physics;

	// Token: 0x04000D0B RID: 3339
	private EngineSimulator _engine;

	// Token: 0x04000D0C RID: 3340
	private AccelDecelModel _model;

	// Token: 0x04000D0D RID: 3341
	private PhysicsUpdateParams _control = default(PhysicsUpdateParams);

	// Token: 0x04000D0E RID: 3342
	private EngineSimulationUpdateParams _engineParams = default(EngineSimulationUpdateParams);

	// Token: 0x04000D0F RID: 3343
	private AccelDecelModelUpdateParams _modelParams = default(AccelDecelModelUpdateParams);

	// Token: 0x0200029E RID: 670
	private struct AudioInfo
	{
		// Token: 0x04000D11 RID: 3345
		public int HwSampleRate;

		// Token: 0x04000D12 RID: 3346
		public int FileSampleRate;

		// Token: 0x04000D13 RID: 3347
		public float ResampleScale;

		// Token: 0x04000D14 RID: 3348
		public bool NeedResample;

		// Token: 0x04000D15 RID: 3349
		public int Channels;
	}
}
