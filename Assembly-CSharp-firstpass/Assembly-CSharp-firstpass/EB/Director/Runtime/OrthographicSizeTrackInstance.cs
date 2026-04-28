using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AE RID: 174
	public class OrthographicSizeTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.orthographicSize = num;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001C530 File Offset: 0x0001A730
		public override void SaveState()
		{
			if (this._target != null && this._target.camera != null)
			{
				this._state = this._target.camera.orthographicSize;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001C57C File Offset: 0x0001A77C
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._target.camera.orthographicSize = this._state;
			}
		}

		// Token: 0x04000350 RID: 848
		private float _state;
	}
}
