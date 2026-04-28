using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000132 RID: 306
	public interface FacebookSDK
	{
		// Token: 0x0600089C RID: 2204
		void Init(string appId, Action callback);

		// Token: 0x0600089D RID: 2205
		void Authorize(bool silent, string[] scope, Action<string, string> callback);

		// Token: 0x0600089E RID: 2206
		void Logout();

		// Token: 0x0600089F RID: 2207
		void Invite(string message);

		// Token: 0x060008A0 RID: 2208
		void Request(string to, string message, string dataStr, Action<string, object> callback);

		// Token: 0x060008A1 RID: 2209
		void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL);

		// Token: 0x060008A2 RID: 2210
		void Buy(string itemId);

		// Token: 0x060008A3 RID: 2211
		void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback);

		// Token: 0x060008A4 RID: 2212
		bool IsLoggedIn();

		// Token: 0x060008A5 RID: 2213
		void CheckPermissions(string[] scope, Action<bool> callback);
	}
}
