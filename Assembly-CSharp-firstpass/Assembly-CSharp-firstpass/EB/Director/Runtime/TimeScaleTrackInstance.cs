using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AF RID: 175
	public class TimeScaleTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (DirectorInformation.LerpToNextCamera)
			{
				Time.timeScale = Mathf.Lerp(DirectorInformation.LastTimeScale, from.FloatValue, DirectorInformation.LerpProgress);
				DirectorInformation.LastTimeScale = Time.timeScale;
				return;
			}
			Time.timeScale = Mathf.Lerp(from.FloatValue, to.FloatValue, blend);
			DirectorInformation.LastTimeScale = Time.timeScale;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001C628 File Offset: 0x0001A828
		public override void SaveState()
		{
			this._state = Time.timeScale;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001C638 File Offset: 0x0001A838
		public override void RestoreState()
		{
			Time.timeScale = this._state;
		}

		// Token: 0x04000351 RID: 849
		private float _state;
	}
}
