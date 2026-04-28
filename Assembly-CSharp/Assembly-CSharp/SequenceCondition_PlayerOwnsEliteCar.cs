using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014F RID: 335
[MenuItem(Path = "Conditions/Player Owns Elite Car")]
public class SequenceCondition_PlayerOwnsEliteCar : Condition
{
	// Token: 0x0600072B RID: 1835 RVA: 0x0002AFEC File Offset: 0x000291EC
	public override bool Update()
	{
		bool flag = false;
		if (CarManager.Instance != null)
		{
			List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
			for (int i = 0; i < ownedCars.Count; i++)
			{
				if (ownedCars[i].recipe.IsCurrentlyElite())
				{
					flag = true;
					break;
				}
			}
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

	// Token: 0x04000706 RID: 1798
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000707 RID: 1799
	[Trigger]
	public Trigger False = new Trigger();
}
