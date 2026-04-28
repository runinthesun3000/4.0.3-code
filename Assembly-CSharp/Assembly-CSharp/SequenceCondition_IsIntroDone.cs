using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000137 RID: 311
[MenuItem(Path = "Conditions/Is Intro Done")]
public class SequenceCondition_IsIntroDone : Condition
{
	// Token: 0x060006F4 RID: 1780 RVA: 0x00029EC4 File Offset: 0x000280C4
	[Entry]
	public void CheckIntro()
	{
		if (Setup.Instance.introDone)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
	}

	// Token: 0x040006A7 RID: 1703
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006A8 RID: 1704
	[Trigger]
	public Trigger False = new Trigger();
}
