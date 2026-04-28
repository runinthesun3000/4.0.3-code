using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EF RID: 239
[MenuItem(Path = "Actions/Set Layer")]
public class SequenceAction_SetLayer : EB.Sequence.Runtime.Action
{
	// Token: 0x0600074E RID: 1870 RVA: 0x00024F48 File Offset: 0x00023148
	public override void Init()
	{
		base.Init();
		if (!string.IsNullOrEmpty(this.Layer))
		{
			this._layer = LayerMask.NameToLayer(this.Layer);
		}
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x00024F74 File Offset: 0x00023174
	[Entry]
	public void SetLayer()
	{
		GameObject[] objectList = Utils.GetObjectList<GameObject>(this.Target.Value);
		foreach (GameObject gameObject in objectList)
		{
			if (gameObject != null)
			{
				gameObject.layer = this._layer;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400047B RID: 1147
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400047C RID: 1148
	[Property]
	public string Layer = string.Empty;

	// Token: 0x0400047D RID: 1149
	private int _layer;

	// Token: 0x0400047E RID: 1150
	[Trigger]
	public Trigger Finished = new Trigger();
}
