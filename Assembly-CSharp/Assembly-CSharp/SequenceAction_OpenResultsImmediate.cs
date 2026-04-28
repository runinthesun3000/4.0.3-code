using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DC RID: 220
[MenuItem(Path = "Actions/Open Results Immediate")]
public class SequenceAction_OpenResultsImmediate : EB.Sequence.Runtime.Action
{
	// Token: 0x060005F6 RID: 1526 RVA: 0x0002496C File Offset: 0x00022B6C
	[Entry]
	public void Open()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen != null)
		{
			screen.SendMessage("OpenResultsUIImmediate");
		}
		this.Out.Invoke();
	}

	// Token: 0x04000568 RID: 1384
	[Trigger]
	public Trigger Out = new Trigger();
}
