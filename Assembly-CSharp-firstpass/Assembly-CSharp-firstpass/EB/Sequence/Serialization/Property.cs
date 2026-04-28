using System;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000111 RID: 273
	[Serializable]
	public class Property : ICloneable
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00026264 File Offset: 0x00024464
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00026284 File Offset: 0x00024484
		public Vector2 vector2Value
		{
			get
			{
				return new Vector2(this.vector4Value.x, this.vector4Value.y);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, 0f, 0f);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x000262AC File Offset: 0x000244AC
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x000262E0 File Offset: 0x000244E0
		public Vector3 vector3Value
		{
			get
			{
				return new Vector3(this.vector4Value.x, this.vector4Value.y, this.vector4Value.z);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, value.z, 0f);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00026308 File Offset: 0x00024508
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x000263B8 File Offset: 0x000245B8
		public object Value
		{
			get
			{
				switch (this.type)
				{
				case PropertyType.Int:
					return this.intValue;
				case PropertyType.Float:
					return this.floatValue;
				case PropertyType.String:
					return this.stringValue;
				case PropertyType.GameObject:
					return this.gameObjectValue;
				case PropertyType.Boolean:
					return this.intValue != 0;
				case PropertyType.Color:
					return this.colorValue;
				case PropertyType.Vector2:
					return this.vector2Value;
				case PropertyType.Vector3:
					return this.vector3Value;
				case PropertyType.Vector4:
					return this.vector4Value;
				default:
					return null;
				}
			}
			set
			{
				switch (this.type)
				{
				case PropertyType.Int:
					this.intValue = (int)value;
					break;
				case PropertyType.Float:
					this.floatValue = (float)value;
					break;
				case PropertyType.String:
					this.stringValue = (string)value;
					break;
				case PropertyType.GameObject:
					this.gameObjectValue = (GameObject)value;
					break;
				case PropertyType.Boolean:
				{
					bool flag = (bool)value;
					this.intValue = ((!flag) ? 0 : 1);
					break;
				}
				case PropertyType.Color:
				{
					Color color = (Color)value;
					this.vector4Value = new Vector4(color.r, color.g, color.b, color.a);
					this.colorValue = color;
					break;
				}
				case PropertyType.Vector2:
					this.vector2Value = (Vector2)value;
					break;
				case PropertyType.Vector3:
					this.vector3Value = (Vector3)value;
					break;
				case PropertyType.Vector4:
					this.vector4Value = (Vector4)value;
					break;
				}
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000264D0 File Offset: 0x000246D0
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x040004E5 RID: 1253
		public PropertyType type;

		// Token: 0x040004E6 RID: 1254
		public string name;

		// Token: 0x040004E7 RID: 1255
		public int intValue;

		// Token: 0x040004E8 RID: 1256
		public float floatValue;

		// Token: 0x040004E9 RID: 1257
		public string stringValue = string.Empty;

		// Token: 0x040004EA RID: 1258
		public GameObject gameObjectValue;

		// Token: 0x040004EB RID: 1259
		public Color colorValue = default(Color);

		// Token: 0x040004EC RID: 1260
		public Vector4 vector4Value = Vector4.zero;
	}
}
