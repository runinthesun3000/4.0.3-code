using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013D RID: 317
[MenuItem(Path = "Conditions/Is Race Complete")]
public class SequenceCondition_IsRaceComplete : Condition
{
	// Token: 0x06000705 RID: 1797 RVA: 0x0002A560 File Offset: 0x00028760
	public override bool Update()
	{
		if (!(Profile.Instance != null))
		{
			return true;
		}
		if (Profile.Instance.IsRaceWon(this._raceID))
		{
			this.Complete.Invoke();
			return false;
		}
		this.NotComplete.Invoke();
		return false;
	}

	// Token: 0x040006C6 RID: 1734
	[Property]
	public string _raceID;

	// Token: 0x040006C7 RID: 1735
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x040006C8 RID: 1736
	[Trigger]
	public Trigger NotComplete = new Trigger();
}
