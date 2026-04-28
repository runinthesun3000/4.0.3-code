using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[MenuItem(Path = "Actions/Set Label String")]
public class SequenceAction_SetLabelString : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000634 RID: 1588 RVA: 0x00026480 File Offset: 0x00024680
	[Entry]
	public void Set()
	{
		GameObject gameObject = GameObject.Find(this.ParentName);
		if (gameObject != null)
		{
			UIUtils.SetLabelContents(gameObject, this.LabelName, this.StringId);
		}
		this.Out.Invoke();
	}

	// Token: 0x040005B7 RID: 1463
	[Property]
	public string StringId = string.Empty;

	// Token: 0x040005B8 RID: 1464
	[Property]
	public string ParentName = string.Empty;

	// Token: 0x040005B9 RID: 1465
	[Property]
	public string LabelName = string.Empty;

	// Token: 0x040005BA RID: 1466
	[Trigger]
	public Trigger Out = new Trigger();
}
