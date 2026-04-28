using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[MenuItem(Path = "Actions/Enable or Disable Game Objects with Tag")]
public class SequenceAction_EnableDisableGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x06000554 RID: 1364 RVA: 0x00021AF8 File Offset: 0x0001FCF8
	[Entry]
	public void Enable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(true);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00021B3C File Offset: 0x0001FD3C
	[Entry]
	public void Disable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004EE RID: 1262
	[Property]
	public string Tag = string.Empty;

	// Token: 0x040004EF RID: 1263
	[Trigger]
	public Trigger Finished = new Trigger();
}
