using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000152 RID: 338
[MenuItem(Path = "Conditions/Race Mode")]
public class SequenceCondition_RaceMode : Condition
{
	// Token: 0x06000731 RID: 1841 RVA: 0x0002B224 File Offset: 0x00029424
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.raceMode == RaceDB.RACE_MODE.LADDER)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.DAILY)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.STORY)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.MISC)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			this.Check7.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			this.Check8.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this.Check9.Invoke();
		}
		return false;
	}

	// Token: 0x0400070F RID: 1807
	[Trigger(EditorName = "Ladder")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000710 RID: 1808
	[Trigger(EditorName = "Daily")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000711 RID: 1809
	[Trigger(EditorName = "Challenge")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000712 RID: 1810
	[Trigger(EditorName = "Story")]
	public Trigger Check4 = new Trigger();

	// Token: 0x04000713 RID: 1811
	[Trigger(EditorName = "Boss Pink Slip")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000714 RID: 1812
	[Trigger(EditorName = "Misc")]
	public Trigger Check6 = new Trigger();

	// Token: 0x04000715 RID: 1813
	[Trigger(EditorName = "Online")]
	public Trigger Check7 = new Trigger();

	// Token: 0x04000716 RID: 1814
	[Trigger(EditorName = "Test Track")]
	public Trigger Check8 = new Trigger();

	// Token: 0x04000717 RID: 1815
	[Trigger(EditorName = "Race Wars")]
	public Trigger Check9 = new Trigger();
}
