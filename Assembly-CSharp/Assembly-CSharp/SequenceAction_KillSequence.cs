using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CB RID: 203
[MenuItem(Path = "Actions/Kill Sequence")]
public class SequenceAction_KillSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x060005CB RID: 1483 RVA: 0x0002407C File Offset: 0x0002227C
	[Entry]
	public void Destroy()
	{
		if (base.Parent != null)
		{
			base.Parent.KillSequence();
		}
	}
}
