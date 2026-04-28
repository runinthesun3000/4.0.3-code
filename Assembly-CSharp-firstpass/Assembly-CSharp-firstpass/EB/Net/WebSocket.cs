using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace EB.Net
{
	// Token: 0x020000D8 RID: 216
	public class WebSocket : IDisposable
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x00021AAC File Offset: 0x0001FCAC
		public WebSocket()
		{
			this.PingTimeout = 10000;
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060006B5 RID: 1717 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		// (remove) Token: 0x060006B6 RID: 1718 RVA: 0x00021ADC File Offset: 0x0001FCDC
		public event Action OnConnect;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060006B7 RID: 1719 RVA: 0x00021AF8 File Offset: 0x0001FCF8
		// (remove) Token: 0x060006B8 RID: 1720 RVA: 0x00021B14 File Offset: 0x0001FD14
		public event Action<string> OnError;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060006B9 RID: 1721 RVA: 0x00021B30 File Offset: 0x0001FD30
		// (remove) Token: 0x060006BA RID: 1722 RVA: 0x00021B4C File Offset: 0x0001FD4C
		public event Action<string> OnMessage;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060006BB RID: 1723 RVA: 0x00021B68 File Offset: 0x0001FD68
		// (remove) Token: 0x060006BC RID: 1724 RVA: 0x00021B84 File Offset: 0x0001FD84
		public event Action<byte[]> OnData;

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00021BA0 File Offset: 0x0001FDA0
		public WebSocketState State
		{
			get
			{
				return (this._impl == null) ? WebSocketState.None : this._impl._state;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00021BC0 File Offset: 0x0001FDC0
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00021BC8 File Offset: 0x0001FDC8
		public int PingTimeout { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00021BDC File Offset: 0x0001FDDC
		public int ActivityTimeout { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00021BE8 File Offset: 0x0001FDE8
		public int Ping
		{
			get
			{
				return (this._impl == null) ? 0 : this._impl._ping;
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00021C08 File Offset: 0x0001FE08
		private void DisposeImpl()
		{
			if (this._impl != null)
			{
				this._impl._running = false;
				this._impl = null;
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00021C28 File Offset: 0x0001FE28
		private void QueueFrame(WebSocket.WebSocketFrame frame)
		{
			if (this._impl != null)
			{
				this._impl.QueueFrame(frame);
			}
			else
			{
				this.Error("sending without connecting");
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00021C54 File Offset: 0x0001FE54
		public virtual void Dispose()
		{
			this.OnError = null;
			this.OnMessage = null;
			this.OnData = null;
			this.DisposeImpl();
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00021C74 File Offset: 0x0001FE74
		public void ConnectAsync(Uri uri, string protocol, byte[] key)
		{
			this.DisposeImpl();
			this._impl = new WebSocket.Impl(this);
			this._impl.Connect(uri, protocol, key);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00021CA4 File Offset: 0x0001FEA4
		public void SendUTF8(string message)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 1,
				payload = Encoding.GetBytes(message)
			});
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00021CD8 File Offset: 0x0001FED8
		public void SendBinary(byte[] binary)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 2,
				payload = binary
			});
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00021D08 File Offset: 0x0001FF08
		public void SendBinary(ArraySegment<byte> segment)
		{
			WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
			webSocketFrame.fin = true;
			webSocketFrame.opcode = 2;
			webSocketFrame.payload = new byte[segment.Count];
			Array.Copy(segment.Array, segment.Offset, webSocketFrame.payload, 0, segment.Count);
			this.QueueFrame(webSocketFrame);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00021D64 File Offset: 0x0001FF64
		protected virtual void Error(string err)
		{
			Debug.LogError("WebSocketError: " + err, new object[0]);
			this.DisposeImpl();
			if (this.OnError != null)
			{
				this.OnError(err);
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00021D9C File Offset: 0x0001FF9C
		public void SendBinary(Buffer buffer)
		{
			this.SendBinary(buffer.ToArraySegment(false));
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00021DAC File Offset: 0x0001FFAC
		protected virtual void DidClose(WebSocket.Impl impl)
		{
		}

		// Token: 0x04000413 RID: 1043
		private WebSocket.Impl _impl;

		// Token: 0x020000D9 RID: 217
		public class WebSocketFrame
		{
			// Token: 0x0400041A RID: 1050
			public bool fin;

			// Token: 0x0400041B RID: 1051
			public bool rsv1;

			// Token: 0x0400041C RID: 1052
			public bool rsv2;

			// Token: 0x0400041D RID: 1053
			public bool rsv3;

			// Token: 0x0400041E RID: 1054
			public int opcode;

			// Token: 0x0400041F RID: 1055
			public int mask;

			// Token: 0x04000420 RID: 1056
			public byte[] payload;
		}

		// Token: 0x020000DA RID: 218
		protected class Impl
		{
			// Token: 0x060006CE RID: 1742 RVA: 0x00021DB8 File Offset: 0x0001FFB8
			public Impl(WebSocket parent)
			{
				this._parent = parent;
			}

			// Token: 0x060006CF RID: 1743 RVA: 0x00021DF4 File Offset: 0x0001FFF4
			public void Connect(Uri uri, string protocol, byte[] key)
			{
				this.GenerateKeyAndAccept(key);
				this._uri = uri;
				this._protocol = protocol;
				this._state = WebSocketState.Connecting;
				this._running = true;
				this._thread = new Thread(new ParameterizedThreadStart(this.DoConnectSafe), 262144);
				this._thread.Start();
			}

			// Token: 0x060006D0 RID: 1744 RVA: 0x00021E4C File Offset: 0x0002004C
			public void QueueFrame(WebSocket.WebSocketFrame frame)
			{
				Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
				lock (writeQueue)
				{
					this._writeQueue.Enqueue(frame);
				}
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x00021E9C File Offset: 0x0002009C
			private void Error(string err)
			{
				if (this.IsActive())
				{
					this._parent.Error(err);
				}
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x00021EB8 File Offset: 0x000200B8
			private bool IsActive()
			{
				return this._parent._impl == this;
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x00021EC8 File Offset: 0x000200C8
			private void OnConnect()
			{
				if (this.IsActive() && this._parent.OnConnect != null)
				{
					this._parent.OnConnect();
				}
			}

			// Token: 0x060006D4 RID: 1748 RVA: 0x00021EF8 File Offset: 0x000200F8
			private void OnMessage(string message)
			{
				if (this.IsActive() && this._parent.OnMessage != null)
				{
					this._parent.OnMessage(message);
				}
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x00021F34 File Offset: 0x00020134
			private void OnData(byte[] message)
			{
				if (this.IsActive() && this._parent.OnData != null)
				{
					this._parent.OnData(message);
				}
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x00021F70 File Offset: 0x00020170
			private void DoConnectSafe(object state)
			{
				try
				{
					Thread.CurrentThread.Name = "websocket";
				}
				catch
				{
				}
				try
				{
					if (this.DoConnect() && this.SendUpgradeRequest())
					{
						this.MainLoop();
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex)
				{
					this.Error("exception " + ex.ToString());
				}
				this._state = WebSocketState.None;
				Debug.Log("Disconnecting from socket " + this._uri, new object[0]);
				try
				{
					if (this._client != null)
					{
						this._client.Close();
					}
				}
				catch
				{
				}
				this._client = null;
				if (this._parent != null)
				{
					this._parent.DidClose(this);
				}
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x000220A0 File Offset: 0x000202A0
			private bool DoConnect()
			{
				this._client = TcpClientFactory.Create(this._uri.Scheme == "wss");
				Debug.Log(string.Concat(new object[]
				{
					"connect ",
					this._uri.Host,
					" ",
					this._uri.Port
				}), new object[0]);
				if (!this._client.Connect(this._uri.Host, this._uri.Port, 5000))
				{
					this._client.Close();
					this._client = null;
					this._state = WebSocketState.None;
					this.Error("failed to connect");
					return false;
				}
				this._client.ReadTimeout = 5000;
				this._client.WriteTimeout = 5000;
				return this._running;
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x00022194 File Offset: 0x00020394
			private void AddRange(List<byte> dst, byte[] src)
			{
				foreach (byte b in src)
				{
					dst.Add(b);
				}
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x000221C4 File Offset: 0x000203C4
			private void GenerateKeyAndAccept(byte[] key)
			{
				if (key == null)
				{
					key = Crypto.RandomBytes(64);
				}
				this._key = Convert.ToBase64String(key);
				List<byte> list = new List<byte>();
				this.AddRange(list, Encoding.GetBytes(this._key));
				this.AddRange(list, Encoding.GetBytes("258EAFA5-E914-47DA-95CA-C5AB0DC85B11"));
				byte[] array = Digest.Sha1().Hash(list.ToArray());
				this._accept = Convert.ToBase64String(array);
			}

			// Token: 0x060006DA RID: 1754 RVA: 0x00022234 File Offset: 0x00020434
			private string ReadLine(ITcpClient s)
			{
				List<byte> list = new List<byte>(64);
				byte[] array = new byte[1];
				for (;;)
				{
					if (s.Read(array, 0, 1) == 0)
					{
						Thread.Sleep(10);
					}
					else
					{
						byte b = array[0];
						if (b == 10)
						{
							break;
						}
						if (b != 13)
						{
							list.Add(b);
						}
					}
				}
				return Encoding.GetString(list.ToArray());
			}

			// Token: 0x060006DB RID: 1755 RVA: 0x0002229C File Offset: 0x0002049C
			private bool ParseHeader(string header)
			{
				int num = header.IndexOf(':');
				if (num < 0)
				{
					Debug.LogError("Failed to parse header: " + header, new object[0]);
					return false;
				}
				string text = header.Substring(0, num).Trim().ToLower();
				string text2 = header.Substring(num + 1).Trim();
				this._responseHeaders[text] = text2;
				return true;
			}

			// Token: 0x060006DC RID: 1756 RVA: 0x00022304 File Offset: 0x00020504
			private string GetResponseHeader(string key)
			{
				string text;
				if (this._responseHeaders.TryGetValue(key.ToLower(), out text))
				{
					return text;
				}
				return string.Empty;
			}

			// Token: 0x060006DD RID: 1757 RVA: 0x00022330 File Offset: 0x00020530
			private byte[] Read(int count)
			{
				byte[] array = new byte[count];
				int i = 0;
				while (i < count)
				{
					if (!this._running)
					{
						throw new Exception("Read aborted");
					}
					int num = this._client.Read(array, i, count - i);
					if (num < 0)
					{
						throw new Exception("Read Failed");
					}
					i += num;
					if (num == 0)
					{
						Thread.Sleep(10);
					}
				}
				return array;
			}

			// Token: 0x060006DE RID: 1758 RVA: 0x000223A0 File Offset: 0x000205A0
			private short ReadInt16()
			{
				byte[] array = this.Read(2);
				Array.Reverse(array);
				return BitConverter.ToInt16(array, 0);
			}

			// Token: 0x060006DF RID: 1759 RVA: 0x000223C4 File Offset: 0x000205C4
			private int ReadInt32()
			{
				byte[] array = this.Read(4);
				Array.Reverse(array);
				return BitConverter.ToInt32(array, 0);
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x000223E8 File Offset: 0x000205E8
			private long ReadInt64()
			{
				byte[] array = this.Read(8);
				Array.Reverse(array);
				return BitConverter.ToInt64(array, 0);
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x0002240C File Offset: 0x0002060C
			private byte[] WriteInt16(short value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x00022428 File Offset: 0x00020628
			private byte[] WriteInt32(int value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006E3 RID: 1763 RVA: 0x00022444 File Offset: 0x00020644
			private byte[] WriteInt64(long value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006E4 RID: 1764 RVA: 0x00022460 File Offset: 0x00020660
			private WebSocket.WebSocketFrame ReadFrame()
			{
				WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
				byte[] array = this.Read(2);
				byte b = array[0];
				byte b2 = array[1];
				webSocketFrame.fin = (b & 128) != 0;
				webSocketFrame.rsv1 = (b & 64) != 0;
				webSocketFrame.rsv2 = (b & 32) != 0;
				webSocketFrame.rsv3 = (b & 16) != 0;
				webSocketFrame.opcode = (int)(b & 15);
				bool flag = (b2 & 128) != 0;
				int num = (int)(b2 & 127);
				if ((webSocketFrame.opcode & 8) != 0 && num > 125)
				{
					throw new Exception("Protocol error, control frame not allow to have payload > 125");
				}
				if (num == 126)
				{
					num = (int)this.ReadInt16();
				}
				else if (num == 127)
				{
					num = (int)this.ReadInt64();
				}
				if (flag)
				{
					webSocketFrame.mask = this.ReadInt32();
				}
				webSocketFrame.payload = this.Read(num);
				return webSocketFrame;
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00022550 File Offset: 0x00020750
			private void WriteFrame(WebSocket.WebSocketFrame frame)
			{
				List<byte> list = new List<byte>();
				byte b = (byte)frame.opcode;
				if (frame.fin)
				{
					b |= 128;
				}
				list.Add(b);
				int num = ((frame.payload == null) ? 0 : frame.payload.Length);
				if (num <= 125)
				{
					list.Add((byte)(128 | num));
				}
				else if (num < 32767)
				{
					list.Add(254);
					this.AddRange(list, this.WriteInt16((short)num));
				}
				else
				{
					list.Add(byte.MaxValue);
					this.AddRange(list, this.WriteInt64((long)num));
				}
				frame.mask = this._random.Next();
				byte[] array = this.WriteInt32(frame.mask);
				this.AddRange(list, array);
				if (frame.payload != null)
				{
					for (int i = 0; i < frame.payload.Length; i++)
					{
						list.Add(frame.payload[i] ^ array[i % 4]);
					}
				}
				this._client.Write(list.ToArray(), 0, list.Count);
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x0002267C File Offset: 0x0002087C
			private bool SendUpgradeRequest()
			{
				string hostAndPort = this._uri.HostAndPort;
				string text = "http://" + hostAndPort;
				string text2 = string.Concat(new string[]
				{
					"GET ",
					this._uri.PathAndQuery,
					" HTTP/1.1\r\nUpgrade: WebSocket\r\nConnection: Upgrade\r\nHost: ",
					hostAndPort,
					"\r\nOrigin: ",
					text,
					"\r\nSec-WebSocket-Key: ",
					this._key,
					"\r\nSec-WebSocket-Protocol: ",
					this._protocol,
					"\r\nSec-WebSocket-Version: 13\r\n\r\n"
				});
				byte[] bytes = Encoding.GetBytes(text2);
				this._client.Write(bytes, 0, bytes.Length);
				string text3 = this.ReadLine(this._client);
				if (text3 != "HTTP/1.1 101 Switching Protocols")
				{
					throw new IOException("Invalid handshake response: " + text3);
				}
				while (this._running)
				{
					string text4 = this.ReadLine(this._client);
					if (text4.Length != 0)
					{
						if (this.ParseHeader(text4))
						{
							continue;
						}
						Debug.LogError("Failed to parse header: " + text4, new object[0]);
					}
					if (this.GetResponseHeader("connection").ToLower() != "upgrade")
					{
						throw new IOException("Unknow connection header: " + this.GetResponseHeader("connection"));
					}
					if (this.GetResponseHeader("upgrade").ToLower() != "websocket")
					{
						throw new IOException("Unknow upgrade header: " + this.GetResponseHeader("upgrade"));
					}
					if (this.GetResponseHeader("Sec-WebSocket-Accept") != this._accept)
					{
						throw new IOException("Unknow connection accpet key " + this.GetResponseHeader("Sec-WebSocket-Accept"));
					}
					this._state = WebSocketState.Open;
					this.OnConnect();
					return true;
				}
				return false;
			}

			// Token: 0x060006E7 RID: 1767 RVA: 0x00022864 File Offset: 0x00020A64
			private int Since(DateTime dt)
			{
				return (int)(DateTime.Now - dt).TotalMilliseconds;
			}

			// Token: 0x060006E8 RID: 1768 RVA: 0x00022888 File Offset: 0x00020A88
			private bool NeedPing()
			{
				if (this._parent.PingTimeout == 0)
				{
					return false;
				}
				int num = this.Since(this._lastPing);
				int num2 = this._parent.PingTimeout / 2;
				return num > num2;
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x000228CC File Offset: 0x00020ACC
			private void CheckTimeout()
			{
				if (this._parent.PingTimeout > 0 && this.Since(this._lastRead) > this._parent.PingTimeout)
				{
					throw new IOException("connection timed out");
				}
				if (this._parent.ActivityTimeout > 0 && this.Since(this._lastActivity) > this._parent.ActivityTimeout)
				{
					Debug.Log("Closing idle connection", new object[0]);
					this._running = false;
				}
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x00022958 File Offset: 0x00020B58
			private void SendPing()
			{
				this._lastPing = DateTime.Now;
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 9
				});
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x0002298C File Offset: 0x00020B8C
			private void MainLoop()
			{
				this._lastPing = DateTime.Now;
				this._lastActivity = DateTime.Now;
				this._lastRead = DateTime.Now;
				while (this._running)
				{
					WebSocket.WebSocketFrame webSocketFrame = null;
					Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
					lock (writeQueue)
					{
						if (this._writeQueue.Count > 0)
						{
							webSocketFrame = this._writeQueue.Dequeue();
						}
					}
					if (!this._client.Connected)
					{
						this.Error("Lost connection");
						return;
					}
					if (webSocketFrame != null)
					{
						this._lastActivity = DateTime.Now;
						this.WriteFrame(webSocketFrame);
					}
					else if (this._client.DataAvailable)
					{
						webSocketFrame = this.ReadFrame();
						int opcode = webSocketFrame.opcode;
						if (opcode != 1)
						{
							if (opcode != 2)
							{
								if (opcode != 9)
								{
									if (opcode == 10)
									{
										this._ping = this.Since(this._lastPing);
									}
								}
								else
								{
									this.WriteFrame(new WebSocket.WebSocketFrame
									{
										fin = true,
										opcode = 10
									});
								}
							}
							else
							{
								this._lastActivity = DateTime.Now;
								this.OnData(webSocketFrame.payload);
							}
						}
						else
						{
							this._lastActivity = DateTime.Now;
							this.OnMessage(Encoding.GetString(webSocketFrame.payload));
						}
						this._lastPing = DateTime.Now;
						this._lastRead = DateTime.Now;
					}
					else if (this.NeedPing())
					{
						this.SendPing();
					}
					else
					{
						this.CheckTimeout();
						Thread.Sleep(10);
					}
				}
			}

			// Token: 0x04000421 RID: 1057
			public WebSocket _parent;

			// Token: 0x04000422 RID: 1058
			public ITcpClient _client;

			// Token: 0x04000423 RID: 1059
			public Uri _uri;

			// Token: 0x04000424 RID: 1060
			public bool _running;

			// Token: 0x04000425 RID: 1061
			public Thread _thread;

			// Token: 0x04000426 RID: 1062
			public Random _random = new Random();

			// Token: 0x04000427 RID: 1063
			public WebSocketState _state;

			// Token: 0x04000428 RID: 1064
			public string _protocol;

			// Token: 0x04000429 RID: 1065
			public int _ping;

			// Token: 0x0400042A RID: 1066
			public DateTime _lastPing;

			// Token: 0x0400042B RID: 1067
			public DateTime _lastRead;

			// Token: 0x0400042C RID: 1068
			public DateTime _lastActivity;

			// Token: 0x0400042D RID: 1069
			public string _key;

			// Token: 0x0400042E RID: 1070
			public string _accept;

			// Token: 0x0400042F RID: 1071
			public Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

			// Token: 0x04000430 RID: 1072
			public Queue<WebSocket.WebSocketFrame> _writeQueue = new Queue<WebSocket.WebSocketFrame>();
		}
	}
}
