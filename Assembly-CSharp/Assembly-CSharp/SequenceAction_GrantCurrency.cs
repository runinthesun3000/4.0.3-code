using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C5 RID: 197
[MenuItem(Path = "Actions/Grant Currency")]
public class SequenceAction_GrantCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x06000580 RID: 1408 RVA: 0x00022494 File Offset: 0x00020694
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddSoftCurrency(this.SoftAmount);
		this.Finished.Invoke();
	}

	// Token: 0x04000520 RID: 1312
	[Property]
	public int SoftAmount;

	// Token: 0x04000521 RID: 1313
	[Trigger]
	public Trigger Finished = new Trigger();
}
