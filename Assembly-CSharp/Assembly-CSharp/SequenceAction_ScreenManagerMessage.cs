using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000ED RID: 237
[MenuItem(Path = "Actions/Screen Message")]
public class SequenceAction_ScreenManagerMessage : EB.Sequence.Runtime.Action
{
	// Token: 0x0600062A RID: 1578 RVA: 0x0002621C File Offset: 0x0002441C
	[Entry]
	public void Broadcast()
	{
		ScreenManager.Instance.BroadcastMessage(this.Message, SendMessageOptions.DontRequireReceiver);
		this.Finished.Invoke();
	}

	// Token: 0x040005AC RID: 1452
	[Property]
	public string Message;

	// Token: 0x040005AD RID: 1453
	[Trigger]
	public Trigger Finished = new Trigger();
}
