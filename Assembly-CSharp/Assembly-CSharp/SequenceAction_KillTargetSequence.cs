using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CC RID: 204
[MenuItem(Path = "Actions/Kill Target Sequence")]
public class SequenceAction_KillTargetSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005CD RID: 1485 RVA: 0x000240C8 File Offset: 0x000222C8
	[Entry]
	public void Destroy()
	{
		if (this.sequenceName != string.Empty)
		{
			GameObject gameObject = GameObject.Find(this.sequenceName);
			if (gameObject == null)
			{
				gameObject = GameObject.Find(this.sequenceName + "(Clone)");
			}
			if (gameObject != null)
			{
				global::EB.Debug.Log("SequenceAction_KillTargetSequence Sequence Destroyed " + this.sequenceName, new object[0]);
				Sequence component = gameObject.GetComponent<Sequence>();
				component.KillSequence();
			}
			else
			{
				global::EB.Debug.Log("SequenceAction_KillTargetSequence Cannot destroy sequence " + this.sequenceName, new object[0]);
			}
		}
		else if (this.Sequence.Value != null)
		{
			Sequence component2 = ((GameObject)this.Sequence.Value).GetComponent<Sequence>();
			if (component2 != null)
			{
				component2.KillSequence();
			}
		}
		else
		{
			global::EB.Debug.Log("SequenceAction_KillTargetSequence: ERROR - No sequence name specified", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400054C RID: 1356
	[Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x0400054D RID: 1357
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x0400054E RID: 1358
	[Trigger]
	public Trigger Finished = new Trigger();
}
