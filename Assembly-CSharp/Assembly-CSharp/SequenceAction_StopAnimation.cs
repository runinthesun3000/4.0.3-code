using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Actions/Stop Animation")]
public class SequenceAction_StopAnimation : EB.Sequence.Runtime.Action
{
	// Token: 0x0600065E RID: 1630 RVA: 0x00027348 File Offset: 0x00025548
	[Entry]
	public void StopAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			if (this.animName != string.Empty)
			{
				if (gameObject.animation.GetClip(this.animName) != null)
				{
					gameObject.animation.Stop(this.animName);
				}
			}
			else
			{
				gameObject.animation.Stop();
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005F1 RID: 1521
	[Property]
	public string animName = string.Empty;

	// Token: 0x040005F2 RID: 1522
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040005F3 RID: 1523
	[Trigger]
	public Trigger Finished = new Trigger();
}
