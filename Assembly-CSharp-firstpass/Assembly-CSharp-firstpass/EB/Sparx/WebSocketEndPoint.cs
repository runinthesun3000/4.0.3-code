using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x02000194 RID: 404
	public class WebSocketEndPoint : HttpEndPoint
	{
		// Token: 0x06000C10 RID: 3088 RVA: 0x000350F4 File Offset: 0x000332F4
		public WebSocketEndPoint(string endPoint, EndPointOptions options)
			: base(WebSocketEndPoint.MakeHttpEndpoint(endPoint), options)
		{
			this._wsUrl = new Uri(endPoint);
			this._socket = new TalkWebSocket();
			this._socket.ActivityTimeout = options.ActivityTimeout;
			this._socket.OnError += this.OnError;
			if (options.KeepAlive)
			{
				this.ConnectIfNeeded();
			}
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0003516C File Offset: 0x0003336C
		private static string MakeHttpEndpoint(string endPoint)
		{
			return endPoint.Replace("wss://", "https://").Replace("ws://", "http://");
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00035190 File Offset: 0x00033390
		public override void Dispose()
		{
			base.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x000351B8 File Offset: 0x000333B8
		private void OnError(string error)
		{
			if (base.Options.KeepAlive)
			{
				this._deferred.Defer(new Action(delegate
				{
					Coroutines.SetTimeout(delegate
					{
						Debug.Log("Reconnecting", new object[0]);
						this.ConnectIfNeeded();
					}, 1000);
				}), new object[0]);
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x000351F8 File Offset: 0x000333F8
		private void ConnectIfNeeded()
		{
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._wsUrl, base.Options.Protocol, base.Options.Key);
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00035244 File Offset: 0x00033444
		public override void Update()
		{
			base.Update();
			this._deferred.Dispatch();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00035258 File Offset: 0x00033458
		public override void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			this.ConnectIfNeeded();
			this._socket.RPC(name, args, delegate(string err, object result)
			{
				this._deferred.Defer(callback, new object[] { err, result });
			});
		}

		// Token: 0x040006DA RID: 1754
		private TalkWebSocket _socket;

		// Token: 0x040006DB RID: 1755
		private Deferred _deferred = new Deferred(8);

		// Token: 0x040006DC RID: 1756
		private Uri _wsUrl;
	}
}
