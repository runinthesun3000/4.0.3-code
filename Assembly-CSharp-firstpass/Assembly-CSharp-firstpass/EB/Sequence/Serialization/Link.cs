using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class Link
	{
		// Token: 0x040004D6 RID: 1238
		public int outId;

		// Token: 0x040004D7 RID: 1239
		public string outName = string.Empty;

		// Token: 0x040004D8 RID: 1240
		public int inId;

		// Token: 0x040004D9 RID: 1241
		public string inName = string.Empty;
	}
}
