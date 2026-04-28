using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[MenuItem(Path = "Actions/Play Animations In Children")]
public class SequenceAction_PlayAnimationsInChildren : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000606 RID: 1542 RVA: 0x0002518C File Offset: 0x0002338C
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			foreach (Animation animation in gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.GetClipCount() > 0)
				{
					animation.Play();
				}
			}
		}
		else
		{
			global::EB.Debug.LogWarning("ANIMATION CANNOT BE PLAYED ON TARGET. TARGET DOES NOT EXIST.", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400057F RID: 1407
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000580 RID: 1408
	[Trigger]
	public Trigger Finished = new Trigger();
}
