using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012A RID: 298
[MenuItem(Path = "Actions/Visual Upgrade Toggle Hidden")]
public class SequenceAction_VisualUpgradeToggleHidden : EB.Sequence.Runtime.Action
{
	// Token: 0x060006D6 RID: 1750 RVA: 0x00029690 File Offset: 0x00027890
	[Entry]
	public void Hide()
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(this._visualUpgradeHash);
		visualUpgradeMetaData.visualUpgradeHidden = true;
		this.Out.Invoke();
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x000296BC File Offset: 0x000278BC
	[Entry]
	public void Unhide()
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(this._visualUpgradeHash);
		visualUpgradeMetaData.visualUpgradeHidden = false;
		this.Out.Invoke();
	}

	// Token: 0x0400067F RID: 1663
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x04000680 RID: 1664
	[Property]
	public int _visualUpgradeHash;
}
