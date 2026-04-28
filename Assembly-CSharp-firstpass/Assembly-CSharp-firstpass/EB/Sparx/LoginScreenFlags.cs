using System;

namespace EB.Sparx
{
	// Token: 0x0200013E RID: 318
	public enum LoginScreenFlags
	{
		// Token: 0x04000577 RID: 1399
		None,
		// Token: 0x04000578 RID: 1400
		AllowSkip,
		// Token: 0x04000579 RID: 1401
		NameSelect,
		// Token: 0x0400057A RID: 1402
		AccountMerge = 4,
		// Token: 0x0400057B RID: 1403
		CreateAccount = 8,
		// Token: 0x0400057C RID: 1404
		InvalidCredential = 16,
		// Token: 0x0400057D RID: 1405
		ShowGuestSignin = 32,
		// Token: 0x0400057E RID: 1406
		AllowBackout = 64
	}
}
