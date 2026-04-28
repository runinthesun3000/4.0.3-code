using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001AF RID: 431
	public class QosProbe : IDisposable
	{
		// Token: 0x06000D27 RID: 3367 RVA: 0x00037650 File Offset: 0x00035850
		public QosProbe(int numProbes, int timeoutMs, int size, string hostname, int port)
		{
			this._num = numProbes;
			this._sent = 0;
			this._size = size;
			this._host = hostname;
			this._port = port;
			this._timeout = timeoutMs;
			this._min = 2.14748365E+09f;
			this._max = 0f;
			int num = 10000;
			while (this._client == null)
			{
				try
				{
					this._client = new UdpClient(num, AddressFamily.InterNetwork);
				}
				catch
				{
					num++;
				}
			}
			Debug.Log(string.Concat(new object[] { "QosProbe Bound to ", num, " for  ", hostname }), new object[0]);
			this.SendProbe();
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000D28 RID: 3368 RVA: 0x00037730 File Offset: 0x00035930
		// (remove) Token: 0x06000D29 RID: 3369 RVA: 0x0003774C File Offset: 0x0003594C
		public event Action OnComplete;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000D2A RID: 3370 RVA: 0x00037768 File Offset: 0x00035968
		// (remove) Token: 0x06000D2B RID: 3371 RVA: 0x00037784 File Offset: 0x00035984
		public event Action<string> OnError;

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x000377A0 File Offset: 0x000359A0
		public int AvgPing
		{
			get
			{
				if (this._received == 0)
				{
					return 0;
				}
				return Mathf.RoundToInt(this._sum / (float)this._received);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000377D0 File Offset: 0x000359D0
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x000377D8 File Offset: 0x000359D8
		public void Dispose()
		{
			this.OnComplete = null;
			try
			{
				this._client.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00037820 File Offset: 0x00035A20
		private void SendProbe()
		{
			if (this._sent < this._num)
			{
				Coroutines.Run(this._Send());
			}
			else if (this.OnComplete != null)
			{
				this.OnComplete();
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00037868 File Offset: 0x00035A68
		private IEnumerator _Send()
		{
			this._sent++;
			byte[] bytes = Crypto.RandomBytes(this._size);
			if (this._hostEntry == null)
			{
				IAsyncResult dns = Dns.BeginGetHostAddresses(this._host, null, null);
				while (!dns.IsCompleted)
				{
					yield return 1;
				}
				try
				{
					IPAddress[] ips = Dns.EndGetHostAddresses(dns);
					foreach (IPAddress ip in ips)
					{
						if (ip.AddressFamily == AddressFamily.InterNetwork)
						{
							this._hostEntry = ip;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (this._hostEntry == null && this.OnError != null)
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_FAILED_DNS"));
				yield break;
			}
			IPEndPoint ep = new IPEndPoint(this._hostEntry, this._port);
			try
			{
				this._client.Send(bytes, bytes.Length, ep);
			}
			catch
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				yield break;
			}
			float ping = 0f;
			DateTime start = DateTime.Now;
			IAsyncResult async = this._client.BeginReceive(delegate(IAsyncResult ar)
			{
				ping = (float)(DateTime.Now - start).TotalMilliseconds;
			}, null);
			float timeout = Time.realtimeSinceStartup + (float)this._timeout / 1000f;
			while (!async.IsCompleted)
			{
				if (Time.realtimeSinceStartup >= timeout)
				{
					Debug.LogWarning("QosProbe timed out to " + this._host, new object[0]);
					yield return new WaitForFixedUpdate();
					this.SendProbe();
					yield break;
				}
				yield return 1;
			}
			this._received++;
			this._data = this._client.EndReceive(async, ref ep);
			this._sum += ping;
			this._max = Mathf.Max(this._max, ping);
			this._min = Mathf.Min(this._min, ping);
			this.SendProbe();
			yield break;
		}

		// Token: 0x0400075D RID: 1885
		private UdpClient _client;

		// Token: 0x0400075E RID: 1886
		private int _sent;

		// Token: 0x0400075F RID: 1887
		private int _received;

		// Token: 0x04000760 RID: 1888
		private int _size;

		// Token: 0x04000761 RID: 1889
		private int _num;

		// Token: 0x04000762 RID: 1890
		private string _host;

		// Token: 0x04000763 RID: 1891
		private int _port;

		// Token: 0x04000764 RID: 1892
		private int _timeout;

		// Token: 0x04000765 RID: 1893
		private IPAddress _hostEntry;

		// Token: 0x04000766 RID: 1894
		private byte[] _data;

		// Token: 0x04000767 RID: 1895
		private float _sum;

		// Token: 0x04000768 RID: 1896
		private float _min;

		// Token: 0x04000769 RID: 1897
		private float _max;
	}
}
