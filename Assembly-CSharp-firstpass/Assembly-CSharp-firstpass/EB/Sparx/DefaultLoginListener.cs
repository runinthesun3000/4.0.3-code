using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000138 RID: 312
	public class DefaultLoginListener : LoginListener
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x0002B1D8 File Offset: 0x000293D8
		public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
		{
			if ((flags & LoginScreenFlags.NameSelect) != LoginScreenFlags.None)
			{
				Hub.Instance.LoginManager.SelectName("newb" + Hub.Instance.LoginManager.LocalUserId, delegate(string err)
				{
				});
			}
			else
			{
				Hub.Instance.LoginManager.LoginGuest();
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0002B248 File Offset: 0x00029448
		public void CloseLoginScreen()
		{
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0002B24C File Offset: 0x0002944C
		public void EnableInput(bool enabled)
		{
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0002B250 File Offset: 0x00029450
		public void OnLoggedIn()
		{
			Util.BroadcastMessage("OnLoggedIn");
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0002B25C File Offset: 0x0002945C
		public void OnLoginFailed(string error, bool silent, bool fatal)
		{
			Util.BroadcastMessage("OnLoginFailed", error);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0002B26C File Offset: 0x0002946C
		public void OnDisconnected(string error)
		{
			Util.BroadcastMessage("OnDisconnected", error);
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0002B27C File Offset: 0x0002947C
		public void OnOfflineDataLoaded()
		{
			Util.BroadcastMessage("OnOfflineDataLoaded");
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0002B288 File Offset: 0x00029488
		public void OnNewVersionRequired(string storeUrl)
		{
			Util.BroadcastMessage("OnNewVersionRequired", storeUrl);
		}
	}
}
