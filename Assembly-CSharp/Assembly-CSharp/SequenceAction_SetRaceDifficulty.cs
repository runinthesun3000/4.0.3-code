using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F7 RID: 247
[MenuItem(Path = "Actions/Set Race Difficulty")]
public class SequenceAction_SetRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x0600063F RID: 1599 RVA: 0x00026740 File Offset: 0x00024940
	[Entry]
	public void Set()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(this._raceId);
		raceDB.SetDifficulty(this._difficulty);
		if (this._time > 0f)
		{
			raceDB.aiTargetTime = this._time;
		}
		this.Out.Invoke();
	}

	// Token: 0x040005C7 RID: 1479
	[Property]
	public string _raceId;

	// Token: 0x040005C8 RID: 1480
	[Property]
	public string _difficulty;

	// Token: 0x040005C9 RID: 1481
	[Property]
	public float _time = -1f;

	// Token: 0x040005CA RID: 1482
	[Trigger]
	public Trigger Out = new Trigger();
}
