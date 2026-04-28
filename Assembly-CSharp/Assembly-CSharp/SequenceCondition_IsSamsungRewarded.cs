using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000142 RID: 322
[MenuItem(Path = "Conditions/Is Samsung Rewarded")]
public class SequenceCondition_IsSamsungRewarded : Condition
{
	// Token: 0x06000711 RID: 1809 RVA: 0x0002A87C File Offset: 0x00028A7C
	public override bool Update()
	{
		if (Profile.Instance != null && Profile.Instance.SamsungRewarded)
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

	// Token: 0x040006D5 RID: 1749
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006D6 RID: 1750
	[Trigger]
	public Trigger IsRewarded = new Trigger();

	// Token: 0x040006D7 RID: 1751
	[Trigger]
	public Trigger IsNotRewarded = new Trigger();
}
