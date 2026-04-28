using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000141 RID: 321
[MenuItem(Path = "Conditions/Is Race Wars Trials Running")]
public class SequenceCondition_IsRaceWarsTrialsRunning : Condition
{
	// Token: 0x0600070F RID: 1807 RVA: 0x0002A7E8 File Offset: 0x000289E8
	public override bool Update()
	{
		bool flag = false;
		if (TournamentManager.Instance != null && TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			flag = true;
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

	// Token: 0x040006D3 RID: 1747
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006D4 RID: 1748
	[Trigger]
	public Trigger False = new Trigger();
}
