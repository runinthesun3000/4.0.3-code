using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[MenuItem(Path = "Actions/Find Child By Name")]
public class SequenceAction_FindChildByName : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600072A RID: 1834 RVA: 0x00024300 File Offset: 0x00022500
	[Entry]
	public void In()
	{
		GameObject value = this.Parent.GetValue<GameObject>();
		if (value != null)
		{
			this.Child.Value = Util.GetObjectExactMatch(this.Parent.GetValue<GameObject>(), this.Name);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000446 RID: 1094
	[Variable(ExpectedType = typeof(GameObject))]
	public new Variable Parent = new Variable();

	// Token: 0x04000447 RID: 1095
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = new Variable();

	// Token: 0x04000448 RID: 1096
	[Property]
	public string Name = string.Empty;

	// Token: 0x04000449 RID: 1097
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
