using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D4 RID: 212
[MenuItem(Path = "Actions/Look At Car")]
public class SequenceAction_LookAtCar : EB.Sequence.Runtime.Action
{
	// Token: 0x060005E0 RID: 1504 RVA: 0x00024388 File Offset: 0x00022588
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorLookAtCar");
		this.Finished.Invoke();
	}

	// Token: 0x0400055C RID: 1372
	[Trigger]
	public Trigger Finished = new Trigger();
}
