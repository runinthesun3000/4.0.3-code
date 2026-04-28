using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000AE RID: 174
[MenuItem(Path = "Actions/Copy Position")]
public class SequenceAction_CopyPosition : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000543 RID: 1347 RVA: 0x000214DC File Offset: 0x0001F6DC
	[Entry]
	public void Copy()
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("'From' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogWarning("'To' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject == null || gameObject2 == null)
		{
			this.Out.Invoke();
			return;
		}
		if (this._copyPosition)
		{
			gameObject2.transform.localPosition = gameObject.transform.localPosition + this._localPositionOffset;
			gameObject2.transform.position += this._positionOffset;
		}
		if (this._copyRotation)
		{
			gameObject2.transform.localRotation = Quaternion.Euler(gameObject.transform.localEulerAngles + this._localRotationOffset);
			gameObject2.transform.Rotate(this._rotationOffset);
		}
		this.Out.Invoke();
	}

	// Token: 0x040004D9 RID: 1241
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x040004DA RID: 1242
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x040004DB RID: 1243
	[Property]
	public bool _copyPosition = true;

	// Token: 0x040004DC RID: 1244
	[Property]
	public Vector3 _positionOffset = Vector3.zero;

	// Token: 0x040004DD RID: 1245
	[Property]
	public Vector3 _localPositionOffset = Vector3.zero;

	// Token: 0x040004DE RID: 1246
	[Property]
	public bool _copyRotation = true;

	// Token: 0x040004DF RID: 1247
	[Property]
	public Vector3 _rotationOffset = Vector3.zero;

	// Token: 0x040004E0 RID: 1248
	[Property]
	public Vector3 _localRotationOffset = Vector3.zero;

	// Token: 0x040004E1 RID: 1249
	[Trigger]
	public Trigger Out = new Trigger();
}
