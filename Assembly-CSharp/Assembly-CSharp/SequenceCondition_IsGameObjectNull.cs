using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000135 RID: 309
[MenuItem(Path = "Conditions/Is GameObject Null")]
public class SequenceCondition_IsGameObjectNull : Condition
{
	// Token: 0x060006F0 RID: 1776 RVA: 0x00029DB0 File Offset: 0x00027FB0
	public override bool Update()
	{
		if (this.Target.Value == null)
		{
			this.IsNull.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006A1 RID: 1697
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040006A2 RID: 1698
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x040006A3 RID: 1699
	[Trigger]
	public Trigger IsNull = new Trigger();
}
