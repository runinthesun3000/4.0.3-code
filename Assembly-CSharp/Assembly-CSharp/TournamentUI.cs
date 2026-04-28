using System;
using UnityEngine;

// Token: 0x020002F0 RID: 752
public class TournamentUI : MonoBehaviour
{
	// Token: 0x0600169D RID: 5789 RVA: 0x0009B020 File Offset: 0x00099220
	private void Start()
	{
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x0009B024 File Offset: 0x00099224
	private void OnOpenPopup()
	{
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x0009B028 File Offset: 0x00099228
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
