using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[MenuItem(Path = "Actions/Set Local Position")]
public class SequenceAction_SetLocalPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000636 RID: 1590 RVA: 0x00026500 File Offset: 0x00024700
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._setPosition)
			{
				gameObject.transform.localPosition = this._localPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._localRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005BB RID: 1467
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040005BC RID: 1468
	[Property]
	public bool _setPosition = true;

	// Token: 0x040005BD RID: 1469
	[Property]
	public Vector3 _localPosition = Vector3.zero;

	// Token: 0x040005BE RID: 1470
	[Property]
	public bool _setRotation;

	// Token: 0x040005BF RID: 1471
	[Property]
	public Vector3 _localRotation = Vector3.zero;

	// Token: 0x040005C0 RID: 1472
	[Trigger]
	public Trigger Finished = new Trigger();
}
