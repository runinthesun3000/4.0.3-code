using System;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

namespace Rev
{
	// Token: 0x0200029C RID: 668
	public class Dsp : IDisposable
	{
		// Token: 0x0600137F RID: 4991 RVA: 0x0005C3F8 File Offset: 0x0005A5F8
		private Dsp(IntPtr handle, IntPtr dataPtr)
		{
			global::EB.Debug.Log("H/W Audio sample rate: " + AudioSettings.outputSampleRate, new object[0]);
			this._raw = handle;
			this._data = dataPtr;
		}

		// Token: 0x06001381 RID: 4993
		[DllImport("rev")]
		private static extern IntPtr REV_Create(int type, IntPtr userData);

		// Token: 0x06001382 RID: 4994
		[DllImport("rev")]
		private static extern void REV_Destroy(IntPtr raw);

		// Token: 0x06001383 RID: 4995
		[DllImport("rev")]
		private static extern void REV_Play(IntPtr raw);

		// Token: 0x06001384 RID: 4996
		[DllImport("rev")]
		private static extern void REV_Stop(IntPtr raw);

		// Token: 0x06001385 RID: 4997
		[DllImport("rev")]
		private static extern void REV_SetParam(IntPtr raw, int index, float value);

		// Token: 0x06001386 RID: 4998
		[DllImport("rev")]
		private static extern float REV_GetParam(IntPtr raw, int index);

		// Token: 0x06001387 RID: 4999
		[DllImport("rev")]
		private static extern void REV_Update(IntPtr raw, float dT);

		// Token: 0x06001388 RID: 5000
		[DllImport("rev")]
		private static extern void REV_Render(IntPtr raw, float[] buffer, int length);

		// Token: 0x06001389 RID: 5001 RVA: 0x0005C434 File Offset: 0x0005A634
		public void Dispose()
		{
			this.Stop();
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Destroy(this._raw);
			}
			if (this._data != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this._data);
			}
			Dsp._refCount--;
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0005C494 File Offset: 0x0005A694
		public void Play()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Play(this._raw);
			}
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0005C4C4 File Offset: 0x0005A6C4
		public void Stop()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Stop(this._raw);
			}
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0005C4F4 File Offset: 0x0005A6F4
		public void SetParam(DspParam index, float value)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_SetParam(this._raw, (int)index, value);
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0005C524 File Offset: 0x0005A724
		public float GetParam(DspParam index)
		{
			if (this._raw != IntPtr.Zero)
			{
				return Dsp.REV_GetParam(this._raw, (int)index);
			}
			return 0f;
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0005C550 File Offset: 0x0005A750
		public void Update(float dt)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Update(this._raw, dt);
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0005C574 File Offset: 0x0005A774
		public void Render(float[] buffer, int length)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Render(this._raw, buffer, length);
			}
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0005C5A4 File Offset: 0x0005A7A4
		public static Dsp Create(DspType type, byte[] data)
		{
			Dsp._refCount++;
			IntPtr intPtr = Marshal.AllocHGlobal(data.Length + 16);
			ulong num = (ulong)intPtr.ToInt64();
			ulong num2 = num % 16UL;
			if (num2 != 0UL)
			{
				num += 16UL - num2;
			}
			IntPtr intPtr2 = new IntPtr((long)num);
			Marshal.Copy(data, 0, intPtr2, data.Length);
			IntPtr intPtr3 = IntPtr.Zero;
			try
			{
				intPtr3 = Dsp.REV_Create((int)type, intPtr2);
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogWarning("Failed to load Rev plugin: " + ex.ToString(), new object[0]);
			}
			return new Dsp(intPtr3, intPtr);
		}

		// Token: 0x04000CFC RID: 3324
		private const string DLL_NAME = "rev";

		// Token: 0x04000CFD RID: 3325
		private static int _refCount;

		// Token: 0x04000CFE RID: 3326
		private IntPtr _raw;

		// Token: 0x04000CFF RID: 3327
		private IntPtr _data;
	}
}
