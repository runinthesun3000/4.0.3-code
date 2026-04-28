using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using EB.Collections;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000193 RID: 403
	public class HttpEndPoint : EndPoint
	{
		// Token: 0x06000BFE RID: 3070 RVA: 0x000349E4 File Offset: 0x00032BE4
		public HttpEndPoint(string endPoint, EndPointOptions options)
			: base(endPoint, options)
		{
			if (options.Key != null)
			{
				this._hmac = Hmac.Sha1(options.Key);
			}
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00034A48 File Offset: 0x00032C48
		public override void Dispose()
		{
			this.StopKeepAlive();
			base.Dispose();
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00034A58 File Offset: 0x00032C58
		public override void StartKeepAlive()
		{
			this.StopKeepAlive();
			if (base.Options.KeepAlive && base.Options.KeepAliveInterval > 0 && !string.IsNullOrEmpty(base.Options.KeepAliveUrl))
			{
				this._interval = Coroutines.SetInterval(new Action(this.OnInterval), base.Options.KeepAliveInterval * 1000 / 4);
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00034AD8 File Offset: 0x00032CD8
		public override void StopKeepAlive()
		{
			Coroutines.ClearInterval(this._interval);
			this._interval = null;
			this._lastActivity = -1;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00034AF4 File Offset: 0x00032CF4
		private void OnInterval()
		{
			if (this._lastActivity > 0 && Time.Now - this._lastActivity > base.Options.KeepAliveInterval)
			{
				Request request = this.Post(base.Options.KeepAliveUrl);
				this.Service(request, delegate(Response r)
				{
					if (!r.sucessful && r.fatal)
					{
						Hub.Instance.FatalError(r.localizedError);
					}
				});
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00034B68 File Offset: 0x00032D68
		public override void AddData(string name, string value)
		{
			this._data[name] = value;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00034B78 File Offset: 0x00032D78
		public override string GetData(string key)
		{
			object obj = this._data[key];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00034BA4 File Offset: 0x00032DA4
		private Request Prepare(Request r)
		{
			foreach (object obj in this._data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				r.AddQuery(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
			return r;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00034C28 File Offset: 0x00032E28
		public override int Service(Request request, Action<Response> callback)
		{
			request.userData = callback;
			request.id = this._nextId++;
			this._queue.Enqueue(request);
			this.ServiceNext();
			return request.id;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00034C6C File Offset: 0x00032E6C
		public override bool IsDone(int requestId)
		{
			return this._doneId >= requestId;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00034C7C File Offset: 0x00032E7C
		private void ServiceNext()
		{
			if (this._current != null)
			{
				return;
			}
			if (this._queue.Count > 0)
			{
				this._current = this._queue.Dequeue();
				this.Prepare(this._current);
				Coroutines.Run(this.Fetch(this._current));
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00034CD8 File Offset: 0x00032ED8
		private string Sign(Request r, string method, string data)
		{
			if (base.Options.Key != null)
			{
				StringBuilder stringBuilder = new StringBuilder(2048);
				stringBuilder.Append(method);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.Host);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.Path);
				stringBuilder.Append("\n");
				stringBuilder.Append(data);
				stringBuilder.Append("\n");
				byte[] array = this._hmac.Hash(Encoding.GetBytes(stringBuilder.ToString()));
				return Encoding.ToBase64String(array);
			}
			return string.Empty;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00034D8C File Offset: 0x00032F8C
		private WebRequest Generate(Request r, int retry)
		{
			if (Time.Valid)
			{
				r.AddQuery("ts", Time.Now);
			}
			if (retry > 0)
			{
				r.AddQuery("retry", retry);
			}
			WebRequest webRequest;
			if (r.isPost)
			{
				if (!r.data.ContainsKey("nonce"))
				{
					r.AddData("nonce", Nonce.Generate());
				}
				string text = JSON.Stringify(r.data);
				byte[] bytes = Encoding.GetBytes(text);
				string text2 = this.Sign(r, "POST", text);
				r.AddQuery("sig", text2);
				Hashtable hashtable = new Hashtable();
				hashtable["Content-Type"] = "application/json";
				Debug.Log("Post: " + r.url + "\n" + text, new object[0]);
				webRequest = new WebRequest(r.url, bytes, hashtable);
			}
			else
			{
				r.query.Remove("sig");
				string text3 = this.Sign(r, "GET", QueryString.StringifySorted(r.query));
				r.AddQuery("sig", text3);
				Debug.Log("Get: " + r.url, new object[0]);
				webRequest = new WebRequest(r.url);
			}
			webRequest.OnDataCallback = r.dataCallback;
			webRequest.OnHeaders = r.headersCallback;
			webRequest.Start();
			return webRequest;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00034EF8 File Offset: 0x000330F8
		private IEnumerator Fetch(Request req)
		{
			Response res = new Response(req);
			if ((DateTime.Now - HttpEndPoint._lastMemoryCheck).TotalSeconds > 2.0)
			{
				Memory.Update(10000);
				HttpEndPoint._lastMemoryCheck = DateTime.Now;
			}
			int kNumRetries = req.numRetries;
			for (int i = 0; i <= kNumRetries; i++)
			{
				if (!base.HasInternetConnectivity)
				{
					Debug.Log("No internet connectivity", new object[0]);
					res.error = "ID_SPARX_ERROR_NOT_CONNECTED";
					res.fatal = true;
					break;
				}
				if (i > 1)
				{
					yield return new WaitForSeconds(Mathf.Pow(2f, (float)i));
				}
				if (SafeValue.Breach || Memory.Breach)
				{
					res.fatal = true;
					res.error = "ID_SPARX_ERROR_UNKNOWN";
					break;
				}
				WebRequest www = this.Generate(req, i);
				while (!www.isDone)
				{
					yield return 1;
				}
				res.timeTaken = www.responseTime;
				if (www.failure == NetworkFailure.None)
				{
					NewRelicPlugin.LogHttpRequest(www.url, www.statusCode, www.NRTimer, www.bytesSent, www.bytesRecieved, www.text);
				}
				else
				{
					NewRelicPlugin.LogHttpFailure(www.url, www.NRTimer, www.failure);
				}
				if (string.IsNullOrEmpty(www.error) && req.dataCallback != null)
				{
					res.sucessful = true;
					res.fatal = false;
					res.sessionError = false;
					break;
				}
				if (string.IsNullOrEmpty(www.error) && !string.IsNullOrEmpty(www.text))
				{
					res.text = www.text ?? string.Empty;
					Debug.Log("Result: " + res.text, new object[0]);
					res.result = null;
					res.error = null;
					try
					{
						object obj = JSON.Parse(www.text);
						if (obj == null)
						{
							res.error = "Failed to decode json: " + www.text;
						}
						else if (obj is Hashtable)
						{
							Hashtable response = obj as Hashtable;
							res.result = response["result"];
							res.error = response["err"];
							Time.Now = Dot.Integer("ts", response, Time.Now);
							this._lastActivity = Time.Now;
						}
						else
						{
							res.error = "Obj is " + obj.ToString();
						}
					}
					catch (Exception ex2)
					{
						Exception ex = ex2;
						Debug.LogWarning("failed to decode www " + ex, new object[0]);
						res.error = ex;
					}
					if (res.result != null)
					{
						if (res.result is Hashtable)
						{
							res.hashtable = (Hashtable)res.result;
						}
						else if (res.result is ArrayList)
						{
							res.arrayList = (ArrayList)res.result;
						}
						else if (res.result is double)
						{
							res.number = (double)res.result;
						}
						else if (res.result is string)
						{
							res.str = (string)res.result;
						}
					}
					if (res.error == null)
					{
						res.sucessful = true;
						res.fatal = false;
						res.sessionError = false;
						break;
					}
					res.fatal = Dot.Bool("fatal", res.hashtable, true);
					res.sessionError = Dot.Bool("invalid_session", res.hashtable, false);
					if (!Dot.Bool("retry", res.hashtable, true))
					{
						break;
					}
				}
				else
				{
					if (www.statusCode != 0)
					{
						this.PrintError(req, www);
					}
					res.error = www.error ?? "unknown";
					res.fatal = true;
					if (www.statusCode >= 400 && www.statusCode <= 499)
					{
						break;
					}
				}
			}
			this.OnComplete(res);
			yield break;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00034F24 File Offset: 0x00033124
		private void PrintError(Request r, WebRequest www)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Url: ",
				r.url,
				" Error: ",
				www.error ?? "null",
				" Status: ",
				www.statusCode
			}), new object[0]);
			if (www.responseHeaders != null && www.responseHeaders.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in www.responseHeaders)
				{
					Debug.LogError("Error Header: {0}:{1}", new object[]
					{
						keyValuePair.Key ?? string.Empty,
						keyValuePair.Value ?? string.Empty
					});
				}
			}
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0003503C File Offset: 0x0003323C
		private void OnComplete(Response result)
		{
			Request request = result.request;
			if (this._current != result.request)
			{
				Debug.LogError("Something went seriously wrong in the service queue", new object[0]);
			}
			if (request.userData != null && request.userData is Action<Response>)
			{
				Action<Response> action = (Action<Response>)request.userData;
				action(result);
			}
			this._doneId = this._current.id;
			this._current = null;
			this.ServiceNext();
		}

		// Token: 0x040006CF RID: 1743
		private const string SessionKey = "stoken";

		// Token: 0x040006D0 RID: 1744
		private EB.Collections.Queue<Request> _queue = new EB.Collections.Queue<Request>();

		// Token: 0x040006D1 RID: 1745
		private Hashtable _data = new Hashtable();

		// Token: 0x040006D2 RID: 1746
		private Request _current;

		// Token: 0x040006D3 RID: 1747
		private int _nextId = 1;

		// Token: 0x040006D4 RID: 1748
		private int _doneId;

		// Token: 0x040006D5 RID: 1749
		private object _interval;

		// Token: 0x040006D6 RID: 1750
		private int _lastActivity = -1;

		// Token: 0x040006D7 RID: 1751
		private Hmac _hmac;

		// Token: 0x040006D8 RID: 1752
		private static DateTime _lastMemoryCheck = DateTime.Now;
	}
}
