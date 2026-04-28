using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BF RID: 191
[MenuItem(Path = "Actions/Get Next Tutorial Sequence")]
public class SequenceAction_GetNextTutorialSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06000573 RID: 1395 RVA: 0x00022188 File Offset: 0x00020388
	[Entry]
	public void Run()
	{
		this.LastCompletedTutorialId.Value = Profile.Instance.LastCompletedTutorialId;
		int nextTutorialId = Profile.Instance.GetNextTutorialId();
		this.SequenceName.Value = "sequence_tutorial_" + nextTutorialId.ToString();
		this.TutorialCompleted.Value = (float)Convert.ToInt16(nextTutorialId > 17);
		TutorialManager.Instance.ActivateNextAvailableTutorial(nextTutorialId);
		this.Finished.Invoke();
	}

	// Token: 0x0400050E RID: 1294
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x0400050F RID: 1295
	[Variable(ExpectedType = typeof(int), Direction = Direction.Out)]
	public Variable LastCompletedTutorialId = Variable.Null;

	// Token: 0x04000510 RID: 1296
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable TutorialCompleted = Variable.Null;

	// Token: 0x04000511 RID: 1297
	[Trigger]
	public Trigger Finished = new Trigger();
}
