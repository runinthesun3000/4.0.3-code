using System;

namespace EB.Sparx
{
	// Token: 0x0200019A RID: 410
	public class Packet
	{
		// Token: 0x06000C3D RID: 3133 RVA: 0x00035D60 File Offset: 0x00033F60
		public Packet(Channel channel, Buffer buffer)
		{
			this.Channel = channel;
			this.Data = buffer;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00035D78 File Offset: 0x00033F78
		public Packet(Channel channel, byte[] data)
			: this(channel, new Buffer(data, true))
		{
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00035D88 File Offset: 0x00033F88
		public Packet(Channel channel, string message)
			: this(channel, Encoding.GetBytes(message))
		{
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00035D98 File Offset: 0x00033F98
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00035DA0 File Offset: 0x00033FA0
		public Channel Channel { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00035DAC File Offset: 0x00033FAC
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00035DB4 File Offset: 0x00033FB4
		public Buffer Data { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00035DC0 File Offset: 0x00033FC0
		public string Utf8Data
		{
			get
			{
				return Encoding.GetString(this.Data);
			}
		}
	}
}
