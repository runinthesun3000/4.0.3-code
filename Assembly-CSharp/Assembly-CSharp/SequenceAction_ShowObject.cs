using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FB RID: 251
[MenuItem(Path = "Actions/Show Object")]
public class SequenceAction_ShowObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000649 RID: 1609 RVA: 0x000268FC File Offset: 0x00024AFC
	[Entry]
	public void ShowObject()
	{
		foreach (string text in this._objects)
		{
			GameObject gameObject = GameObject.Find(text);
			if (gameObject != null)
			{
				if (this.isMeshRenderer)
				{
					if (gameObject.GetComponent<MeshRenderer>() != null)
					{
						gameObject.GetComponent<MeshRenderer>().enabled = this.show;
					}
					else
					{
						global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
					}
				}
				else if (gameObject.renderer != null)
				{
					gameObject.renderer.enabled = this.show;
				}
				else
				{
					global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("Object is missing! - Sequence Action Show Object", new object[0]);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005D0 RID: 1488
	[Property]
	public string[] _objects = new string[0];

	// Token: 0x040005D1 RID: 1489
	[Property]
	public bool show;

	// Token: 0x040005D2 RID: 1490
	[Property]
	public bool isMeshRenderer;

	// Token: 0x040005D3 RID: 1491
	[Trigger]
	public Trigger Finished = new Trigger();
}
