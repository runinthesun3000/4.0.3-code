using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200016E RID: 366
[MenuItem(Path = "Variables/Hud Message", VariableType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
public class SequenceVariable_HudMessage : Variable
{
	// Token: 0x170000FB RID: 251
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x0002C26C File Offset: 0x0002A46C
	// (set) Token: 0x0600077B RID: 1915 RVA: 0x0002C274 File Offset: 0x0002A474
	public override object Value
	{
		get
		{
			return this._hudMessage;
		}
		set
		{
			this._hudMessage = (SequenceEvent_HudMessage.HudMessageSETarget)value;
		}
	}

	// Token: 0x04000761 RID: 1889
	private SequenceEvent_HudMessage.HudMessageSETarget _hudMessage;
}
