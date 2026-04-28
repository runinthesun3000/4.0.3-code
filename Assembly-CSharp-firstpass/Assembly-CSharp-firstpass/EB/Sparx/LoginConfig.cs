using System;

namespace EB.Sparx
{
	// Token: 0x02000163 RID: 355
	public class LoginConfig
	{
		// Token: 0x04000610 RID: 1552
		public LoginListener Listener;

		// Token: 0x04000611 RID: 1553
		public bool RequireName;

		// Token: 0x04000612 RID: 1554
		public Type LoginManagerType = typeof(LoginManagerKabam);
	}
}
