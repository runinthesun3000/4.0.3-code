using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000169 RID: 361
[MenuItem(Path = "Variables/AI Car", VariableType = typeof(GameObject))]
public class SequenceVariable_AICar : Variable
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x0600076B RID: 1899 RVA: 0x0002C13C File Offset: 0x0002A33C
	// (set) Token: 0x0600076C RID: 1900 RVA: 0x0002C190 File Offset: 0x0002A390
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_AI");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_AI", new object[0]);
				return null;
			}
			CarEngine componentInChildren = gameObject.GetComponentInChildren<CarEngine>();
			if (componentInChildren == null)
			{
				return null;
			}
			return componentInChildren.gameObject;
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
