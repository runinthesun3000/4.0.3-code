using System;
using UnityEngine;

// Token: 0x02000289 RID: 649
public class LeaderboardUI : MonoBehaviour
{
	// Token: 0x060011E6 RID: 4582 RVA: 0x0006DC2C File Offset: 0x0006BE2C
	private void Start()
	{
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x0006DC30 File Offset: 0x0006BE30
	private void OnOpenPopup()
	{
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x0006DC34 File Offset: 0x0006BE34
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
