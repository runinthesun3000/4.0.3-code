using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EC RID: 236
[MenuItem(Path = "Actions/Rotate")]
public class SequenceAction_Rotate : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000747 RID: 1863 RVA: 0x00024C38 File Offset: 0x00022E38
	[Entry]
	public void Rotate()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("No Target to rotate", new object[0]);
			return;
		}
		gameObject.transform.rotation = Quaternion.Euler(this.X, this.Y, this.Z);
	}

	// Token: 0x0400046D RID: 1133
	[Property]
	public float X;

	// Token: 0x0400046E RID: 1134
	[Property]
	public float Y;

	// Token: 0x0400046F RID: 1135
	[Property]
	public float Z;

	// Token: 0x04000470 RID: 1136
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;
}
