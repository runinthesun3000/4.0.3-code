using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200016C RID: 364
[MenuItem(Path = "Variables/Drift Quality Message", VariableType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
public class SequenceVariable_DriftQualityMessage : Variable
{
	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002C22C File Offset: 0x0002A42C
	// (set) Token: 0x06000775 RID: 1909 RVA: 0x0002C234 File Offset: 0x0002A434
	public override object Value
	{
		get
		{
			return this._DriftQualityMessage;
		}
		set
		{
			this._DriftQualityMessage = (SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget)value;
		}
	}

	// Token: 0x0400075F RID: 1887
	private SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget _DriftQualityMessage;
}
