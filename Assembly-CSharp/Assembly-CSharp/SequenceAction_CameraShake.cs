using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000AC RID: 172
[MenuItem(Path = "Actions/Camera Shake")]
public class SequenceAction_CameraShake : EB.Sequence.Runtime.Action
{
	// Token: 0x0600053D RID: 1341 RVA: 0x00021350 File Offset: 0x0001F550
	[Entry]
	public void Enable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(true);
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x00021368 File Offset: 0x0001F568
	[Entry]
	public void Disable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(false);
	}

	// Token: 0x040004D5 RID: 1237
	[Property]
	public int amount;
}
