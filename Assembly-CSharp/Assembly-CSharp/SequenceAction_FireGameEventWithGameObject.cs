using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B9 RID: 185
[MenuItem(Path = "Actions/Fire Game Event With Param")]
public class SequenceAction_FireGameEventWithGameObject : EB.Sequence.Runtime.Action
{
	// Token: 0x06000562 RID: 1378 RVA: 0x00021E08 File Offset: 0x00020008
	[Entry]
	public void FireGameEvent()
	{
		EB.Sequence.Runtime.Event.Activate((GameObject)this.instigator.Value, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x040004FB RID: 1275
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x040004FC RID: 1276
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x040004FD RID: 1277
	[Trigger]
	private Trigger Out = new Trigger();
}
