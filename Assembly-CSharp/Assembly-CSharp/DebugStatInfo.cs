using System;
using UnityEngine;

// Token: 0x0200009F RID: 159
public class DebugStatInfo : MonoBehaviour
{
	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000512 RID: 1298 RVA: 0x000201D4 File Offset: 0x0001E3D4
	// (set) Token: 0x06000511 RID: 1297 RVA: 0x000201CC File Offset: 0x0001E3CC
	public static bool Show { get; set; }

	// Token: 0x06000513 RID: 1299 RVA: 0x000201DC File Offset: 0x0001E3DC
	private void Start()
	{
		base.useGUILayout = false;
	}
}
