using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D6 RID: 214
[MenuItem(Path = "Actions/Modify PinkSlip Race Counter")]
public class SequenceAction_ModifyPinkSlipRaceCounter : EB.Sequence.Runtime.Action
{
	// Token: 0x060005E4 RID: 1508 RVA: 0x00024420 File Offset: 0x00022620
	[Entry]
	public void Increment()
	{
		Profile.Instance.IncrementPinkSlipRaceCounter();
		this.Finished.Invoke();
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00024438 File Offset: 0x00022638
	[Entry]
	public void Reset()
	{
		Profile.Instance.ResetPinkSlipRaceCounter();
		this.Finished.Invoke();
	}

	// Token: 0x0400055E RID: 1374
	[Trigger]
	public Trigger Finished = new Trigger();
}
