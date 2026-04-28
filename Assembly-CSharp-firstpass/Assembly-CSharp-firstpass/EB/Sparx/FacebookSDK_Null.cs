using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000135 RID: 309
	public class FacebookSDK_Null : FacebookSDK
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x0002AF78 File Offset: 0x00029178
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0002AF80 File Offset: 0x00029180
		public void Logout()
		{
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002AF84 File Offset: 0x00029184
		public void Init(string appId, Action callback)
		{
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002AF88 File Offset: 0x00029188
		public void Invite(string message)
		{
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002AF8C File Offset: 0x0002918C
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002AF90 File Offset: 0x00029190
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0002AF94 File Offset: 0x00029194
		public void Buy(string itemId)
		{
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002AF98 File Offset: 0x00029198
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002AF9C File Offset: 0x0002919C
		public bool IsLoggedIn()
		{
			return false;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002AFA0 File Offset: 0x000291A0
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
		}
	}
}
