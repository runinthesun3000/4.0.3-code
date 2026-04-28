using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EE RID: 238
[MenuItem(Path = "Actions/Send Message")]
public class SequenceAction_SendMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600074C RID: 1868 RVA: 0x00024E44 File Offset: 0x00023044
	[Entry]
	public void Fire()
	{
		GameObject gameObject = (GameObject)this.target.Value;
		if (gameObject != null && this.arg.Value != null)
		{
			gameObject.SendMessage(this.functionName, this.arg.Value, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject != null)
		{
			gameObject.SendMessage(this.functionName, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject == null)
		{
			global::EB.Debug.LogWarning("GameObject is null at: " + this.ToString(), new object[0]);
		}
		else if (this.arg.Value == null)
		{
			global::EB.Debug.LogWarning("Argument is null at: " + this.ToString(), new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000477 RID: 1143
	[Property]
	public string functionName = string.Empty;

	// Token: 0x04000478 RID: 1144
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable target = Variable.Null;

	// Token: 0x04000479 RID: 1145
	[Variable]
	public Variable arg = Variable.Null;

	// Token: 0x0400047A RID: 1146
	[Trigger]
	public Trigger Finished = new Trigger();
}
