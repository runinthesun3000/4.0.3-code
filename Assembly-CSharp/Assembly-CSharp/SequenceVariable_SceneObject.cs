using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000175 RID: 373
[MenuItem(Path = "Variables/Scene Object", VariableType = typeof(GameObject))]
public class SequenceVariable_SceneObject : Variable
{
	// Token: 0x17000101 RID: 257
	// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002C3F0 File Offset: 0x0002A5F0
	// (set) Token: 0x0600078D RID: 1933 RVA: 0x0002C418 File Offset: 0x0002A618
	public override object Value
	{
		get
		{
			if (GameObject.Find(this.Name) != null)
			{
				return GameObject.Find(this.Name);
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x04000767 RID: 1895
	[Property]
	public string Name = string.Empty;
}
