using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016F RID: 367
[MenuItem(Path = "Variables/Main Camera", VariableType = typeof(GameObject))]
public class SequenceVariable_MainCamera : Variable
{
	// Token: 0x170000FC RID: 252
	// (get) Token: 0x0600077D RID: 1917 RVA: 0x0002C28C File Offset: 0x0002A48C
	// (set) Token: 0x0600077E RID: 1918 RVA: 0x0002C2AC File Offset: 0x0002A4AC
	public override object Value
	{
		get
		{
			if (Camera.main != null)
			{
				return Camera.main.gameObject;
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
