using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000127 RID: 295
[MenuItem(Path = "Actions/Use Director Camera")]
public class SequenceAction_UseDirector : EB.Sequence.Runtime.Action
{
	// Token: 0x060006CF RID: 1743 RVA: 0x00029550 File Offset: 0x00027750
	[Entry]
	public void UseDirectorCamera()
	{
		GameObject.Find("Main Camera").BroadcastMessage("OnDirectorControl");
		this.Finished.Invoke();
	}

	// Token: 0x04000677 RID: 1655
	[Trigger]
	public Trigger Finished = new Trigger();
}
