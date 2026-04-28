using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000170 RID: 368
[MenuItem(Path = "Variables/Player Car", VariableType = typeof(GameObject))]
public class SequenceVariable_PlayerCar : Variable
{
	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06000780 RID: 1920 RVA: 0x0002C2C4 File Offset: 0x0002A4C4
	// (set) Token: 0x06000781 RID: 1921 RVA: 0x0002C318 File Offset: 0x0002A518
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_PLAYER", new object[0]);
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
