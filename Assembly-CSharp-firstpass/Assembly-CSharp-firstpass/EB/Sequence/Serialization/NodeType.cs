using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public enum NodeType
	{
		// Token: 0x040004EE RID: 1262
		None,
		// Token: 0x040004EF RID: 1263
		Event,
		// Token: 0x040004F0 RID: 1264
		Action,
		// Token: 0x040004F1 RID: 1265
		Condition,
		// Token: 0x040004F2 RID: 1266
		Variable
	}
}
