using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D5 RID: 213
[MenuItem(Path = "Actions/Look At (None)")]
public class SequenceAction_LookAtNone : EB.Sequence.Runtime.Action
{
	// Token: 0x060005E2 RID: 1506 RVA: 0x000243D4 File Offset: 0x000225D4
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorNoLookAt");
		this.Finished.Invoke();
	}

	// Token: 0x0400055D RID: 1373
	[Trigger]
	public Trigger Finished = new Trigger();
}
