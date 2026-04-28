using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000C4 RID: 196
[MenuItem(Path = "Actions/Grant CarTokens")]
public class SequenceAction_GrantCarTokens : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057D RID: 1405 RVA: 0x00022428 File Offset: 0x00020628
	[Entry]
	public void Reward()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.InventoryManager.AddItem("ct", this.TokenAmount);
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x00022468 File Offset: 0x00020668
	[Entry]
	public void OnInventoryUpdated()
	{
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Finished.Invoke();
	}

	// Token: 0x0400051E RID: 1310
	[Property]
	public int TokenAmount;

	// Token: 0x0400051F RID: 1311
	[Trigger]
	public Trigger Finished = new Trigger();
}
