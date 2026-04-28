using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F8 RID: 248
[MenuItem(Path = "Actions/Set Race Wars FTE")]
public class SequenceAction_SetRaceWarsFTE : EB.Sequence.Runtime.Action
{
	// Token: 0x06000641 RID: 1601 RVA: 0x000267A0 File Offset: 0x000249A0
	[Entry]
	public void SetFTECompleted()
	{
		RaceWarsManager.Instance.CompletedFTE = true;
		RaceWarsManager.Instance.RuningLastTutorial = false;
		this.Finished.Invoke();
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x000267C4 File Offset: 0x000249C4
	[Entry]
	public void SetLastTutorialStarted()
	{
		RaceWarsManager.Instance.RuningLastTutorial = true;
		this.Finished.Invoke();
	}

	// Token: 0x040005CB RID: 1483
	[Trigger]
	public Trigger Finished = new Trigger();
}
