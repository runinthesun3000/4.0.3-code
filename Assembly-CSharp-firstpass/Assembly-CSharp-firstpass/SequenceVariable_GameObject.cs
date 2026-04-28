using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Variables/GameObject", VariableType = typeof(GameObject))]
public class SequenceVariable_GameObject : Variable
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000777 RID: 1911 RVA: 0x00025A9C File Offset: 0x00023C9C
	// (set) Token: 0x06000778 RID: 1912 RVA: 0x00025AA4 File Offset: 0x00023CA4
	public override object Value
	{
		get
		{
			return this.GameObject;
		}
		set
		{
			this.GameObject = value as GameObject;
			base.ValueChanged();
		}
	}

	// Token: 0x040004BB RID: 1211
	private GameObject GameObject;
}
