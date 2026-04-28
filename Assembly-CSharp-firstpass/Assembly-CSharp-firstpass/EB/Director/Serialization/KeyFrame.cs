using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB.Director.Serialization
{
	// Token: 0x020000B8 RID: 184
	[Serializable]
	public class KeyFrame
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0001D024 File Offset: 0x0001B224
		public KeyFrame Clone()
		{
			return new KeyFrame
			{
				frame = this.frame,
				mode = this.mode,
				data = (byte[])this.data.Clone()
			};
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001D068 File Offset: 0x0001B268
		private void AddRange(List<byte> b, byte[] d)
		{
			foreach (byte b2 in d)
			{
				b.Add(b2);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001D098 File Offset: 0x0001B298
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
		public bool BoolValue
		{
			get
			{
				return this.data.Length > 0 && this.data[0] != 0;
			}
			set
			{
				this.data = new byte[] { (!value) ? 0 : 1 };
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001D0F4 File Offset: 0x0001B2F4
		public byte ByteValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return this.data[0];
				}
				return 0;
			}
			set
			{
				this.data = new byte[] { value };
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001D108 File Offset: 0x0001B308
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001D138 File Offset: 0x0001B338
		public float FloatValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return BitConverter.ToSingle(this.data, 0);
				}
				return 0f;
			}
			set
			{
				this.data = BitConverter.GetBytes(value);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001D148 File Offset: 0x0001B348
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0001D17C File Offset: 0x0001B37C
		public Vector2 Vector2Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector2(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4));
				}
				return Vector2.zero;
			}
			set
			{
				List<byte> list = new List<byte>(8);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001D1C4 File Offset: 0x0001B3C4
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001D204 File Offset: 0x0001B404
		public Vector3 Vector3Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector3(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8));
				}
				return Vector3.zero;
			}
			set
			{
				List<byte> list = new List<byte>(12);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001D260 File Offset: 0x0001B460
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
		public Vector4 Vector4Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector4(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return Vector4.zero;
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.AddRange(list, BitConverter.GetBytes(value.w));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001D328 File Offset: 0x0001B528
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0001D394 File Offset: 0x0001B594
		public Color ColorValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Color(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return new Color(0f, 0f, 0f, 0f);
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.r));
				this.AddRange(list, BitConverter.GetBytes(value.g));
				this.AddRange(list, BitConverter.GetBytes(value.b));
				this.AddRange(list, BitConverter.GetBytes(value.a));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0001D404 File Offset: 0x0001B604
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0001D49C File Offset: 0x0001B69C
		public QuatPos QuatPosValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					QuatPos quatPos;
					quatPos.quat = new Quaternion(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
					quatPos.pos = new Vector3(BitConverter.ToSingle(this.data, 16), BitConverter.ToSingle(this.data, 20), BitConverter.ToSingle(this.data, 24));
					return quatPos;
				}
				return default(QuatPos);
			}
			set
			{
				List<byte> list = new List<byte>(28);
				this.AddRange(list, BitConverter.GetBytes(value.quat.x));
				this.AddRange(list, BitConverter.GetBytes(value.quat.y));
				this.AddRange(list, BitConverter.GetBytes(value.quat.z));
				this.AddRange(list, BitConverter.GetBytes(value.quat.w));
				this.AddRange(list, BitConverter.GetBytes(value.pos.x));
				this.AddRange(list, BitConverter.GetBytes(value.pos.y));
				this.AddRange(list, BitConverter.GetBytes(value.pos.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001D568 File Offset: 0x0001B768
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0001D59C File Offset: 0x0001B79C
		public string StringValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return KeyFrame._encoding.GetString(this.data);
				}
				return string.Empty;
			}
			set
			{
				this.data = KeyFrame._encoding.GetBytes(value);
			}
		}

		// Token: 0x04000367 RID: 871
		public int frame;

		// Token: 0x04000368 RID: 872
		public BlendMode mode = BlendMode.Linear;

		// Token: 0x04000369 RID: 873
		public byte[] data = new byte[0];

		// Token: 0x0400036A RID: 874
		private static Encoding _encoding = new UTF8Encoding();
	}
}
