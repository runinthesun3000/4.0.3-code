using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014C RID: 332
[MenuItem(Path = "Conditions/Player Current State")]
public class SequenceCondition_PlayerCurrentState : Condition
{
	// Token: 0x06000725 RID: 1829 RVA: 0x0002AEC4 File Offset: 0x000290C4
	public override bool Update()
	{
		return false;
	}

	// Token: 0x040006F9 RID: 1785
	[Trigger(EditorName = "Idle")]
	public Trigger Check1 = new Trigger();

	// Token: 0x040006FA RID: 1786
	[Trigger(EditorName = "Start")]
	public Trigger Check2 = new Trigger();

	// Token: 0x040006FB RID: 1787
	[Trigger(EditorName = "Accelerating")]
	public Trigger Check3 = new Trigger();

	// Token: 0x040006FC RID: 1788
	[Trigger(EditorName = "Drift Entrance")]
	public Trigger Check4 = new Trigger();

	// Token: 0x040006FD RID: 1789
	[Trigger(EditorName = "Drifting")]
	public Trigger Check5 = new Trigger();

	// Token: 0x040006FE RID: 1790
	[Trigger(EditorName = "Finish")]
	public Trigger Check6 = new Trigger();

	// Token: 0x040006FF RID: 1791
	[Trigger(EditorName = "Nitrous")]
	public Trigger Check7 = new Trigger();

	// Token: 0x04000700 RID: 1792
	[Trigger(EditorName = "No State")]
	public Trigger Check8 = new Trigger();
}
