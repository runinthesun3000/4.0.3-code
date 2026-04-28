using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200016D RID: 365
[MenuItem(Path = "Variables/Generic Object", VariableType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget))]
public class SequenceVariable_GenericObject : Variable
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002C24C File Offset: 0x0002A44C
	// (set) Token: 0x06000778 RID: 1912 RVA: 0x0002C254 File Offset: 0x0002A454
	public override object Value
	{
		get
		{
			return this._genericObject;
		}
		set
		{
			this._genericObject = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)value;
		}
	}

	// Token: 0x04000760 RID: 1888
	private SequenceEvent_GenericGameEvent.GenericGameEventTarget _genericObject;
}
