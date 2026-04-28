using System;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class UnlockFrameRate2 : MonoBehaviour
{
	// Token: 0x060001C9 RID: 457 RVA: 0x00008844 File Offset: 0x00006A44
	private void Awake()
	{
		Application.targetFrameRate = -1;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000884C File Offset: 0x00006A4C
	private void Update()
	{
	}
}
