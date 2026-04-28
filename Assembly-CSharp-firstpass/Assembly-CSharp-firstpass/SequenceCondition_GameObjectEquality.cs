using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[MenuItem(Path = "Conditions/Game Object Equality")]
public class SequenceCondition_GameObjectEquality : Condition
{
	// Token: 0x06000764 RID: 1892 RVA: 0x0002558C File Offset: 0x0002378C
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			GameObject gameObject = (GameObject)value;
			GameObject gameObject2 = (GameObject)value2;
			if (gameObject == gameObject2)
			{
				this.Check1.Invoke();
			}
			if (gameObject != gameObject2)
			{
				this.Check2.Invoke();
			}
		}
		else
		{
			global::EB.Debug.Log("Equality test failed, game object A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x040004A1 RID: 1185
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x040004A2 RID: 1186
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x040004A3 RID: 1187
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x040004A4 RID: 1188
	[Trigger(EditorName = "A != B")]
	public Trigger Check2 = new Trigger();
}
