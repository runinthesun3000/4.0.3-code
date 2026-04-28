using System;

namespace EB.Sequence
{
	// Token: 0x02000117 RID: 279
	public class VariableAttribute : Attribute
	{
		// Token: 0x04000505 RID: 1285
		public Type ExpectedType;

		// Token: 0x04000506 RID: 1286
		public Direction Direction;

		// Token: 0x04000507 RID: 1287
		public bool Show = true;
	}
}
