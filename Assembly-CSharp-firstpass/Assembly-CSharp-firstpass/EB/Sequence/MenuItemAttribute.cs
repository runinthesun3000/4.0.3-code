using System;

namespace EB.Sequence
{
	// Token: 0x0200011A RID: 282
	public class MenuItemAttribute : Attribute
	{
		// Token: 0x0400050A RID: 1290
		public string Path = string.Empty;

		// Token: 0x0400050B RID: 1291
		public Type VariableType;
	}
}
