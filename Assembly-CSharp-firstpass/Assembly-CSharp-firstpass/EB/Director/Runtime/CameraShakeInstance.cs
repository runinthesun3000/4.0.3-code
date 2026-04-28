using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000AA RID: 170
	public class CameraShakeInstance : BlendableTrackInstance
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0001BA80 File Offset: 0x00019C80
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null)
			{
				QuatPos quatPosValue = from.QuatPosValue;
				QuatPos quatPosValue2 = to.QuatPosValue;
				QuatPos quatPos = QuatPos.Lerp(quatPosValue, quatPosValue2, blend);
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001BAB8 File Offset: 0x00019CB8
		public override void SaveState()
		{
			if (this._target != null)
			{
				this._state = QuatPos.FromTransform(this._target.transform, this._track.space);
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001BAF8 File Offset: 0x00019CF8
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._state.Apply(this._target.transform, this._track.space);
			}
		}

		// Token: 0x04000343 RID: 835
		private QuatPos _state;
	}
}
