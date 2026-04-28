using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E0 RID: 224
[MenuItem(Path = "Actions/Override PinkSlip PI")]
public class SequenceAction_OverridePinkSlipPI : EB.Sequence.Runtime.Action
{
	// Token: 0x06000600 RID: 1536 RVA: 0x00024C5C File Offset: 0x00022E5C
	[Entry]
	public void Run()
	{
		string nextPinkSlipRaceId = PinkSlipUI.GetNextPinkSlipRaceId();
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(nextPinkSlipRaceId);
		raceDB.OverrideAICarType(RaceDB.CAR_TYPE.PINK_SLIP_MATCHED);
		this.OnComplete.Invoke();
	}

	// Token: 0x04000574 RID: 1396
	[Trigger]
	public Trigger OnComplete = new Trigger();
}
