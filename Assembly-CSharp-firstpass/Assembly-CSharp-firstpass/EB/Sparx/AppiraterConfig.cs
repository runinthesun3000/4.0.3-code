using System;

namespace EB.Sparx
{
	// Token: 0x02000142 RID: 322
	public class AppiraterConfig
	{
		// Token: 0x04000582 RID: 1410
		public string AppId = string.Empty;

		// Token: 0x04000583 RID: 1411
		public double DaysUntilPrompt = 1.0;

		// Token: 0x04000584 RID: 1412
		public int UsesUntilPrompt = 10;

		// Token: 0x04000585 RID: 1413
		public int SignificantEventsUntilPrompt = 3;

		// Token: 0x04000586 RID: 1414
		public double TimeBeforeReminding = 86400.0;

		// Token: 0x04000587 RID: 1415
		public bool CanPromptOnLaunched;

		// Token: 0x04000588 RID: 1416
		public bool CanPromptOnUse;

		// Token: 0x04000589 RID: 1417
		public bool CanPromptOnEvent;

		// Token: 0x0400058A RID: 1418
		public string Title = string.Empty;

		// Token: 0x0400058B RID: 1419
		public string Message = string.Empty;

		// Token: 0x0400058C RID: 1420
		public string RateButton = string.Empty;

		// Token: 0x0400058D RID: 1421
		public string CancelButton = string.Empty;

		// Token: 0x0400058E RID: 1422
		public string RemindButton = string.Empty;

		// Token: 0x0400058F RID: 1423
		public AppiraterListener Listener;
	}
}
