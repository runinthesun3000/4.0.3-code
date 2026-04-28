using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000128 RID: 296
[MenuItem(Path = "Actions/Use Main Camera")]
public class SequenceAction_UseMainCamera : EB.Sequence.Runtime.Action
{
	// Token: 0x060006D1 RID: 1745 RVA: 0x00029588 File Offset: 0x00027788
	[Entry]
	public void UseMainCamera()
	{
		GameObject.Find("Main Camera").SendMessage("OnDirectorRelease");
		this.Finished.Invoke();
	}

	// Token: 0x04000678 RID: 1656
	[Trigger]
	public Trigger Finished = new Trigger();
}
