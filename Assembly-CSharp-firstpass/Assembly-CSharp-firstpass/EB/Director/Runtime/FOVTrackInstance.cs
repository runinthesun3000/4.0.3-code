using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AC RID: 172
	public class FOVTrackInstance : BlendableTrackInstance
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x0001C0FC File Offset: 0x0001A2FC
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (DirectorInformation.LerpToNextCamera && Application.isPlaying)
			{
				this._parent.PlayTime = 0f;
				this.timeToLerp = DirectorInformation.LerpTime;
				if (this.timer < this.timeToLerp)
				{
					this.timer += Time.deltaTime;
					float num = EZAnimation.sinusInOut(this.timer, 0f, 1f, this.timeToLerp);
					float num2 = Mathf.Lerp(DirectorInformation.LastFOV, from.FloatValue, num);
					this._target.camera.fov = num2;
					DirectorInformation.LastFOV = num2;
					if (this.timer > this.timeToLerp)
					{
						this._target.camera.fov = from.FloatValue;
					}
				}
				return;
			}
			if (this._target != null && this._target.camera != null && !DirectorInformation.LerpToNextCamera)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num3 = Mathf.Lerp(floatValue, floatValue2, blend);
				if (num3 == 0f)
				{
					num3 = 45f;
				}
				this._target.camera.fov = num3;
				DirectorInformation.LastFOV = num3;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001C284 File Offset: 0x0001A484
		public override void SaveState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				this._state = this._target.camera.fov;
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001C2E4 File Offset: 0x0001A4E4
		public override void RestoreState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				if (this._state == 0f)
				{
					this._state = 45f;
				}
				this._target.camera.fov = this._state;
			}
		}

		// Token: 0x0400034A RID: 842
		private float _state;

		// Token: 0x0400034B RID: 843
		private Camera targetCamera;

		// Token: 0x0400034C RID: 844
		private float timer;

		// Token: 0x0400034D RID: 845
		private float timeToLerp = 0.75f;

		// Token: 0x0400034E RID: 846
		private bool lerpFOV;
	}
}
