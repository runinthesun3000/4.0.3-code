using System;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class BillboardTarget : MonoBehaviour
{
	// Token: 0x0600025C RID: 604 RVA: 0x0000E324 File Offset: 0x0000C524
	private void Awake()
	{
		BillboardTarget.Target = base.transform;
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x0600025D RID: 605 RVA: 0x0000E334 File Offset: 0x0000C534
	// (set) Token: 0x0600025E RID: 606 RVA: 0x0000E33C File Offset: 0x0000C53C
	public static Transform Target { get; private set; }
}
