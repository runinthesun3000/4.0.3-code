using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EA RID: 234
[MenuItem(Path = "Actions/New Random")]
public class SequenceAction_NewRandom : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000741 RID: 1857 RVA: 0x00024A5C File Offset: 0x00022C5C
	[Entry]
	public void PickANewOne()
	{
		if (this.Number != null)
		{
			int num = (int)((float)this.Number.Value);
			int num2;
			for (num2 = num; num2 == num; num2 = global::UnityEngine.Random.Range(0, this.PossibleOutcomes.Length))
			{
			}
			this.Number.Value = (float)num2;
			this.Finished.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("Number is null. Parent: " + this.ToString(), new object[0]);
		}
	}

	// Token: 0x04000467 RID: 1127
	[Property]
	public int[] PossibleOutcomes = new int[0];

	// Token: 0x04000468 RID: 1128
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = Variable.Null;

	// Token: 0x04000469 RID: 1129
	[Trigger]
	public Trigger Finished = new Trigger();
}
