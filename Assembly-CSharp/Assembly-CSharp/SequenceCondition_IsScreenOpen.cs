using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000143 RID: 323
[MenuItem(Path = "Conditions/Is Screen Open")]
public class SequenceCondition_IsScreenOpen : Condition
{
	// Token: 0x06000713 RID: 1811 RVA: 0x0002A90C File Offset: 0x00028B0C
	public override bool Update()
	{
		if (ScreenManager.Instance.IsScreenOpen(this.ScreenName))
		{
			this.IsOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006D8 RID: 1752
	[Property]
	public string ScreenName = string.Empty;

	// Token: 0x040006D9 RID: 1753
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006DA RID: 1754
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x040006DB RID: 1755
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
