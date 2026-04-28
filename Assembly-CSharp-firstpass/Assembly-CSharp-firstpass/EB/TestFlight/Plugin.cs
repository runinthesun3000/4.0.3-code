using System;

namespace EB.TestFlight
{
	// Token: 0x020001B1 RID: 433
	public static class Plugin
	{
		// Token: 0x06000D39 RID: 3385 RVA: 0x0003796C File Offset: 0x00035B6C
		private static void TestFlight_TakeOff(string apiToken)
		{
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00037970 File Offset: 0x00035B70
		private static void TestFlight_SetUDID()
		{
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00037974 File Offset: 0x00035B74
		private static void TestFlight_Log(string l)
		{
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00037978 File Offset: 0x00035B78
		private static void TestFlight_Checkpoint(string l)
		{
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0003797C File Offset: 0x00035B7C
		public static void TakeOff(string apiToken)
		{
			Plugin.TestFlight_TakeOff(apiToken);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00037984 File Offset: 0x00035B84
		public static void SetUDID()
		{
			Plugin.TestFlight_SetUDID();
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0003798C File Offset: 0x00035B8C
		public static void Log(string message)
		{
			Plugin.TestFlight_Log(message);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00037994 File Offset: 0x00035B94
		public static void Checkpoint(string message)
		{
			Plugin.TestFlight_Checkpoint(message);
		}
	}
}
