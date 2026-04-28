using System;

namespace EB.Sparx
{
	// Token: 0x0200013B RID: 315
	public interface ApplicationPauseListener
	{
		// Token: 0x060008EF RID: 2287
		void OnWaitingForPing();

		// Token: 0x060008F0 RID: 2288
		void OnPingReceived();
	}
}
