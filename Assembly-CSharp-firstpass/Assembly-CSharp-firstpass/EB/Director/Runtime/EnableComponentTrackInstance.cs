using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B3 RID: 179
	public class EnableComponentTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x0001CB84 File Offset: 0x0001AD84
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._component != null)
			{
				bool boolValue = from.BoolValue;
				if (this._component.enabled != boolValue)
				{
					this._component.enabled = boolValue;
				}
			}
		}
	}
}
