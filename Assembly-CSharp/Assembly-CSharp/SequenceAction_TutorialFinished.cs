using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011B RID: 283
[MenuItem(Path = "Actions/Tutorial Finished")]
public class SequenceAction_TutorialFinished : EB.Sequence.Runtime.Action
{
	// Token: 0x060006AD RID: 1709 RVA: 0x00028E28 File Offset: 0x00027028
	[Entry]
	public void In()
	{
		Profile.Instance.LastCompletedTutorialId = Profile.Instance.GetNextTutorialId();
		this.Out.Invoke();
	}

	// Token: 0x04000654 RID: 1620
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
