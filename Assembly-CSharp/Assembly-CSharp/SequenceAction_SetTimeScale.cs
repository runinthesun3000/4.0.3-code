using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[MenuItem(Path = "Actions/Set Time Scale")]
public class SequenceAction_SetTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x06000644 RID: 1604 RVA: 0x000267FC File Offset: 0x000249FC
	[Entry]
	public void Set()
	{
		Time.timeScale = this._timeScale;
		this.Out.Invoke();
	}

	// Token: 0x040005CC RID: 1484
	[Property]
	public float _timeScale = 1f;

	// Token: 0x040005CD RID: 1485
	[Trigger]
	public Trigger Out = new Trigger();
}
