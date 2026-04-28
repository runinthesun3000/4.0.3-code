using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x0200016A RID: 362
[MenuItem(Path = "Variables/Boss PinkSlip Popup Message", VariableType = typeof(string))]
public class SequenceVariable_BossPinkSlipPopupMessage : Variable
{
	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
	// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002C1F4 File Offset: 0x0002A3F4
	public override object Value
	{
		get
		{
			return Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)Profile.Instance.GetLastCompletedStoryClass()).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
