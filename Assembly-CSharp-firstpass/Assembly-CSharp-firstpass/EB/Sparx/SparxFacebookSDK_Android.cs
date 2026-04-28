using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000134 RID: 308
	public class SparxFacebookSDK_Android : MonoBehaviour
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x0002AE04 File Offset: 0x00029004
		private void OnAuthorize(string access_token)
		{
			Debug.Log("!*!*!*Facebook Authorize: Success - access_token = " + access_token, new object[0]);
			object obj = new Hashtable { { "access_token", access_token } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0002AE4C File Offset: 0x0002904C
		private void OnAuthorizeFailed(string cancel)
		{
			bool flag = false;
			bool.TryParse(cancel, out flag);
			string text = string.Empty;
			if (flag)
			{
				text = "ID_SPARX_ERROR_FACEBOOK_CANCELED";
				Debug.Log("!*!*!*Facebook Authorize: Failed - Cancelled by user", new object[0]);
			}
			else
			{
				text = "ID_SPARX_ERROR_FACEBOOK";
				Debug.LogError("!*!*!*Facebook Authorize: Failed - Facebook error while authorizing", new object[0]);
			}
			object obj = new Hashtable { { "err", text } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0002AEC8 File Offset: 0x000290C8
		private void OnStreamPostSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook StreamPost: Success - values = " + values, new object[0]);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0002AEE0 File Offset: 0x000290E0
		private void OnStreamPostFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook StreamPost: Failed - error = " + error, new object[0]);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002AEF8 File Offset: 0x000290F8
		private void OnRequestSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Request: Success - values = " + values, new object[0]);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002AF10 File Offset: 0x00029110
		private void OnRequestFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Request: Failed - error = " + error, new object[0]);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0002AF28 File Offset: 0x00029128
		private void OnInviteSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Invite: Success - values = " + values, new object[0]);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002AF40 File Offset: 0x00029140
		private void OnInviteFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Invite: Failed - error = " + error, new object[0]);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0002AF58 File Offset: 0x00029158
		private void OnDialog(string data)
		{
			Debug.Log("!*!*!*Facebook OnDialog - data = " + data, new object[0]);
		}

		// Token: 0x04000572 RID: 1394
		public EventEmitter Emitter = new EventEmitter();
	}
}
