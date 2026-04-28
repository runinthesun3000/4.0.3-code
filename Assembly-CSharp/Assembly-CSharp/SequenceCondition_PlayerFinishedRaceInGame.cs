using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014D RID: 333
[MenuItem(Path = "Conditions/Player Finished Race In Game")]
public class SequenceCondition_PlayerFinishedRaceInGame : Condition
{
	// Token: 0x06000727 RID: 1831 RVA: 0x0002AEE8 File Offset: 0x000290E8
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance != null && !string.IsNullOrEmpty(Profile.Instance.JustfinishedRaceIdInGame))
		{
			flag = true;
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x04000701 RID: 1793
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000702 RID: 1794
	[Trigger]
	public Trigger False = new Trigger();
}
