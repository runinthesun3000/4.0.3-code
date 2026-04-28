using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BA RID: 186
[MenuItem(Path = "Actions/Fire Generic Game Event")]
public class SequenceAction_FireGenericGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x06000564 RID: 1380 RVA: 0x00021E74 File Offset: 0x00020074
	[Entry]
	public void FireGameEvent()
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = new SequenceEvent_GenericGameEvent.GenericGameEventTarget(this.gameEventName, this.instigator);
		Event.Activate(null, genericGameEventTarget, typeof(SequenceEvent_GenericGameEvent));
		this.Out.Invoke();
	}

	// Token: 0x040004FE RID: 1278
	[Property]
	public string gameEventName = string.Empty;

	// Token: 0x040004FF RID: 1279
	[Variable(ExpectedType = typeof(object), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x04000500 RID: 1280
	[Trigger]
	private Trigger Out = new Trigger();
}
