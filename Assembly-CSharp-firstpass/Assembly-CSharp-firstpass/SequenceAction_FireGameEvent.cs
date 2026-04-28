using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E4 RID: 228
[MenuItem(Path = "Actions/Fire Game Event")]
public class SequenceAction_FireGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x0600072C RID: 1836 RVA: 0x00024374 File Offset: 0x00022574
	[Entry]
	public void FireGameEvent()
	{
		Event.Activate(null, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x0400044A RID: 1098
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x0400044B RID: 1099
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
