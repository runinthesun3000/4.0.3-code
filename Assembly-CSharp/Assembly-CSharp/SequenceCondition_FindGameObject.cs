using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200012D RID: 301
[MenuItem(Path = "Conditions/Find Game Object")]
public class SequenceCondition_FindGameObject : Condition
{
	// Token: 0x060006DD RID: 1757 RVA: 0x00029884 File Offset: 0x00027A84
	public override bool Update()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(this._name))
		{
			GameObject gameObject = GameObject.Find(this._name);
			if (gameObject != null)
			{
				flag = true;
				this._gameObject.Value = gameObject;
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

	// Token: 0x04000686 RID: 1670
	[Property]
	public string _name = string.Empty;

	// Token: 0x04000687 RID: 1671
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _gameObject = new Variable();

	// Token: 0x04000688 RID: 1672
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000689 RID: 1673
	[Trigger]
	public Trigger False = new Trigger();
}
