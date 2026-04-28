using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B4 RID: 180
	public class ComponentVariableTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, this._component, blend, from, to);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001CBEC File Offset: 0x0001ADEC
		public override void SaveState()
		{
			base.SaveState();
			if (this._component != null)
			{
				this._field = this._component.GetType().GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
			}
		}

		// Token: 0x0400035A RID: 858
		private FieldInfo _field;

		// Token: 0x0400035B RID: 859
		private VariableType _type;
	}
}
