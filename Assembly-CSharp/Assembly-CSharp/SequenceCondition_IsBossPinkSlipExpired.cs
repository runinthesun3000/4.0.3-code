using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000131 RID: 305
[MenuItem(Path = "Conditions/Is Boss PinkSlip Expired")]
public class SequenceCondition_IsBossPinkSlipExpired : Condition
{
	// Token: 0x060006E8 RID: 1768 RVA: 0x00029A54 File Offset: 0x00027C54
	public override bool Update()
	{
		string text = string.Empty;
		List<string> raceIds = RaceDB.GetRaceIds((MapManager.Class)this._tier, RaceDB.RACE_MODE.BOSS_PINK_SLIP);
		if (raceIds != null && raceIds.Count > 0)
		{
			text = raceIds[0];
		}
		int bossPinkSlipExpiryTime = Profile.Instance.GetBossPinkSlipExpiryTime((MapManager.Class)this._tier);
		if (bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_DISABLED || bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_ENABLED || bossPinkSlipExpiryTime > Time.Now)
		{
			this.IsNotExpired.Invoke();
		}
		else
		{
			this.IsExpired.Invoke();
		}
		return !this.OnlyCheckOnce;
	}

	// Token: 0x04000693 RID: 1683
	[Property(MapTo = typeof(MapManager.Class))]
	public int _tier = 1;

	// Token: 0x04000694 RID: 1684
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000695 RID: 1685
	[Trigger]
	public Trigger IsExpired = new Trigger();

	// Token: 0x04000696 RID: 1686
	[Trigger]
	public Trigger IsNotExpired = new Trigger();
}
