using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000105 RID: 261
[MenuItem(Path = "Actions/Take Results Photos")]
public class SequenceAction_TakeResultsPhotos : EB.Sequence.Runtime.Action
{
	// Token: 0x06000662 RID: 1634 RVA: 0x00027480 File Offset: 0x00025680
	[Entry]
	public void TakePlayerPhoto()
	{
		PhotoManager.Instance.TakePlayerRaceStartPhoto();
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			PhotoManager.Instance.TakeSharingPhoto();
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x000274C0 File Offset: 0x000256C0
	[Entry]
	public void TakeAIPhoto()
	{
		PhotoManager.Instance.TakeAiRaceStartPhoto();
		this.Finished.Invoke();
	}

	// Token: 0x040005F8 RID: 1528
	[Trigger]
	public Trigger Finished = new Trigger();
}
