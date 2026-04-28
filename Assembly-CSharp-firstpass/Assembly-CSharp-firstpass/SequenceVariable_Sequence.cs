using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Variables/Sequence", VariableType = typeof(GameObject))]
public class SequenceVariable_Sequence : Variable
{
	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x0600078B RID: 1931 RVA: 0x00025DB4 File Offset: 0x00023FB4
	// (set) Token: 0x0600078C RID: 1932 RVA: 0x00025E18 File Offset: 0x00024018
	public override object Value
	{
		get
		{
			if (this.sequenceObject == null)
			{
				this.sequenceObject = GameObject.Find(this.SequenceId);
				if (this.sequenceObject == null)
				{
					global::EB.Debug.Log("SEQUENCEVARIABLE_SEQUENCE ERROR - CANNOT FIND SEQUENCE " + this.SequenceId, new object[0]);
					return null;
				}
			}
			return this.sequenceObject;
		}
		set
		{
			this.sequenceObject = (GameObject)value;
			this.SequenceId = this.sequenceObject.name;
		}
	}

	// Token: 0x040004C3 RID: 1219
	[Property(Hint = "Sequence", NonEditable = true)]
	public string SequenceId = string.Empty;

	// Token: 0x040004C4 RID: 1220
	private GameObject sequenceObject;
}
