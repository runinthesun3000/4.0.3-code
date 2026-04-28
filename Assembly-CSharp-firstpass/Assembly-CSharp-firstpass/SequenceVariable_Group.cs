using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Variables/Group", VariableType = typeof(GameObject))]
public class SequenceVariable_Group : Variable
{
	// Token: 0x170000AE RID: 174
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x00025ACC File Offset: 0x00023CCC
	// (set) Token: 0x0600077B RID: 1915 RVA: 0x00025ADC File Offset: 0x00023CDC
	public override object Value
	{
		get
		{
			return this._items.ToArray();
		}
		set
		{
			if (value != null)
			{
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object obj in enumerable)
					{
						this._items.Add(obj);
					}
				}
				else
				{
					this._items.Add(value);
				}
			}
			else
			{
				this._items.Clear();
			}
		}
	}

	// Token: 0x040004BC RID: 1212
	private List<object> _items = new List<object>();
}
