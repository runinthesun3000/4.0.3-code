using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001A4 RID: 420
	public abstract class EndPoint : IDisposable
	{
		// Token: 0x06000CA1 RID: 3233 RVA: 0x00036A48 File Offset: 0x00034C48
		public EndPoint(string url, EndPointOptions options)
		{
			this.Url = url;
			this.Options = options;
			if (Hub.Instance != null)
			{
				Hub.Instance.OnUpdate += this.Update;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00036A90 File Offset: 0x00034C90
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x00036A98 File Offset: 0x00034C98
		public EndPointOptions Options { get; private set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00036AA4 File Offset: 0x00034CA4
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x00036AAC File Offset: 0x00034CAC
		public string Url { get; private set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00036AB8 File Offset: 0x00034CB8
		protected bool HasInternetConnectivity
		{
			get
			{
				return Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00036AC8 File Offset: 0x00034CC8
		public virtual void StartKeepAlive()
		{
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00036ACC File Offset: 0x00034CCC
		public virtual void StopKeepAlive()
		{
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00036AD0 File Offset: 0x00034CD0
		public virtual void Dispose()
		{
			try
			{
				if (Hub.Instance != null)
				{
					Hub.Instance.OnUpdate -= this.Update;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00036B2C File Offset: 0x00034D2C
		public virtual void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00036B34 File Offset: 0x00034D34
		public virtual Request Get(string path)
		{
			return new Request(this.Url + path, false);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00036B48 File Offset: 0x00034D48
		public virtual Request Post(string path)
		{
			return new Request(this.Url + path, true);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00036B5C File Offset: 0x00034D5C
		public virtual void AddData(string key, string value)
		{
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00036B60 File Offset: 0x00034D60
		public virtual string GetData(string key)
		{
			return string.Empty;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00036B68 File Offset: 0x00034D68
		public virtual void Update()
		{
		}

		// Token: 0x06000CB0 RID: 3248
		public abstract int Service(Request request, Action<Response> callback);

		// Token: 0x06000CB1 RID: 3249
		public abstract bool IsDone(int requestId);

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00036B6C File Offset: 0x00034D6C
		public Coroutine ServiceCoroutine(Request request, Action<Response> callback)
		{
			int num = this.Service(request, callback);
			return this.Wait(num);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00036B8C File Offset: 0x00034D8C
		public Coroutine Wait(int requestId)
		{
			return Coroutines.Run(this._Wait(requestId));
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00036B9C File Offset: 0x00034D9C
		private IEnumerator _Wait(int requestId)
		{
			while (!this.IsDone(requestId))
			{
				yield return 1;
			}
			yield break;
		}
	}
}
