using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Tls;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000CD RID: 205
	public class TcpClientBouncy : ITcpClient
	{
		// Token: 0x0600064B RID: 1611 RVA: 0x0001F720 File Offset: 0x0001D920
		public TcpClientBouncy(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientBouncy.RefCount++;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0001F790 File Offset: 0x0001D990
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001F798 File Offset: 0x0001D998
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509CertificateParser x509CertificateParser = new X509CertificateParser();
				X509Certificate x509Certificate = x509CertificateParser.ReadCertificate(certData);
				if (x509Certificate != null)
				{
					Debug.Log("Adding cert " + x509Certificate.SubjectDN.ToString(), new object[0]);
					TcpClientBouncy._validCerts.Add(Encoding.ToBase64String(x509Certificate.GetEncoded()));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0001F82C File Offset: 0x0001DA2C
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001F83C File Offset: 0x0001DA3C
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
				this._error = NetworkFailure.CannotConnectToHost;
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				Debug.Log("doing ssl connect", new object[0]);
				try
				{
					global::System.Random random = new global::System.Random();
					byte[] array = new byte[20];
					random.NextBytes(array);
					SecureRandom secureRandom = new SecureRandom(array);
					this._auth = new TcpClientBouncy.MyTlsAuthentication();
					this._tlsClient = new TcpClientBouncy.MyTlsClient(this._auth);
					this._handler = new TlsProtocolHandler(this._net, secureRandom);
					this._handler.Connect(this._tlsClient);
					this._stream = this._handler.Stream;
					if (this._stream == null)
					{
						Debug.LogError("stream is null", new object[0]);
						this._error = NetworkFailure.SecureConnectionFailed;
						return false;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("ssl connect failed " + ex, new object[0]);
					this._error = NetworkFailure.SecureConnectionFailed;
					return false;
				}
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001FA40 File Offset: 0x0001DC40
		public bool Connect(string host, int port, int connectTimeout)
		{
			IPAddress[] array = DNS.Lookup(host);
			if (array.Length == 0)
			{
				Debug.LogError("failed to lookup " + host, new object[0]);
				this._error = NetworkFailure.DNSLookupFailed;
				return false;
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

		// Token: 0x06000652 RID: 1618 RVA: 0x0001FAB4 File Offset: 0x0001DCB4
		public void Close()
		{
			TcpClientBouncy.RefCount--;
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

		// Token: 0x06000653 RID: 1619 RVA: 0x0001FB14 File Offset: 0x0001DD14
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

		// Token: 0x06000654 RID: 1620 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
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

		// Token: 0x06000655 RID: 1621 RVA: 0x0001FC0C File Offset: 0x0001DE0C
		public void Write(byte[] buffer, int offset, int count)
		{
			IAsyncResult asyncResult = this._stream.BeginWrite(buffer, offset, count, null, null);
			this._stream.EndWrite(asyncResult);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001FC38 File Offset: 0x0001DE38
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0001FC48 File Offset: 0x0001DE48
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001FC58 File Offset: 0x0001DE58
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001FC68 File Offset: 0x0001DE68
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001FC78 File Offset: 0x0001DE78
		public bool Connected
		{
			get
			{
				return this._client.Connected && (!this._secure || (this._handler != null && this._handler.Stream != null));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001FCC4 File Offset: 0x0001DEC4
		public bool DataAvailable
		{
			get
			{
				return this._net != null && this._net.DataAvailable;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		public DateTime LastTime { get; private set; }

		// Token: 0x040003B9 RID: 953
		private TcpClient _client;

		// Token: 0x040003BA RID: 954
		private NetworkStream _net;

		// Token: 0x040003BB RID: 955
		private NetworkFailure _error;

		// Token: 0x040003BC RID: 956
		private TlsProtocolHandler _handler;

		// Token: 0x040003BD RID: 957
		private TcpClientBouncy.MyTlsAuthentication _auth;

		// Token: 0x040003BE RID: 958
		private TcpClientBouncy.MyTlsClient _tlsClient;

		// Token: 0x040003BF RID: 959
		private Stream _stream;

		// Token: 0x040003C0 RID: 960
		private bool _secure;

		// Token: 0x040003C1 RID: 961
		private IAsyncResult _async;

		// Token: 0x040003C2 RID: 962
		private byte[] _readBuffer;

		// Token: 0x040003C3 RID: 963
		private int _readCount;

		// Token: 0x040003C4 RID: 964
		private int _readOffset;

		// Token: 0x040003C5 RID: 965
		private static List<string> _validCerts = new List<string>();

		// Token: 0x040003C6 RID: 966
		private static int RefCount = 0;

		// Token: 0x020000CE RID: 206
		private class MyTlsAuthentication : TlsAuthentication
		{
			// Token: 0x0600065F RID: 1631 RVA: 0x0001FCFC File Offset: 0x0001DEFC
			public void NotifyServerCertificate(Certificate serverCertificate)
			{
				X509CertificateStructure[] certs = serverCertificate.GetCerts();
				foreach (X509CertificateStructure x509CertificateStructure in certs)
				{
					byte[] derEncoded = x509CertificateStructure.GetDerEncoded();
					string text = Encoding.ToBase64String(derEncoded);
					if (TcpClientBouncy._validCerts.IndexOf(text) >= 0)
					{
						return;
					}
				}
				throw new TlsFatalAlert(AlertDescription.bad_certificate);
			}

			// Token: 0x06000660 RID: 1632 RVA: 0x0001FD58 File Offset: 0x0001DF58
			public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest)
			{
				return null;
			}
		}

		// Token: 0x020000CF RID: 207
		private class MyTlsClient : DefaultTlsClient
		{
			// Token: 0x06000661 RID: 1633 RVA: 0x0001FD5C File Offset: 0x0001DF5C
			public MyTlsClient(TlsAuthentication auth)
			{
				this._auth = auth;
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x0001FD6C File Offset: 0x0001DF6C
			public override TlsAuthentication GetAuthentication()
			{
				return this._auth;
			}

			// Token: 0x040003C8 RID: 968
			private TlsAuthentication _auth;
		}
	}
}
