using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000144 RID: 324
[MenuItem(Path = "Conditions/Is Sony Rewarded")]
public class SequenceCondition_IsSonyRewarded : Condition
{
	// Token: 0x06000715 RID: 1813 RVA: 0x0002A984 File Offset: 0x00028B84
	public override bool Update()
	{
		if (Profile.Instance != null && Profile.Instance.SonyRewarded)
		{
			this.IsRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006DC RID: 1756
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006DD RID: 1757
	[Trigger]
	public Trigger IsRewarded = new Trigger();

	// Token: 0x040006DE RID: 1758
	[Trigger]
	public Trigger IsNotRewarded = new Trigger();
}
