using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B1 RID: 177
	public class EventTrackInstance : TrackInstance
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			while (this._lastFrame <= num)
			{
				for (int i = this._lastIndex; i < this._track.frames.Count; i++)
				{
					KeyFrame keyFrame = this._track.frames[i];
					if (keyFrame.frame == this._lastFrame)
					{
						this._parent.FireEvent(keyFrame.StringValue);
						this._lastIndex = i + 1;
					}
					else if (keyFrame.frame > this._lastFrame)
					{
						break;
					}
				}
				this._lastFrame++;
			}
		}

		// Token: 0x04000356 RID: 854
		private int _lastFrame;

		// Token: 0x04000357 RID: 855
		private int _lastIndex;
	}
}
