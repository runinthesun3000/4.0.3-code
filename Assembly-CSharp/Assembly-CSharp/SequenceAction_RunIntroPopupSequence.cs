using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EA RID: 234
[MenuItem(Path = "Actions/Run Intro Popup Sequence")]
public class SequenceAction_RunIntroPopupSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06000620 RID: 1568 RVA: 0x00025F90 File Offset: 0x00024190
	[Entry]
	public void Run()
	{
		PopupSequenceManager.Instance.OnSequenceEnd = delegate
		{
			this.OnComplete.Invoke();
		};
		PopupSequenceManager.Instance.StartSequence();
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x00025FC0 File Offset: 0x000241C0
	[Entry]
	public void StopManager()
	{
		PopupSequenceManager.Instance.StopSequence();
	}

	// Token: 0x040005A3 RID: 1443
	[Trigger]
	public Trigger OnComplete = new Trigger();
}
