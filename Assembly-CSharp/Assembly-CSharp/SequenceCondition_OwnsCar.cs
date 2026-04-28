using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014B RID: 331
[MenuItem(Path = "Conditions/OwnsCar")]
public class SequenceCondition_OwnsCar : Condition
{
	// Token: 0x06000723 RID: 1827 RVA: 0x0002AE00 File Offset: 0x00029000
	public override bool Update()
	{
		if (CarManager.Instance.OwnedCars.Count > 0)
		{
			this.OwnsCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.NoCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006F6 RID: 1782
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006F7 RID: 1783
	[Trigger]
	public Trigger OwnsCar = new Trigger();

	// Token: 0x040006F8 RID: 1784
	[Trigger]
	public Trigger NoCar = new Trigger();
}
