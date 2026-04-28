using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000171 RID: 369
[MenuItem(Path = "Variables/Player Stat", VariableType = typeof(float))]
public class SequenceVariable_PlayerStat : Variable
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x06000783 RID: 1923 RVA: 0x0002C338 File Offset: 0x0002A538
	public override object Value
	{
		get
		{
			if (StatManager.Instance != null)
			{
				return StatManager.Instance.GetStat((StatManager.STAT_TYPE)this._statType);
			}
			return null;
		}
	}

	// Token: 0x04000762 RID: 1890
	[Property(MapTo = typeof(StatManager.STAT_TYPE))]
	public int _statType = 2;
}
