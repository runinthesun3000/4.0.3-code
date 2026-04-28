using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BE RID: 190
[MenuItem(Path = "Actions/Get Last Finished Race Info")]
public class SequenceAction_GetLastFinishedRaceInfo : EB.Sequence.Runtime.Action
{
	// Token: 0x06000571 RID: 1393 RVA: 0x000220C0 File Offset: 0x000202C0
	[Entry]
	public void Evaluate()
	{
		this._lastRaceId.Value = Profile.Instance.JustFinishedRaceId;
		this._lastRaceClass.Value = RaceDB.GetClass(Profile.Instance.JustFinishedRaceId).ToString();
		this._lastRaceMode.Value = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId).ToString();
		this._nextPinkSlipRaceId.Value = PinkSlipUI.GetNextPinkSlipRaceId();
		this.Evaluated.Invoke();
	}

	// Token: 0x04000509 RID: 1289
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceId = Variable.Null;

	// Token: 0x0400050A RID: 1290
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceClass = Variable.Null;

	// Token: 0x0400050B RID: 1291
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceMode = Variable.Null;

	// Token: 0x0400050C RID: 1292
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _nextPinkSlipRaceId = Variable.Null;

	// Token: 0x0400050D RID: 1293
	[Trigger]
	public Trigger Evaluated = new Trigger();
}
