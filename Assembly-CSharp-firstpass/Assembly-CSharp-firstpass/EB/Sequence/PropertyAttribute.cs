using System;

namespace EB.Sequence
{
	// Token: 0x02000115 RID: 277
	public class PropertyAttribute : Attribute
	{
		// Token: 0x040004FD RID: 1277
		public string Description = string.Empty;

		// Token: 0x040004FE RID: 1278
		public Type MapTo;

		// Token: 0x040004FF RID: 1279
		public string Hint = string.Empty;

		// Token: 0x04000500 RID: 1280
		public bool NonEditable;
	}
}
