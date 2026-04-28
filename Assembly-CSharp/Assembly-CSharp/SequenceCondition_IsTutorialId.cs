using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000146 RID: 326
[MenuItem(Path = "Conditions/Is Tutorial Id")]
public class SequenceCondition_IsTutorialId : Condition
{
	// Token: 0x06000719 RID: 1817 RVA: 0x0002AAF4 File Offset: 0x00028CF4
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			foreach (int num in this.TutorialIDs)
			{
				if (TutorialManager.Instance.CurrentTutorialId == num)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			this.IsTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006E2 RID: 1762
	[Property]
	public int[] TutorialIDs = new int[1];

	// Token: 0x040006E3 RID: 1763
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006E4 RID: 1764
	[Trigger]
	public Trigger IsTutorialId = new Trigger();

	// Token: 0x040006E5 RID: 1765
	[Trigger]
	public Trigger IsNotTutorialId = new Trigger();
}
