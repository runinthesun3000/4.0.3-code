using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F1 RID: 241
[MenuItem(Path = "Actions/Set Intro Done")]
public class SequenceAction_SetIntroDone : EB.Sequence.Runtime.Action
{
	// Token: 0x06000632 RID: 1586 RVA: 0x00026430 File Offset: 0x00024630
	[Entry]
	public void Done()
	{
		Setup.Instance.introDone = true;
	}
}
