using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AD RID: 173
	public class FarTrackInstance : BlendableTrackInstance
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x0001C368 File Offset: 0x0001A568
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
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.far = num;
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001C40C File Offset: 0x0001A60C
		public override void SaveState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._state = this._target.camera.far;
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001C46C File Offset: 0x0001A66C
		public override void RestoreState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._target.camera.far = this._state;
			}
		}

		// Token: 0x0400034F RID: 847
		private float _state;
	}
}
