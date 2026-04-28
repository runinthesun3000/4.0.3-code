using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000136 RID: 310
[MenuItem(Path = "Conditions/Is Garage Loaded")]
public class SequenceCondition_IsGarageLoaded : Condition
{
	// Token: 0x060006F2 RID: 1778 RVA: 0x00029E10 File Offset: 0x00028010
	public override bool Update()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_GARAGE");
		if (gameObject != null && gameObject.transform.childCount > 0 && gameObject.transform.GetChild(0).gameObject.activeSelf)
		{
			this.GarageLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.GarageNotLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006A4 RID: 1700
	[Trigger(EditorName = "Garage Loaded")]
	public Trigger GarageLoaded = new Trigger();

	// Token: 0x040006A5 RID: 1701
	[Trigger(EditorName = "Garage Not Loaded")]
	public Trigger GarageNotLoaded = new Trigger();

	// Token: 0x040006A6 RID: 1702
	[Property]
	public bool onlyTriggerOnce;
}
