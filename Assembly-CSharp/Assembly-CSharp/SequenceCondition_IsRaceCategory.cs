using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013C RID: 316
[MenuItem(Path = "Conditions/Current Race Is Category")]
public class SequenceCondition_IsRaceCategory : Condition
{
	// Token: 0x06000703 RID: 1795 RVA: 0x0002A448 File Offset: 0x00028648
	public override bool Update()
	{
		RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
		RaceDB.RACE_TYPE race_TYPE = RaceDB.RACE_TYPE.DRAG;
		if (this.CheckType)
		{
			race_TYPE = (RaceDB.RACE_TYPE)((int)Enum.Parse(typeof(RaceDB.RACE_TYPE), this.RaceType));
		}
		RaceDB.RACE_MODE race_MODE = RaceDB.RACE_MODE.STORY;
		if (this.CheckMode)
		{
			race_MODE = (RaceDB.RACE_MODE)((int)Enum.Parse(typeof(RaceDB.RACE_MODE), this.RaceMode));
		}
		bool flag = false;
		if (raceData != null)
		{
			if (this.CheckType && this.CheckMode)
			{
				flag = raceData.RaceType == race_TYPE && raceData.raceMode == race_MODE;
			}
			else if (this.CheckType)
			{
				flag = raceData.RaceType == race_TYPE;
			}
			else if (this.CheckMode)
			{
				flag = raceData.raceMode == race_MODE;
			}
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006C0 RID: 1728
	[Property]
	public bool CheckType;

	// Token: 0x040006C1 RID: 1729
	[Property]
	public string RaceType;

	// Token: 0x040006C2 RID: 1730
	[Property]
	public bool CheckMode;

	// Token: 0x040006C3 RID: 1731
	[Property]
	public string RaceMode = string.Empty;

	// Token: 0x040006C4 RID: 1732
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006C5 RID: 1733
	[Trigger]
	public Trigger False = new Trigger();
}
