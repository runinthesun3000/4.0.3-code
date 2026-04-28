using System;

namespace EB
{
	// Token: 0x02000050 RID: 80
	public class Buffer
	{
		// Token: 0x0600031D RID: 797 RVA: 0x0000FC58 File Offset: 0x0000DE58
		public Buffer(int capacity)
		{
			this._buffer = new byte[capacity];
			this._offset = 0;
			this._capacity = capacity;
			this._length = 0;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000FC84 File Offset: 0x0000DE84
		public Buffer(byte[] bytes, bool setLength)
		{
			this._buffer = bytes;
			this._offset = 0;
			this._capacity = bytes.Length;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000FCBC File Offset: 0x0000DEBC
		public Buffer(ArraySegment<byte> segment, bool setLength)
		{
			this._buffer = segment.Array;
			this._offset = segment.Offset;
			this._capacity = segment.Count;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000FD10 File Offset: 0x0000DF10
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000FD18 File Offset: 0x0000DF18
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x1700003C RID: 60
		public byte this[int index]
		{
			get
			{
				return this._buffer[this._offset + index];
			}
			set
			{
				if (index >= this._capacity)
				{
					throw new IndexOutOfRangeException("Buffer Overflow");
				}
				this._buffer[this._offset + index] = value;
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000FD60 File Offset: 0x0000DF60
		public void Reset()
		{
			this._length = 0;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		public byte ReadByte()
		{
			return this[this._length++];
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000FD90 File Offset: 0x0000DF90
		public int Digest()
		{
			return Hash.FNV32(this._buffer, this._offset, this._length, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		public void WriteBuffer(Buffer other)
		{
			for (int i = 0; i < other.Length; i++)
			{
				this.WriteByte(other[i]);
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		public void WriteByte(byte value)
		{
			this[this._length++] = value;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000FE0C File Offset: 0x0000E00C
		public void Sign(Hmac hmac)
		{
			hmac.Update(this._buffer, this._offset, this.Length);
			byte[] array = hmac.Final();
			this.WriteBytes(array);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000FE40 File Offset: 0x0000E040
		public bool Verify(Hmac hmac)
		{
			int digestSize = hmac.DigestSize;
			if (this._capacity < digestSize)
			{
				return false;
			}
			hmac.Update(this._buffer, this._offset, this._capacity - digestSize);
			byte[] array = hmac.Final();
			int num = this._offset + this._capacity - array.Length;
			int i = 0;
			while (i < array.Length)
			{
				if (this._buffer[num] != array[i])
				{
					return false;
				}
				i++;
				num++;
			}
			this._capacity -= array.Length;
			return true;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		public void WriteBytes(byte[] array)
		{
			int num = array.Length;
			if (num + this._length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "WriteBytes buffer overflow length: ", this.Length, " count:", num, " capacity", this._capacity }));
			}
			int num2 = this._offset + this._length;
			for (int i = 0; i < num; i++)
			{
				this._buffer[num2++] = array[i];
			}
			this._length += array.Length;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000FF84 File Offset: 0x0000E184
		public ArraySegment<byte> ReadBytes(int count)
		{
			if (count + this.Length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "ReadBytes buffer underun length: ", this.Length, " count:", count, " capacity", this._capacity }));
			}
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(this._buffer, this._offset + this._length, count);
			this._length += count;
			return arraySegment;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0001001C File Offset: 0x0000E21C
		public Buffer Slice(int start, int end, bool setLength)
		{
			return new Buffer(new ArraySegment<byte>(this._buffer, this._offset + start, end - start), setLength);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0001003C File Offset: 0x0000E23C
		public Buffer Slice(int start)
		{
			return this.Slice(start, this.Length, true);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0001004C File Offset: 0x0000E24C
		public Buffer Slice()
		{
			return this.Slice(0, this.Length, true);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0001005C File Offset: 0x0000E25C
		public Buffer Clone()
		{
			return this.Slice(0, this.Length, false);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0001006C File Offset: 0x0000E26C
		public Buffer Remaining()
		{
			return this.Slice(this.Length, this.Capacity, false);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0001008C File Offset: 0x0000E28C
		public ArraySegment<byte> ToArraySegment(bool all)
		{
			return new ArraySegment<byte>(this._buffer, this._offset, (!all) ? this._length : this._capacity);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000100C4 File Offset: 0x0000E2C4
		public ushort ReadUInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0001011C File Offset: 0x0000E31C
		public ushort ReadUInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00010174 File Offset: 0x0000E374
		public void WriteUInt16LE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000101A0 File Offset: 0x0000E3A0
		public void WriteUInt16BE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000101CC File Offset: 0x0000E3CC
		public short ReadInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00010224 File Offset: 0x0000E424
		public short ReadInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0001027C File Offset: 0x0000E47C
		public void WriteInt16LE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x000102A8 File Offset: 0x0000E4A8
		public void WriteInt16BE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public uint ReadUInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0001032C File Offset: 0x0000E52C
		public uint ReadUInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00010384 File Offset: 0x0000E584
		public void WriteUInt32LE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000103B0 File Offset: 0x0000E5B0
		public void WriteUInt32BE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000103DC File Offset: 0x0000E5DC
		public int ReadInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00010434 File Offset: 0x0000E634
		public int ReadInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0001048C File Offset: 0x0000E68C
		public void WriteInt32LE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000104B8 File Offset: 0x0000E6B8
		public void WriteInt32BE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000104E4 File Offset: 0x0000E6E4
		public ulong ReadUInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0001053C File Offset: 0x0000E73C
		public ulong ReadUInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00010594 File Offset: 0x0000E794
		public void WriteUInt64LE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000105C0 File Offset: 0x0000E7C0
		public void WriteUInt64BE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000105EC File Offset: 0x0000E7EC
		public long ReadInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00010644 File Offset: 0x0000E844
		public long ReadInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001069C File Offset: 0x0000E89C
		public void WriteInt64LE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x000106C8 File Offset: 0x0000E8C8
		public void WriteInt64BE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000106F4 File Offset: 0x0000E8F4
		public float ReadFloatLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0001074C File Offset: 0x0000E94C
		public float ReadFloatBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000107A4 File Offset: 0x0000E9A4
		public void WriteFloatLE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000107D0 File Offset: 0x0000E9D0
		public void WriteFloatBE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000107FC File Offset: 0x0000E9FC
		public double ReadDoubleLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010854 File Offset: 0x0000EA54
		public double ReadDoubleBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000108AC File Offset: 0x0000EAAC
		public void WriteDoubleLE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000108D8 File Offset: 0x0000EAD8
		public void WriteDoubleBE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00010904 File Offset: 0x0000EB04
		public void WriteString(string value)
		{
			byte[] bytes = Encoding.GetBytes(value);
			this.WriteBytes(bytes);
			this.WriteByte(0);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00010928 File Offset: 0x0000EB28
		public string ReadString()
		{
			int length = this._length;
			while (this._length < this._capacity)
			{
				if (this[this._length] == 0)
				{
					break;
				}
				this._length++;
			}
			string @string = Encoding.GetString(this._buffer, this._offset + length, this._length - length);
			this._length++;
			return @string;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000109A4 File Offset: 0x0000EBA4
		public string ToHexString()
		{
			return Encoding.ToHexString(this._buffer, this._offset, this.Length, 0);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000109C0 File Offset: 0x0000EBC0
		public override string ToString()
		{
			return string.Format("[Buffer: Length={0}, Capacity={1}, Offset={2}]", this.Length, this.Capacity, this._offset);
		}

		// Token: 0x040001E2 RID: 482
		private byte[] _buffer;

		// Token: 0x040001E3 RID: 483
		private int _offset;

		// Token: 0x040001E4 RID: 484
		private int _capacity;

		// Token: 0x040001E5 RID: 485
		private int _length;
	}
}
