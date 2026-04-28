using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B5 RID: 181
	public class StaticVariableTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x0001CC4C File Offset: 0x0001AE4C
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, null, blend, from, to);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001CC64 File Offset: 0x0001AE64
		public override void SaveState()
		{
			base.SaveState();
			Type type = Utils.GetType(this._group.targetName);
			if (type != null)
			{
				this._field = type.GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
				if (this._field != null)
				{
					this._default = this._field.GetValue(null);
				}
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001CCD4 File Offset: 0x0001AED4
		public override void RestoreState()
		{
			if (this._default != null)
			{
				this._field.SetValue(null, this._default);
			}
			base.RestoreState();
		}

		// Token: 0x0400035C RID: 860
		private FieldInfo _field;

		// Token: 0x0400035D RID: 861
		private VariableType _type;

		// Token: 0x0400035E RID: 862
		private object _default;
	}
}
