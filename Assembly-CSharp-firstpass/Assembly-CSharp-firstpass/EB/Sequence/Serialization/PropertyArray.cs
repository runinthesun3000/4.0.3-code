using System;
using System.Collections.Generic;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000113 RID: 275
	[Serializable]
	public class PropertyArray : ICloneable
	{
		// Token: 0x060007CA RID: 1994 RVA: 0x000264F8 File Offset: 0x000246F8
		public bool Resize(int count)
		{
			bool flag = false;
			if (count < this.items.Count)
			{
				this.items.RemoveRange(count, this.items.Count - count);
				flag = true;
			}
			else
			{
				while (this.items.Count < count)
				{
					Property property = new Property();
					property.name = string.Format("{0}[{1}]", this.name, this.items.Count);
					property.type = this.type;
					this.items.Add(property);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00026598 File Offset: 0x00024798
		public object Clone()
		{
			PropertyArray propertyArray = (PropertyArray)base.MemberwiseClone();
			propertyArray.items = new List<Property>();
			foreach (Property property in this.items)
			{
				propertyArray.items.Add((Property)property.Clone());
			}
			return propertyArray;
		}

		// Token: 0x040004F3 RID: 1267
		public string name = string.Empty;

		// Token: 0x040004F4 RID: 1268
		public PropertyType type;

		// Token: 0x040004F5 RID: 1269
		public List<Property> items = new List<Property>();
	}
}
