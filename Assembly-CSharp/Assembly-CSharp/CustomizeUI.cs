using System;
using UnityEngine;

// Token: 0x02000260 RID: 608
public class CustomizeUI : MonoBehaviour
{
	// Token: 0x06001053 RID: 4179 RVA: 0x000628F8 File Offset: 0x00060AF8
	private void Start()
	{
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x000628FC File Offset: 0x00060AFC
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
