using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000153 RID: 339
[MenuItem(Path = "Conditions/Race Started")]
public class SequenceCondition_RaceStarted : Condition
{
	// Token: 0x06000733 RID: 1843 RVA: 0x0002B358 File Offset: 0x00029558
	public override bool Update()
	{
		if (RaceManager.Instance.RaceStarted)
		{
			this.RaceStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.RaceNotStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000718 RID: 1816
	[Trigger(EditorName = "Race Started")]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x04000719 RID: 1817
	[Trigger(EditorName = "Race Not Started")]
	public Trigger RaceNotStarted = new Trigger();

	// Token: 0x0400071A RID: 1818
	[Property]
	public bool onlyTriggerOnce;
}
