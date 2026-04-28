using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000114 RID: 276
	[Serializable]
	public class Node : ICloneable
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00026688 File Offset: 0x00024888
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x00026698 File Offset: 0x00024898
		public Type RuntimeType
		{
			get
			{
				return Utils.GetTypeFromName(this.runtimeTypeName);
			}
			set
			{
				this.runtimeTypeName = value.Name;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000266A8 File Offset: 0x000248A8
		public int GetPropertyCount()
		{
			int num = this.properties.Count;
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				num += 1 + propertyArray.items.Count;
			}
			return num;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00026724 File Offset: 0x00024924
		public Property FindByHint(string hint)
		{
			foreach (Property property in this.properties)
			{
				PropertyAttribute propertyAttribute = this.GetPropertyAttribute(property.name);
				if (propertyAttribute != null && propertyAttribute.Hint == hint)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000267B4 File Offset: 0x000249B4
		public PropertyAttribute GetPropertyAttribute(string name)
		{
			try
			{
				return Utils.GetPropertyAttribute(this.RuntimeType, name);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00026800 File Offset: 0x00024A00
		public Property GetOrAddProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			Property property2 = new Property();
			property2.name = name;
			this.properties.Add(property2);
			return property2;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00026894 File Offset: 0x00024A94
		public Property GetProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00026910 File Offset: 0x00024B10
		public PropertyArray GetPropertyArray(string name)
		{
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				if (propertyArray.name == name)
				{
					return propertyArray;
				}
			}
			return null;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0002698C File Offset: 0x00024B8C
		public object Clone()
		{
			Node node = (Node)base.MemberwiseClone();
			node.properties = new List<Property>();
			node.propertyArrays = new List<PropertyArray>();
			foreach (Property property in this.properties)
			{
				node.properties.Add((Property)property.Clone());
			}
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				node.propertyArrays.Add((PropertyArray)propertyArray.Clone());
			}
			return node;
		}

		// Token: 0x040004F6 RID: 1270
		public NodeType nodeType;

		// Token: 0x040004F7 RID: 1271
		public string comment = string.Empty;

		// Token: 0x040004F8 RID: 1272
		public Rect rect = new Rect(0f, 0f, 100f, 100f);

		// Token: 0x040004F9 RID: 1273
		public int id;

		// Token: 0x040004FA RID: 1274
		public string runtimeTypeName = string.Empty;

		// Token: 0x040004FB RID: 1275
		public List<Property> properties = new List<Property>();

		// Token: 0x040004FC RID: 1276
		public List<PropertyArray> propertyArrays = new List<PropertyArray>();
	}
}
