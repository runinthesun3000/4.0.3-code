using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013E RID: 318
[MenuItem(Path = "Conditions/Current Race Is RaceId")]
public class SequenceCondition_IsRaceId : Condition
{
	// Token: 0x06000707 RID: 1799 RVA: 0x0002A5DC File Offset: 0x000287DC
	public override bool Update()
	{
		if (RaceManager.Instance.RaceData != null && RaceManager.Instance.RaceData.raceID.Equals(this.RaceId))
		{
			this.IsRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006C9 RID: 1737
	[Property]
	public string RaceId = string.Empty;

	// Token: 0x040006CA RID: 1738
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006CB RID: 1739
	[Trigger]
	public Trigger IsRaceId = new Trigger();

	// Token: 0x040006CC RID: 1740
	[Trigger]
	public Trigger IsNotRaceId = new Trigger();
}
