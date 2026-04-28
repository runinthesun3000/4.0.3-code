using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000138 RID: 312
[MenuItem(Path = "Conditions/Car Is Past Distance")]
public class SequenceCondition_IsPastDistance : Condition
{
	// Token: 0x060006F6 RID: 1782 RVA: 0x00029F28 File Offset: 0x00028128
	public override bool Activate()
	{
		GameObject value = this.Target.GetValue<GameObject>();
		if (value != null)
		{
			this._carControl = value.GetComponentInChildren<CarController>();
		}
		else
		{
			global::EB.Debug.LogWarning("Target is NULL | NodeId: {0}", new object[] { base.Id });
		}
		return base.Activate();
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x00029F84 File Offset: 0x00028184
	public override bool Update()
	{
		if (this._carControl == null)
		{
			global::EB.Debug.LogWarning("Could not find CarController component on Target | NodeId: {0}", new object[] { base.Id });
			this.AutoCheck = false;
			return false;
		}
		if (this._carControl.DistanceTravelled > this.Distance)
		{
			this.IsPastDistance.Invoke();
			if (this.OnlyCheckOnce || this.CheckUntilTrue)
			{
				return false;
			}
		}
		else if (this._carControl.DistanceTravelled < this.Distance)
		{
			this.IsNotPastDistance.Invoke();
			if (this.OnlyCheckOnce && !this.CheckUntilTrue)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006A9 RID: 1705
	[Property]
	public float Distance;

	// Token: 0x040006AA RID: 1706
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006AB RID: 1707
	[Property]
	public bool CheckUntilTrue;

	// Token: 0x040006AC RID: 1708
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040006AD RID: 1709
	[Trigger]
	public Trigger IsPastDistance = new Trigger();

	// Token: 0x040006AE RID: 1710
	[Trigger]
	public Trigger IsNotPastDistance = new Trigger();

	// Token: 0x040006AF RID: 1711
	private CarController _carControl;
}
