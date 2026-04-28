using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class UnlockFrameRate : MonoBehaviour
{
	// Token: 0x060001C6 RID: 454 RVA: 0x00008830 File Offset: 0x00006A30
	private void Awake()
	{
		Application.targetFrameRate = -1;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00008838 File Offset: 0x00006A38
	private void Update()
	{
	}
}
