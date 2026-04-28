using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class CarPartCategory : MonoBehaviour
{
	// Token: 0x17000077 RID: 119
	// (get) Token: 0x0600037E RID: 894 RVA: 0x0001513C File Offset: 0x0001333C
	// (set) Token: 0x0600037F RID: 895 RVA: 0x00015144 File Offset: 0x00013344
	public CarDB.PART_CATEGORY Category
	{
		get
		{
			return this._category;
		}
		set
		{
			this._category = value;
		}
	}

	// Token: 0x04000320 RID: 800
	public CarDB.PART_CATEGORY _category;
}
