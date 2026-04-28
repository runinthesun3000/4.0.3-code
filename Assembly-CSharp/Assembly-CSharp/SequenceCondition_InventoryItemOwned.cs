using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x02000130 RID: 304
[MenuItem(Path = "Conditions/Inventory Item Owned")]
public class SequenceCondition_InventoryItemOwned : Condition
{
	// Token: 0x060006E6 RID: 1766 RVA: 0x000299E8 File Offset: 0x00027BE8
	public override bool Update()
	{
		if (Hub.Instance.InventoryManager.GetCount(this.ItemName) > 0)
		{
			this.Owned.Invoke();
		}
		else
		{
			this.NotOwned.Invoke();
		}
		return false;
	}

	// Token: 0x04000690 RID: 1680
	[Property]
	public string ItemName = string.Empty;

	// Token: 0x04000691 RID: 1681
	[Trigger(EditorName = "Owned")]
	public Trigger Owned = new Trigger();

	// Token: 0x04000692 RID: 1682
	[Trigger(EditorName = "Not Owned")]
	public Trigger NotOwned = new Trigger();
}
