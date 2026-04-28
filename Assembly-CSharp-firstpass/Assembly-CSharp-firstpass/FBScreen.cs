using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001BF RID: 447
public class FBScreen
{
	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00039270 File Offset: 0x00037470
	// (set) Token: 0x06000DAE RID: 3502 RVA: 0x00039278 File Offset: 0x00037478
	public static bool FullScreen
	{
		get
		{
			return Screen.fullScreen;
		}
		set
		{
			Screen.fullScreen = value;
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00039280 File Offset: 0x00037480
	public static bool Resizable
	{
		get
		{
			return FBScreen.resizable;
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00039288 File Offset: 0x00037488
	public static int Width
	{
		get
		{
			return Screen.width;
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00039290 File Offset: 0x00037490
	public static int Height
	{
		get
		{
			return Screen.height;
		}
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x00039298 File Offset: 0x00037498
	public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
	{
		Screen.SetResolution(width, height, fullscreen, preferredRefreshRate);
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x000392A4 File Offset: 0x000374A4
	public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
	{
		int num = Screen.height / height * width;
		Screen.SetResolution(num, Screen.height, Screen.fullScreen);
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x000392CC File Offset: 0x000374CC
	public static void SetUnityPlayerEmbedCSS(string key, string value)
	{
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x000392D0 File Offset: 0x000374D0
	public static FBScreen.Layout.OptionLeft Left(float amount)
	{
		return new FBScreen.Layout.OptionLeft
		{
			Amount = amount
		};
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x000392EC File Offset: 0x000374EC
	public static FBScreen.Layout.OptionTop Top(float amount)
	{
		return new FBScreen.Layout.OptionTop
		{
			Amount = amount
		};
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x00039308 File Offset: 0x00037508
	public static FBScreen.Layout.OptionCenterHorizontal CenterHorizontal()
	{
		return new FBScreen.Layout.OptionCenterHorizontal();
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00039310 File Offset: 0x00037510
	public static FBScreen.Layout.OptionCenterVertical CenterVertical()
	{
		return new FBScreen.Layout.OptionCenterVertical();
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00039318 File Offset: 0x00037518
	private static void SetLayout(IEnumerable<FBScreen.Layout> parameters)
	{
	}

	// Token: 0x0400078A RID: 1930
	private static bool resizable;

	// Token: 0x020001C0 RID: 448
	public class Layout
	{
		// Token: 0x020001C1 RID: 449
		public class OptionLeft : FBScreen.Layout
		{
			// Token: 0x0400078B RID: 1931
			public float Amount;
		}

		// Token: 0x020001C2 RID: 450
		public class OptionTop : FBScreen.Layout
		{
			// Token: 0x0400078C RID: 1932
			public float Amount;
		}

		// Token: 0x020001C3 RID: 451
		public class OptionCenterHorizontal : FBScreen.Layout
		{
		}

		// Token: 0x020001C4 RID: 452
		public class OptionCenterVertical : FBScreen.Layout
		{
		}
	}
}
