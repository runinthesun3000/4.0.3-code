using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000A9 RID: 169
	public abstract class BlendableTrackInstance : TrackInstance
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x0001B7D0 File Offset: 0x000199D0
		public static float Blend(BlendMode mode, float t)
		{
			switch (mode)
			{
			case BlendMode.Cut:
				t = 0f;
				break;
			case BlendMode.EaseIn:
				t = EZAnimation.sinusOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOut:
				t = EZAnimation.sinusIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicIn:
				t = EZAnimation.cubicIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOut:
				t = EZAnimation.cubicOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOutIn:
				t = EZAnimation.sinusInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseInOut:
				t = EZAnimation.sinusOutIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicInOut:
				t = EZAnimation.cubicInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOutIn:
				t = EZAnimation.cubicOutIn(t, 0f, 1f, 1f);
				break;
			}
			return t;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001B904 File Offset: 0x00019B04
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			KeyFrame keyFrame = this.LowerEqual(num);
			KeyFrame keyFrame2 = this.Greater(num);
			if (keyFrame != null && keyFrame2 != null)
			{
				float num2 = Mathf.Clamp01((frameTime - (float)keyFrame.frame) / (float)(keyFrame2.frame - keyFrame.frame));
				num2 = BlendableTrackInstance.Blend(keyFrame.mode, num2);
				this.Apply(num2, keyFrame, keyFrame2);
			}
			else if (keyFrame != null)
			{
				this.Apply(0f, keyFrame, keyFrame);
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001B97C File Offset: 0x00019B7C
		public KeyFrame LowerEqual(int frameNumber)
		{
			KeyFrame keyFrame = null;
			foreach (KeyFrame keyFrame2 in this._track.frames)
			{
				if (keyFrame2.frame > frameNumber)
				{
					break;
				}
				keyFrame = keyFrame2;
			}
			return keyFrame;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001B9FC File Offset: 0x00019BFC
		public KeyFrame Greater(int frameNumber)
		{
			foreach (KeyFrame keyFrame in this._track.frames)
			{
				if (keyFrame.frame > frameNumber)
				{
					return keyFrame;
				}
			}
			return null;
		}

		// Token: 0x06000590 RID: 1424
		public abstract void Apply(float blend, KeyFrame from, KeyFrame to);
	}
}
