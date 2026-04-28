using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200004F RID: 79
	public class BitStream : IDisposable
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		public BitStream(int capacity)
		{
			this.isReading = false;
			this._buffer = new Buffer(capacity);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000F31C File Offset: 0x0000D51C
		public BitStream(byte[] data)
		{
			this.isReading = true;
			this._buffer = new Buffer(data, false);
			this._buffer.Reset();
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000F354 File Offset: 0x0000D554
		public BitStream(Buffer buffer, bool write)
		{
			this.isReading = !write;
			this._buffer = buffer;
			this._bufferStart = buffer.Length;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000F388 File Offset: 0x0000D588
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F390 File Offset: 0x0000D590
		public bool isReading { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000F39C File Offset: 0x0000D59C
		public bool isWriting
		{
			get
			{
				return !this.isReading;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000F3A8 File Offset: 0x0000D5A8
		public bool DataAvailable
		{
			get
			{
				return this._buffer.Length < this._buffer.Capacity;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
		public Buffer Slice()
		{
			if (this.isWriting)
			{
				int bufferStart = this._bufferStart;
				this._bufferStart = this._buffer.Length;
				return this._buffer.Slice(bufferStart, this._buffer.Length, true);
			}
			throw new Exception("Can't call to buffer when writing");
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000F418 File Offset: 0x0000D618
		public void Reset()
		{
			this._buffer.Reset();
			this._bufferStart = this._buffer.Length;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000F438 File Offset: 0x0000D638
		public int Reserve()
		{
			if (this.isWriting)
			{
				int length = this._buffer.Length;
				this._buffer.WriteByte(0);
				return length;
			}
			throw new Exception("Can't reserve space while reading");
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000F474 File Offset: 0x0000D674
		public void Poke(int index, byte data)
		{
			if (this.isWriting)
			{
				this._buffer[index] = data;
				return;
			}
			throw new Exception("Can't poke while reading");
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000F49C File Offset: 0x0000D69C
		public void ResetBoolFlag()
		{
			this._bitIndex = -1;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000F4A8 File Offset: 0x0000D6A8
		public void Serialize(ref bool data)
		{
			if (this.isReading)
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.ReadByte();
					this._bitShift = 0;
				}
				byte b = this._buffer[this._bitIndex];
				int num = 1 << this._bitShift;
				data = ((int)b & num) != 0;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
			else
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.WriteByte(0);
					this._bitShift = 0;
				}
				byte b2 = this._buffer[this._bitIndex];
				if (data)
				{
					b2 |= (byte)(1 << this._bitShift);
				}
				this._buffer[this._bitIndex] = b2;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		public void Serialize(ref byte data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadByte();
			}
			else
			{
				this._buffer.WriteByte(data);
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000F604 File Offset: 0x0000D804
		public void Serialize(ref SafeInt data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000F650 File Offset: 0x0000D850
		public void Serialize(ref SafeFloat data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000F69C File Offset: 0x0000D89C
		public void Serialize(ref byte[] data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				ArraySegment<byte> arraySegment = this._buffer.ReadBytes(num);
				data = new byte[num];
				Array.Copy(arraySegment.Array, arraySegment.Offset, data, 0, num);
			}
			else
			{
				int num2 = data.Length;
				if (num2 >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + num2);
				}
				if (num2 >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)num2);
				}
				else
				{
					this._buffer.WriteByte((byte)num2);
				}
				this._buffer.WriteBytes(data);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000F778 File Offset: 0x0000D978
		public void Serialize(ref Buffer data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				data = new Buffer(this._buffer.ReadBytes(num), false);
			}
			else
			{
				int length = data.Length;
				if (length >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + length);
				}
				if (length >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)length);
				}
				else
				{
					this._buffer.WriteByte((byte)length);
				}
				this._buffer.WriteBuffer(data);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F83C File Offset: 0x0000DA3C
		public void Serialize(ref ushort data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt16LE();
			}
			else
			{
				this._buffer.WriteUInt16LE(data);
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000F874 File Offset: 0x0000DA74
		public void Serialize(ref short data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt16LE();
			}
			else
			{
				this._buffer.WriteInt16LE(data);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		public void Serialize(ref uint data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt32LE();
			}
			else
			{
				this._buffer.WriteUInt32LE(data);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		public void Serialize(ref int data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000F91C File Offset: 0x0000DB1C
		public void Serialize(ref ulong data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt64LE();
			}
			else
			{
				this._buffer.WriteUInt64LE(data);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000F954 File Offset: 0x0000DB54
		public void Serialize(ref long data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt64LE();
			}
			else
			{
				this._buffer.WriteInt64LE(data);
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000F98C File Offset: 0x0000DB8C
		public void Serialize(ref float data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		public void Serialize(ref double data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadDoubleLE();
			}
			else
			{
				this._buffer.WriteDoubleLE(data);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000F9FC File Offset: 0x0000DBFC
		public void Serialize(ref string data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadString();
			}
			else
			{
				this._buffer.WriteString(data);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000FA34 File Offset: 0x0000DC34
		public void Serialize(ref Vector2 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000FA50 File Offset: 0x0000DC50
		public void Serialize(ref Vector3 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000FA84 File Offset: 0x0000DC84
		public void Serialize(ref Vector4 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
			this.Serialize(ref data.w);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
		public void Serialize(ref Quaternion data)
		{
			if (this.isReading)
			{
				Vector3 vector = default(Vector3);
				this.Serialize(ref vector);
				data = Quaternion.Euler(vector);
			}
			else
			{
				Vector3 eulerAngles = data.eulerAngles;
				this.Serialize(ref eulerAngles);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000FB10 File Offset: 0x0000DD10
		public void Dispose()
		{
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000FB14 File Offset: 0x0000DD14
		public void SerializeFixed8(ref float value, int bits)
		{
			if (this.isReading)
			{
				byte b = this._buffer.ReadByte();
				value = Fixed.FromFixed8(b, bits);
			}
			else
			{
				byte b2 = Fixed.ToFixed8(value, bits);
				this._buffer.WriteByte(b2);
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000FB5C File Offset: 0x0000DD5C
		public void SerializeFixed16(ref float value, int bits)
		{
			if (this.isReading)
			{
				short num = this._buffer.ReadInt16LE();
				value = Fixed.FromFixed16(num, bits);
			}
			else
			{
				short num2 = Fixed.ToFixed16(value, bits);
				this._buffer.WriteInt16LE(num2);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000FBA4 File Offset: 0x0000DDA4
		public void SerializeUInt24(ref uint value)
		{
			if (this.isReading)
			{
				value = 0U;
				value += (uint)((uint)this._buffer.ReadByte() << 16);
				value += (uint)((uint)this._buffer.ReadByte() << 8);
				value += (uint)this._buffer.ReadByte();
			}
			else
			{
				if (value > 16777215U)
				{
					throw new Exception("uint too big to store in 24-bits");
				}
				uint num = (value & 16711680U) >> 16;
				this._buffer.WriteByte((byte)num);
				num = (value & 65280U) >> 8;
				this._buffer.WriteByte((byte)num);
				num = value & 255U;
				this._buffer.WriteByte((byte)num);
			}
		}

		// Token: 0x040001DD RID: 477
		private Buffer _buffer;

		// Token: 0x040001DE RID: 478
		private int _bufferStart;

		// Token: 0x040001DF RID: 479
		private int _bitIndex = -1;

		// Token: 0x040001E0 RID: 480
		private int _bitShift = -1;
	}
}
