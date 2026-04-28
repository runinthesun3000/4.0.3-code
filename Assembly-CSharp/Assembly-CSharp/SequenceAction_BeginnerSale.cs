using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AA RID: 170
[MenuItem(Path = "Actions/Beginner Sale")]
public class SequenceAction_BeginnerSale : EB.Sequence.Runtime.Action
{
	// Token: 0x06000538 RID: 1336 RVA: 0x000212D8 File Offset: 0x0001F4D8
	[Entry]
	public void StartBeginnerSale()
	{
		ScreenManager.Instance.OpenPopup("SaleUI", true);
	}

	// Token: 0x040004D3 RID: 1235
	[Trigger]
	public Trigger Finished = new Trigger();
}
