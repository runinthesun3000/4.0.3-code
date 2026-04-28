using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F7 RID: 247
[MenuItem(Path = "Conditions/In Range")]
public class SequenceCondition_InRange : Condition
{
	// Token: 0x06000766 RID: 1894 RVA: 0x0002565C File Offset: 0x0002385C
	public override bool Update()
	{
		GameObject gameObject = (GameObject)this.A.Value;
		GameObject gameObject2 = (GameObject)this.B.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: A is null", new object[0]);
			return false;
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: B is null", new object[0]);
			return false;
		}
		Vector3 vector = gameObject.transform.position - gameObject2.transform.position;
		if (this.OnlyXZ)
		{
			vector.y = 0f;
		}
		float magnitude = vector.magnitude;
		if (magnitude <= this.Distance)
		{
			this.InRange.Invoke();
		}
		else
		{
			this.OutOfRange.Invoke();
		}
		return false;
	}

	// Token: 0x040004A5 RID: 1189
	[Property]
	public float Distance;

	// Token: 0x040004A6 RID: 1190
	[Property]
	public bool OnlyXZ = true;

	// Token: 0x040004A7 RID: 1191
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x040004A8 RID: 1192
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x040004A9 RID: 1193
	[Trigger]
	public Trigger InRange = new Trigger();

	// Token: 0x040004AA RID: 1194
	[Trigger]
	public Trigger OutOfRange = new Trigger();
}
