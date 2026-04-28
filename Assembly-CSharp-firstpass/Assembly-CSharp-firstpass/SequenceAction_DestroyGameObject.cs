using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E2 RID: 226
[MenuItem(Path = "Actions/Destroy GameObject")]
public class SequenceAction_DestroyGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000728 RID: 1832 RVA: 0x00024258 File Offset: 0x00022458
	[Entry]
	public void Destroy()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("No Target to destroy. Sequence: " + base.Parent.name, new object[0]);
			this.Out.Invoke();
			return;
		}
		global::UnityEngine.Object.Destroy(gameObject);
		this.Out.Invoke();
	}

	// Token: 0x04000444 RID: 1092
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000445 RID: 1093
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
