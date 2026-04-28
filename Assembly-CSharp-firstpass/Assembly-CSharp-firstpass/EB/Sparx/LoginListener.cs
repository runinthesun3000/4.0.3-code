using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013F RID: 319
	public interface LoginListener
	{
		// Token: 0x060008FE RID: 2302
		void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error);

		// Token: 0x060008FF RID: 2303
		void CloseLoginScreen();

		// Token: 0x06000900 RID: 2304
		void EnableInput(bool enabled);

		// Token: 0x06000901 RID: 2305
		void OnLoggedIn();

		// Token: 0x06000902 RID: 2306
		void OnLoginFailed(string error, bool silent, bool fatal);

		// Token: 0x06000903 RID: 2307
		void OnDisconnected(string error);

		// Token: 0x06000904 RID: 2308
		void OnOfflineDataLoaded();

		// Token: 0x06000905 RID: 2309
		void OnNewVersionRequired(string storeUrl);
	}
}
