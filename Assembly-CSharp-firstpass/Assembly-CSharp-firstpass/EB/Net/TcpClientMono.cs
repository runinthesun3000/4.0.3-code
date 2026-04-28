using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000D0 RID: 208
	public class TcpClientMono : ITcpClient
	{
		// Token: 0x06000663 RID: 1635 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public TcpClientMono(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientMono.RefCount++;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001FDEC File Offset: 0x0001DFEC
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001FDFC File Offset: 0x0001DFFC
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509Certificate2 x509Certificate = new X509Certificate2(certData);
				string text = Encoding.ToHexString(x509Certificate.GetCertHash(), 0);
				TcpClientMono._validCerts.Add(text);
				Debug.Log("got cert hash: " + text, new object[0]);
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001FE7C File Offset: 0x0001E07C
		private bool TryConnect(string hostname, IPAddress ip, int port, int connectTimeout)
		{
			Debug.Log("Try connect " + ip, new object[0]);
			IAsyncResult asyncResult = this._client.BeginConnect(ip, port, null, null);
			DateTime dateTime = DateTime.Now + TimeSpan.FromMilliseconds((double)connectTimeout);
			while (!asyncResult.IsCompleted && DateTime.Now < dateTime)
			{
				Thread.Sleep(100);
			}
			if (!asyncResult.IsCompleted)
			{
				return false;
			}
			this._client.EndConnect(asyncResult);
			if (!this._client.Connected)
			{
				Debug.LogError("Failed to connect to " + ip, new object[0]);
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				this._ssl = new SslStream(this._stream, true, new RemoteCertificateValidationCallback(this.RemoteCertificateValidationCallback), null);
				try
				{
					this._ssl.AuthenticateAsClient(hostname);
				}
				catch (Exception ex)
				{
					Debug.LogError("Failed to authenticate: " + ex, new object[0]);
					return false;
				}
				this._stream = this._ssl;
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001FFF4 File Offset: 0x0001E1F4
		public bool Connect(string host, int port, int connectTimeout)
		{
			IPAddress[] array = DNS.Lookup(host);
			if (array.Length == 0)
			{
				Debug.LogError("failed to lookup " + host, new object[0]);
			}
			foreach (IPAddress ipaddress in array)
			{
				if (this.TryConnect(host, ipaddress, port, connectTimeout))
				{
					DNS.StoreLast(host, ipaddress);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0002005C File Offset: 0x0001E25C
		public void Close()
		{
			TcpClientMono.RefCount--;
			try
			{
				if (this._ssl != null)
				{
					this._ssl.Dispose();
				}
			}
			catch
			{
			}
			this._ssl = null;
			try
			{
				if (this._client != null)
				{
					IDisposable client = this._client;
					client.Dispose();
				}
			}
			catch
			{
			}
			this._client = null;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000200FC File Offset: 0x0001E2FC
		private bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			string text = Encoding.ToHexString(certificate.GetCertHash(), 0);
			Debug.Log("checking cert hash: " + text, new object[0]);
			foreach (string text2 in TcpClientMono._validCerts)
			{
				if (text == text2)
				{
					return true;
				}
			}
			Debug.LogError("Cant find certificate in pinned certificate!", new object[0]);
			return false;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000201A4 File Offset: 0x0001E3A4
		private void CheckRead()
		{
			if (this._stream == null)
			{
				return;
			}
			if (this._async != null)
			{
				if (this._async.IsCompleted)
				{
					this._readCount = this._stream.EndRead(this._async);
					this._readOffset = 0;
					this._async = null;
					if (this._readCount > 0)
					{
						this.LastTime = DateTime.Now;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00020248 File Offset: 0x0001E448
		public int Read(byte[] buffer, int offset, int count)
		{
			this.CheckRead();
			int num = 0;
			if (this.Available > 0)
			{
				num = Mathf.Min(count, this.Available);
				Array.Copy(this._readBuffer, this._readOffset, buffer, offset, num);
				this._readOffset += num;
			}
			return num;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0002029C File Offset: 0x0001E49C
		public void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x000202AC File Offset: 0x0001E4AC
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x000202BC File Offset: 0x0001E4BC
		public int ReadTimeout
		{
			get
			{
				return this._client.ReceiveTimeout;
			}
			set
			{
				this._client.ReceiveTimeout = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x000202CC File Offset: 0x0001E4CC
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x000202DC File Offset: 0x0001E4DC
		public int WriteTimeout
		{
			get
			{
				return this._client.SendTimeout;
			}
			set
			{
				this._client.SendTimeout = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000202EC File Offset: 0x0001E4EC
		public bool Connected
		{
			get
			{
				return this._client.Connected && (this._ssl == null || this._ssl.IsAuthenticated);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00020324 File Offset: 0x0001E524
		public bool DataAvailable
		{
			get
			{
				this.CheckRead();
				return this.Available > 0;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00020338 File Offset: 0x0001E538
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00020340 File Offset: 0x0001E540
		public DateTime LastTime { get; private set; }

		// Token: 0x040003C9 RID: 969
		private TcpClient _client;

		// Token: 0x040003CA RID: 970
		private NetworkStream _net;

		// Token: 0x040003CB RID: 971
		private NetworkFailure _error;

		// Token: 0x040003CC RID: 972
		private SslStream _ssl;

		// Token: 0x040003CD RID: 973
		private Stream _stream;

		// Token: 0x040003CE RID: 974
		private bool _secure;

		// Token: 0x040003CF RID: 975
		private IAsyncResult _async;

		// Token: 0x040003D0 RID: 976
		private byte[] _readBuffer;

		// Token: 0x040003D1 RID: 977
		private int _readCount;

		// Token: 0x040003D2 RID: 978
		private int _readOffset;

		// Token: 0x040003D3 RID: 979
		private static int RefCount = 0;

		// Token: 0x040003D4 RID: 980
		private static List<string> _validCerts = new List<string>();
	}
}
