using System;
using UnityEngine;

// Token: 0x0200026E RID: 622
public class FriendsUI : MonoBehaviour
{
	// Token: 0x060010E4 RID: 4324 RVA: 0x00066C40 File Offset: 0x00064E40
	private void Start()
	{
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00066C44 File Offset: 0x00064E44
	private void OnOpenPopup()
	{
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x00066C48 File Offset: 0x00064E48
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
