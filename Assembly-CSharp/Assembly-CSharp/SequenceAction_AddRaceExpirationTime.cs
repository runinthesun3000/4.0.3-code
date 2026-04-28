using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000A9 RID: 169
[MenuItem(Path = "Actions/Add Race Expiration Time")]
public class SequenceAction_AddRaceExpirationTime : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000536 RID: 1334 RVA: 0x00021254 File Offset: 0x0001F454
	[Entry]
	public void AddExpirationTime()
	{
		string text = this._raceId.Value.ToString();
		if (this.AddExpiryTimeIfNotPlayed && Profile.Instance.IsRacePlayed(text))
		{
			this.Done.Invoke();
			return;
		}
		Profile.Instance.AddBossPinkSlipExpiryTime(RaceDB.GetClass(text), Time.Now + Tuning.Instance.BossPinkSlipRaceTimeLimit);
		this.Done.Invoke();
	}

	// Token: 0x040004CF RID: 1231
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x040004D0 RID: 1232
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int RaceMode = 4;

	// Token: 0x040004D1 RID: 1233
	[Property]
	public bool AddExpiryTimeIfNotPlayed = true;

	// Token: 0x040004D2 RID: 1234
	[Trigger]
	public Trigger Done = new Trigger();
}
