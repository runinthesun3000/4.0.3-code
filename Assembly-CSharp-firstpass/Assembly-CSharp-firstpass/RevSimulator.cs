using System;
using Rev;
using UnityEngine;

// Token: 0x0200029F RID: 671
public class RevSimulator : MonoBehaviour
{
	// Token: 0x170002EA RID: 746
	// (set) Token: 0x060013AF RID: 5039 RVA: 0x0005CE60 File Offset: 0x0005B060
	public float Throttle
	{
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002EB RID: 747
	// (set) Token: 0x060013B0 RID: 5040 RVA: 0x0005CE70 File Offset: 0x0005B070
	public float Brake
	{
		set
		{
			this.SetParam(DspParam.BRAKE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002EC RID: 748
	// (set) Token: 0x060013B1 RID: 5041 RVA: 0x0005CE80 File Offset: 0x0005B080
	public float Volume
	{
		set
		{
			this.SetParam(DspParam.VOLUME, Mathf.Clamp01(value));
		}
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x0005CE90 File Offset: 0x0005B090
	private void Start()
	{
		AudioSettings.outputSampleRate = 24000;
		if (this.ModFile != null)
		{
			this._dsp = Dsp.Create(DspType.SIMULATOR, this.ModFile.bytes);
			this.Volume = 1f;
			this.Throttle = 0f;
			this.Brake = 0f;
			this._dsp.Play();
		}
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x0005CEFC File Offset: 0x0005B0FC
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x0005CF00 File Offset: 0x0005B100
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		if (this._dsp != null)
		{
			this._dsp.Render(this._buffer, num);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				data[num2++] = this._buffer[i];
				data[num2++] = this._buffer[i];
			}
		}
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0005CF64 File Offset: 0x0005B164
	private void OnDestroy()
	{
		if (this._dsp != null)
		{
			this._dsp.Dispose();
			this._dsp = null;
		}
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0005CF84 File Offset: 0x0005B184
	private void Update()
	{
		if (this._dsp != null)
		{
			this._dsp.Update(Time.deltaTime);
		}
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0005CFA4 File Offset: 0x0005B1A4
	private void SetParam(DspParam p, float value)
	{
		if (this._dsp != null)
		{
			this._dsp.SetParam(p, value);
		}
	}

	// Token: 0x04000D16 RID: 3350
	private Dsp _dsp;

	// Token: 0x04000D17 RID: 3351
	public TextAsset ModFile;

	// Token: 0x04000D18 RID: 3352
	private float[] _buffer = new float[22528];
}
