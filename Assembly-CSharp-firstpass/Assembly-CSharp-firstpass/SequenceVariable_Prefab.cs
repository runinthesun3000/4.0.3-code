using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Variables/Prefab", VariableType = typeof(GameObject))]
public class SequenceVariable_Prefab : Variable
{
	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000788 RID: 1928 RVA: 0x00025D88 File Offset: 0x00023F88
	// (set) Token: 0x06000789 RID: 1929 RVA: 0x00025D90 File Offset: 0x00023F90
	public override object Value
	{
		get
		{
			return this.Prefab;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x040004C2 RID: 1218
	[Property]
	public GameObject Prefab;
}
