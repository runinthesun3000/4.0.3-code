using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000132 RID: 306
[MenuItem(Path = "Conditions/Is Class Complete")]
public class SequenceCondition_IsClassComplete : Condition
{
	// Token: 0x060006EA RID: 1770 RVA: 0x00029B24 File Offset: 0x00027D24
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			if (Profile.Instance.IsRaceClassCompleted((MapManager.Class)this._mapClass, (RaceDB.RACE_MODE)this._raceMode))
			{
				this.Complete.Invoke();
			}
			else
			{
				this.NotComplete.Invoke();
			}
		}
		return false;
	}

	// Token: 0x04000697 RID: 1687
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x04000698 RID: 1688
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int _raceMode = 3;

	// Token: 0x04000699 RID: 1689
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x0400069A RID: 1690
	[Trigger]
	public Trigger NotComplete = new Trigger();
}
