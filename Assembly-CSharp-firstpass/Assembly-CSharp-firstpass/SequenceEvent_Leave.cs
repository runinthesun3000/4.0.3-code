using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FB RID: 251
[MenuItem(Path = "Events/Leave")]
public class SequenceEvent_Leave : EB.Sequence.Runtime.Event
{
	// Token: 0x06000770 RID: 1904 RVA: 0x00025964 File Offset: 0x00023B64
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.CheckFilter(instigator, this.Source) && this.CheckFilter(target as GameObject, this.Target))
		{
			this.SourceOut.Value = instigator;
			this.TargetOut.Value = target;
			return true;
		}
		return false;
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x000259B8 File Offset: 0x00023BB8
	private bool CheckFilter(GameObject go, Variable filter)
	{
		return filter.IsNull || Utils.Contains<GameObject>(filter.Value, go);
	}

	// Token: 0x040004B5 RID: 1205
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Source = Variable.Null;

	// Token: 0x040004B6 RID: 1206
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040004B7 RID: 1207
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable SourceOut = Variable.Null;

	// Token: 0x040004B8 RID: 1208
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable TargetOut = Variable.Null;
}
