using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E9 RID: 233
[MenuItem(Path = "Actions/Restart Race")]
public class SequenceAction_RestartRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600061E RID: 1566 RVA: 0x00025F48 File Offset: 0x00024148
	[Entry]
	public void Restart()
	{
		ScreenManager.Instance.CloseScreen("HudUI");
		Setup.Instance.Restart();
		this.Out.Invoke();
	}

	// Token: 0x040005A2 RID: 1442
	[Trigger]
	public Trigger Out = new Trigger();
}
