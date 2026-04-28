using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000134 RID: 308
[MenuItem(Path = "Conditions/Is Engine Type")]
public class SequenceCondition_IsEngineType : Condition
{
	// Token: 0x060006EE RID: 1774 RVA: 0x00029CFC File Offset: 0x00027EFC
	public override bool Update()
	{
		if (RaceManager.Instance.PlayerCarRecipe != null)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			if (carMetaData != null)
			{
				if (carMetaData.engineType == 0)
				{
					this.Import.Invoke();
				}
				else if (carMetaData.engineType == 1)
				{
					this.Muscle.Invoke();
				}
			}
			else
			{
				Debug.LogError("MetaData is null in SequenceCondition_IsEngineType", new object[0]);
			}
		}
		else
		{
			Debug.LogError("Canot retrieve PlayerCarRecipe from RaceManager for SequenceCondition_IsEngineType", new object[0]);
		}
		return false;
	}

	// Token: 0x0400069F RID: 1695
	[Trigger]
	public Trigger Import = new Trigger();

	// Token: 0x040006A0 RID: 1696
	[Trigger]
	public Trigger Muscle = new Trigger();
}
