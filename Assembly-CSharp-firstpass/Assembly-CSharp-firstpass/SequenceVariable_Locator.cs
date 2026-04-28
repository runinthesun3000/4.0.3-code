using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000100 RID: 256
[MenuItem(Path = "Variables/Locator", VariableType = typeof(GameObject))]
public class SequenceVariable_Locator : Variable
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x0600077D RID: 1917 RVA: 0x00025BA0 File Offset: 0x00023DA0
	// (set) Token: 0x0600077E RID: 1918 RVA: 0x00025BB0 File Offset: 0x00023DB0
	public override object Value
	{
		get
		{
			return GameObject.Find(this.LocatorName);
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x040004BD RID: 1213
	[Property(Hint = "Scene")]
	public string targetScene = string.Empty;

	// Token: 0x040004BE RID: 1214
	[Property(Description = "Locator Name", Hint = "Locator")]
	public string LocatorName = string.Empty;
}
