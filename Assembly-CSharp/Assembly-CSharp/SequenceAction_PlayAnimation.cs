using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E1 RID: 225
[MenuItem(Path = "Actions/Play Animation")]
public class SequenceAction_PlayAnimation : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000602 RID: 1538 RVA: 0x00024CC8 File Offset: 0x00022EC8
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			if (this.animName != string.Empty)
			{
				if (gameObject.animation.GetClip(this.animName) != null)
				{
					gameObject.animation[this.animName].speed = this.speed;
					gameObject.animation.Play(this.animName);
				}
				else
				{
					global::EB.Debug.LogWarning("NO ANIMATION FOUND WITH NAME: " + this.animName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("NO ANIMATION SPECIFIED", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("ANIMATION CANNOT BE PLAYED ON TARGET. TARGET DOES NOT EXIST.", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000575 RID: 1397
	[Property]
	public string animName = string.Empty;

	// Token: 0x04000576 RID: 1398
	[Property]
	public float speed = 1f;

	// Token: 0x04000577 RID: 1399
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000578 RID: 1400
	[Trigger]
	public Trigger Finished = new Trigger();
}
