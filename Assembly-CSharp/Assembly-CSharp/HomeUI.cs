using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000283 RID: 643
public class HomeUI : MonoBehaviour
{
	// Token: 0x060011CB RID: 4555 RVA: 0x0006D364 File Offset: 0x0006B564
	private void Start()
	{
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0006D380 File Offset: 0x0006B580
	private void OnNextClicked()
	{
		ScreenManager.Instance.OpenScreen("GarageUI", false);
		UICameraController.Instance.SelectionMade("HOME");
	}
}
