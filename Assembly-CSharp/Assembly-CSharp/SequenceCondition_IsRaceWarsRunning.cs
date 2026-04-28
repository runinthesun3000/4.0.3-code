using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000140 RID: 320
[MenuItem(Path = "Conditions/Is Race Wars Running")]
public class SequenceCondition_IsRaceWarsRunning : Condition
{
	// Token: 0x0600070D RID: 1805 RVA: 0x0002A77C File Offset: 0x0002897C
	public override bool Update()
	{
		bool flag = false;
		if (RaceWarsManager.Instance != null)
		{
			flag = RaceWarsManager.Instance.RaceWarsOn;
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

	// Token: 0x040006D1 RID: 1745
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006D2 RID: 1746
	[Trigger]
	public Trigger False = new Trigger();
}
