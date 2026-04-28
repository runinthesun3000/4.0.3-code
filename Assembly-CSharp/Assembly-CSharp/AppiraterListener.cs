using System;
using EB.Sparx;

// Token: 0x0200022A RID: 554
public class AppiraterListener : EB.Sparx.AppiraterListener
{
	// Token: 0x06000E86 RID: 3718 RVA: 0x000564F4 File Offset: 0x000546F4
	public void OnDisplay()
	{
		Telemetry.Event("rate_display", 1, null);
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x00056504 File Offset: 0x00054704
	public void OnRated()
	{
		Telemetry.Event("rate_rated", 1, null);
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x00056514 File Offset: 0x00054714
	public void OnDeclined()
	{
		Telemetry.Event("rate_declined", 1, null);
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x00056524 File Offset: 0x00054724
	public void OnRemind()
	{
		Telemetry.Event("rate_remind", 1, null);
	}
}
