using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200016B RID: 363
[MenuItem(Path = "Variables/Drift Lights Message", VariableType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget))]
public class SequenceVariable_DriftLightsMessage : Variable
{
	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002C20C File Offset: 0x0002A40C
	// (set) Token: 0x06000772 RID: 1906 RVA: 0x0002C214 File Offset: 0x0002A414
	public override object Value
	{
		get
		{
			return this._DriftLightsMessage;
		}
		set
		{
			this._DriftLightsMessage = (SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget)value;
		}
	}

	// Token: 0x0400075E RID: 1886
	private SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget _DriftLightsMessage;
}
