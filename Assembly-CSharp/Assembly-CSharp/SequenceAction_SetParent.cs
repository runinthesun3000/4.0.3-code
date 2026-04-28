using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F5 RID: 245
[MenuItem(Path = "Actions/Set Parent")]
public class SequenceAction_SetParent : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600063A RID: 1594 RVA: 0x000265E4 File Offset: 0x000247E4
	[Entry]
	public void SetParent()
	{
		GameObject gameObject = (GameObject)this.Child.Value;
		GameObject gameObject2 = (GameObject)this.NewParent.Value;
		if (gameObject == null || gameObject2 == null)
		{
			global::EB.Debug.LogError("Missing child or parent", new object[0]);
			return;
		}
		if (gameObject.transform.parent != gameObject2.transform)
		{
			gameObject.transform.parent = gameObject2.transform;
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005C3 RID: 1475
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = Variable.Null;

	// Token: 0x040005C4 RID: 1476
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable NewParent = Variable.Null;

	// Token: 0x040005C5 RID: 1477
	[Trigger]
	public Trigger Finished = new Trigger();
}
