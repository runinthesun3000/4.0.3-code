using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CD RID: 205
[MenuItem(Path = "Actions/Link")]
public class SequenceAction_Link : EB.Sequence.Runtime.Action
{
	// Token: 0x060005CF RID: 1487 RVA: 0x000241E0 File Offset: 0x000223E0
	[Entry]
	public void In()
	{
		this.Out.Invoke();
	}

	// Token: 0x0400054F RID: 1359
	[Trigger]
	public Trigger Out = new Trigger();
}
