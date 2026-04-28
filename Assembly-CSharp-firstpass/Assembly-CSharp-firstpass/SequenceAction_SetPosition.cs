using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F0 RID: 240
[MenuItem(Path = "Actions/Set Position")]
public class SequenceAction_SetPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000751 RID: 1873 RVA: 0x00025010 File Offset: 0x00023210
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._local)
			{
				gameObject.transform.localPosition = this._newPosition;
			}
			else
			{
				gameObject.transform.position = this._newPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._newRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400047F RID: 1151
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000480 RID: 1152
	[Property]
	public Vector3 _newPosition = Vector3.zero;

	// Token: 0x04000481 RID: 1153
	[Property]
	public Vector3 _newRotation = Vector3.zero;

	// Token: 0x04000482 RID: 1154
	[Property]
	public bool _local;

	// Token: 0x04000483 RID: 1155
	[Property]
	public bool _setRotation;

	// Token: 0x04000484 RID: 1156
	[Trigger]
	public Trigger Finished = new Trigger();
}
