using System;
using UnityEngine;

// Token: 0x020002AA RID: 682
public class MyCrewUI : MonoBehaviour
{
	// Token: 0x06001392 RID: 5010 RVA: 0x0007CD00 File Offset: 0x0007AF00
	private void Start()
	{
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0007CD04 File Offset: 0x0007AF04
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
