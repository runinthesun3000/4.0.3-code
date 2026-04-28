using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014A RID: 330
[MenuItem(Path = "Conditions/Number In Range")]
public class SequenceCondition_NumberInRange : Condition
{
	// Token: 0x06000721 RID: 1825 RVA: 0x0002AD88 File Offset: 0x00028F88
	public override bool Update()
	{
		float num = (float)this.A.Value;
		if (num > this._greaterThan && num < this._lessThan)
		{
			this.InRange.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006F1 RID: 1777
	[Trigger(EditorName = "InRange")]
	public Trigger InRange = new Trigger();

	// Token: 0x040006F2 RID: 1778
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x040006F3 RID: 1779
	[Property]
	public float _greaterThan;

	// Token: 0x040006F4 RID: 1780
	[Property]
	public float _lessThan;

	// Token: 0x040006F5 RID: 1781
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;
}
