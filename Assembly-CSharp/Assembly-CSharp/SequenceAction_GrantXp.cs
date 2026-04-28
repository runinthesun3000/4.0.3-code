using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C6 RID: 198
[MenuItem(Path = "Actions/Grant XP")]
public class SequenceAction_GrantXp : EB.Sequence.Runtime.Action
{
	// Token: 0x06000582 RID: 1410 RVA: 0x000224C8 File Offset: 0x000206C8
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddXP(this.amount);
		this.Finished.Invoke();
	}

	// Token: 0x04000522 RID: 1314
	[Property]
	public int amount;

	// Token: 0x04000523 RID: 1315
	[Trigger]
	public Trigger Finished = new Trigger();
}
