using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B2 RID: 178
[MenuItem(Path = "Actions/Destroy Game Objects with Tag")]
public class SequenceAction_DestroyGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x0600054F RID: 1359 RVA: 0x00021930 File Offset: 0x0001FB30
	[Entry]
	public void Destroy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004E9 RID: 1257
	[Property]
	public string Tag = string.Empty;

	// Token: 0x040004EA RID: 1258
	[Trigger]
	public Trigger Finished = new Trigger();
}
