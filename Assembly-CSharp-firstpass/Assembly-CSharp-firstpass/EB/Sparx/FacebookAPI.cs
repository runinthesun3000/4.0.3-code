using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000120 RID: 288
	public class FacebookAPI
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x00027C2C File Offset: 0x00025E2C
		public FacebookAPI(string access_token)
		{
			this._accessToken = access_token;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00027C3C File Offset: 0x00025E3C
		public Coroutine Post(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("POST", uri, parameters, callback));
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00027C54 File Offset: 0x00025E54
		public Coroutine Get(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("GET", uri, parameters, callback));
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00027C6C File Offset: 0x00025E6C
		private int GetStatusCode(WWW www)
		{
			string text;
			if (www.responseHeaders.TryGetValue("STATUS", out text))
			{
				string[] array = text.Split(new char[] { ' ' });
				if (array.Length > 2)
				{
					int num = 0;
					int.TryParse(array[1], out num);
					return num;
				}
			}
			return 0;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00027CBC File Offset: 0x00025EBC
		private static WWWForm BuildForm(Hashtable options)
		{
			WWWForm wwwform = new WWWForm();
			options.Remove("access_token");
			foreach (object obj in options)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				object key = dictionaryEntry.Key;
				object value = dictionaryEntry.Value;
				string text = value.ToString();
				if (value is byte[])
				{
					wwwform.AddBinaryData(key.ToString(), (byte[])value);
				}
				else
				{
					if (value is ICollection)
					{
						text = JSON.Stringify(value);
					}
					wwwform.AddField(key.ToString(), text);
				}
			}
			return wwwform;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00027D98 File Offset: 0x00025F98
		private IEnumerator _Graph(string method, string uri, Hashtable parameters, Action<string, object> callback)
		{
			string url = "https://graph.facebook.com" + uri;
			if (parameters == null)
			{
				parameters = new Hashtable();
			}
			string lastError = string.Empty;
			for (int i = 0; i < 5; i++)
			{
				WWW www = null;
				if (method == "POST")
				{
					WWWForm form = FacebookAPI.BuildForm(parameters);
					www = new WWW(url + "?access_token=" + this._accessToken, form);
				}
				else
				{
					parameters["access_token"] = this._accessToken;
					www = new WWW(url + "?" + QueryString.Stringify(parameters));
				}
				Debug.Log("url: " + www.url, new object[0]);
				yield return www;
				int status = this.GetStatusCode(www);
				if (string.IsNullOrEmpty(www.error))
				{
					string text = www.text;
					try
					{
						Debug.Log("FbResult: " + text, new object[0]);
						object result = JSON.Parse(text);
						callback(null, result);
						yield break;
					}
					catch
					{
					}
				}
				else
				{
					if (status >= 400 && status <= 499)
					{
						lastError = www.error;
						break;
					}
					Debug.Log("Error headers: {0}", new object[] { www.responseHeaders });
					lastError = www.error;
					yield return new WaitForSeconds(0.5f);
				}
			}
			callback(lastError, null);
			yield break;
		}

		// Token: 0x04000519 RID: 1305
		private const int _numRetries = 5;

		// Token: 0x0400051A RID: 1306
		private string _accessToken;
	}
}
