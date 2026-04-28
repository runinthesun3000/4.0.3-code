using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000156 RID: 342
[MenuItem(Path = "Conditions/Tutorial Completed")]
public class SequenceCondition_TutorialCompleted : Condition
{
	// Token: 0x06000739 RID: 1849 RVA: 0x0002B68C File Offset: 0x0002988C
	public override bool Update()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			this.TutorialCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.TutorialNotCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000726 RID: 1830
	[Trigger(EditorName = "Tutorial Completed")]
	public Trigger TutorialCompleted = new Trigger();

	// Token: 0x04000727 RID: 1831
	[Trigger(EditorName = "Tutorial Not Completed")]
	public Trigger TutorialNotCompleted = new Trigger();

	// Token: 0x04000728 RID: 1832
	[Property]
	public bool onlyTriggerOnce;
}
