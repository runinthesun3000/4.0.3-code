using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000154 RID: 340
[MenuItem(Path = "Conditions/Race Type")]
public class SequenceCondition_RaceType : Condition
{
	// Token: 0x06000735 RID: 1845 RVA: 0x0002B418 File Offset: 0x00029618
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.LAP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.Check7.Invoke();
		}
		return false;
	}

	// Token: 0x0400071B RID: 1819
	[Trigger(EditorName = "Drag")]
	public Trigger Check1 = new Trigger();

	// Token: 0x0400071C RID: 1820
	[Trigger(EditorName = "Drift")]
	public Trigger Check2 = new Trigger();

	// Token: 0x0400071D RID: 1821
	[Trigger(EditorName = "Warehouse")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400071E RID: 1822
	[Trigger(EditorName = "Heist")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400071F RID: 1823
	[Trigger(EditorName = "Lap")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000720 RID: 1824
	[Trigger(EditorName = "Speed Trap")]
	public Trigger Check6 = new Trigger();

	// Token: 0x04000721 RID: 1825
	[Trigger(EditorName = "Drift Lap")]
	public Trigger Check7 = new Trigger();
}
