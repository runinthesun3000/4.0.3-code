using System;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class OXAndroid : MonoBehaviour
{
	// Token: 0x060012A9 RID: 4777 RVA: 0x00059E08 File Offset: 0x00058008
	// Note: this type is marked as 'beforefieldinit'.
	static OXAndroid()
	{
		OXAndroid.onBannerAdDidLoad = delegate
		{
		};
		OXAndroid.onBannerAdFailedToLoad = delegate
		{
		};
		OXAndroid.onBannerActionWillBegin = delegate
		{
		};
		OXAndroid.onBannerActionDidBegin = delegate
		{
		};
		OXAndroid.onBannerActionDidFinish = delegate
		{
		};
		OXAndroid.onBannerActionDenied = delegate
		{
		};
		OXAndroid.onBannerAdClose = delegate
		{
		};
		OXAndroid.onInterstitialAdDidLoad = delegate
		{
		};
		OXAndroid.onInterstitialAdFailedToLoad = delegate
		{
		};
		OXAndroid.onInterstitialActionWillBegin = delegate
		{
		};
		OXAndroid.onInterstitialActionDidBegin = delegate
		{
		};
		OXAndroid.onInterstitialActionDidFinish = delegate
		{
		};
		OXAndroid.onInterstitialActionDenied = delegate
		{
		};
		OXAndroid.onInterstitialAdClose = delegate
		{
		};
	}

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x060012AA RID: 4778 RVA: 0x0005A018 File Offset: 0x00058218
	// (remove) Token: 0x060012AB RID: 4779 RVA: 0x0005A030 File Offset: 0x00058230
	public static event Action onBannerAdDidLoad;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x060012AC RID: 4780 RVA: 0x0005A048 File Offset: 0x00058248
	// (remove) Token: 0x060012AD RID: 4781 RVA: 0x0005A060 File Offset: 0x00058260
	public static event Action onBannerAdFailedToLoad;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x060012AE RID: 4782 RVA: 0x0005A078 File Offset: 0x00058278
	// (remove) Token: 0x060012AF RID: 4783 RVA: 0x0005A090 File Offset: 0x00058290
	public static event Action onBannerActionWillBegin;

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x060012B0 RID: 4784 RVA: 0x0005A0A8 File Offset: 0x000582A8
	// (remove) Token: 0x060012B1 RID: 4785 RVA: 0x0005A0C0 File Offset: 0x000582C0
	public static event Action onBannerActionDidBegin;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x060012B2 RID: 4786 RVA: 0x0005A0D8 File Offset: 0x000582D8
	// (remove) Token: 0x060012B3 RID: 4787 RVA: 0x0005A0F0 File Offset: 0x000582F0
	public static event Action onBannerActionDidFinish;

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x060012B4 RID: 4788 RVA: 0x0005A108 File Offset: 0x00058308
	// (remove) Token: 0x060012B5 RID: 4789 RVA: 0x0005A120 File Offset: 0x00058320
	public static event Action onBannerActionDenied;

	// Token: 0x14000029 RID: 41
	// (add) Token: 0x060012B6 RID: 4790 RVA: 0x0005A138 File Offset: 0x00058338
	// (remove) Token: 0x060012B7 RID: 4791 RVA: 0x0005A150 File Offset: 0x00058350
	public static event Action onBannerAdClose;

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x060012B8 RID: 4792 RVA: 0x0005A168 File Offset: 0x00058368
	// (remove) Token: 0x060012B9 RID: 4793 RVA: 0x0005A180 File Offset: 0x00058380
	public static event Action onInterstitialAdDidLoad;

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x060012BA RID: 4794 RVA: 0x0005A198 File Offset: 0x00058398
	// (remove) Token: 0x060012BB RID: 4795 RVA: 0x0005A1B0 File Offset: 0x000583B0
	public static event Action onInterstitialAdFailedToLoad;

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x060012BC RID: 4796 RVA: 0x0005A1C8 File Offset: 0x000583C8
	// (remove) Token: 0x060012BD RID: 4797 RVA: 0x0005A1E0 File Offset: 0x000583E0
	public static event Action onInterstitialActionWillBegin;

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x060012BE RID: 4798 RVA: 0x0005A1F8 File Offset: 0x000583F8
	// (remove) Token: 0x060012BF RID: 4799 RVA: 0x0005A210 File Offset: 0x00058410
	public static event Action onInterstitialActionDidBegin;

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x060012C0 RID: 4800 RVA: 0x0005A228 File Offset: 0x00058428
	// (remove) Token: 0x060012C1 RID: 4801 RVA: 0x0005A240 File Offset: 0x00058440
	public static event Action onInterstitialActionDidFinish;

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x060012C2 RID: 4802 RVA: 0x0005A258 File Offset: 0x00058458
	// (remove) Token: 0x060012C3 RID: 4803 RVA: 0x0005A270 File Offset: 0x00058470
	public static event Action onInterstitialActionDenied;

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x060012C4 RID: 4804 RVA: 0x0005A288 File Offset: 0x00058488
	// (remove) Token: 0x060012C5 RID: 4805 RVA: 0x0005A2A0 File Offset: 0x000584A0
	public static event Action onInterstitialAdClose;

	// Token: 0x060012C6 RID: 4806 RVA: 0x0005A2B8 File Offset: 0x000584B8
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		OXAndroid.SetCallbackHandlerName(base.gameObject.name);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0005A2F4 File Offset: 0x000584F4
	private static AndroidJavaObject getPlugin()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		if (OXAndroid._plugin == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.openx.unityplugin.OXUnityPlugin"))
			{
				OXAndroid._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
			}
		}
		return OXAndroid._plugin;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0005A370 File Offset: 0x00058570
	public static void createInterstitial(string domain, string puid, string luid, float dimAmount, ClosePosition closePosition)
	{
		OXAndroid.getPlugin().Call("createInterstitial", new object[]
		{
			domain,
			puid,
			luid,
			dimAmount,
			(int)closePosition
		});
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x0005A3B4 File Offset: 0x000585B4
	public static void loadInterstitial()
	{
		OXAndroid.getPlugin().Call("loadInterstitial", new object[0]);
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x0005A3CC File Offset: 0x000585CC
	public static void showInterstitial()
	{
		OXAndroid.getPlugin().Call("showInterstitial", new object[0]);
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x0005A3E4 File Offset: 0x000585E4
	public static void setAdCallParams(int userAge, string dma, OXEthnicity userEthnicity, OXGender userGender, int userAnnualIncome, OXMaritalStatus maritalStatus, string appStoreMarketURL)
	{
		OXAndroid.getPlugin().Call("setAdCallParams", new object[]
		{
			userAge,
			dma,
			(int)userEthnicity,
			(int)userGender,
			userAnnualIncome,
			(int)maritalStatus,
			appStoreMarketURL
		});
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0005A440 File Offset: 0x00058640
	public static void setCustomParameter(string key, string value)
	{
		OXAndroid.getPlugin().Call("setCustomParameter", new object[] { key, value });
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0005A460 File Offset: 0x00058660
	public static void createBanner(ADPlacememnt placement, string domain, string puid, string luid, int adChangeInterval)
	{
		OXAndroid.getPlugin().Call("createBanner", new object[]
		{
			(int)placement,
			domain,
			puid,
			luid,
			adChangeInterval
		});
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x0005A4A4 File Offset: 0x000586A4
	public static void loadBanner()
	{
		OXAndroid.getPlugin().Call("loadBanner", new object[0]);
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0005A4BC File Offset: 0x000586BC
	public static void showBanner()
	{
		OXAndroid.getPlugin().Call("showBanner", new object[0]);
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x0005A4D4 File Offset: 0x000586D4
	public static void hideBanner()
	{
		OXAndroid.getPlugin().Call("hideBanner", new object[0]);
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x0005A4EC File Offset: 0x000586EC
	public static void log(string msg)
	{
		OXAndroid.getPlugin().CallStatic("logUnityMessage", new object[] { msg });
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0005A508 File Offset: 0x00058708
	private static void SetCallbackHandlerName(string name)
	{
		OXAndroid.getPlugin().CallStatic("SetCallbackHandlerName", new object[] { name });
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x0005A524 File Offset: 0x00058724
	public static void setDisabledSupportFlags(int flags)
	{
		OXAndroid.getPlugin().CallStatic("setDisabledSupportFlags", new object[] { flags });
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0005A544 File Offset: 0x00058744
	public void bannerAdDidLoad(string message)
	{
		OXAndroid.onBannerAdDidLoad();
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x0005A550 File Offset: 0x00058750
	public void bannerAdFailedToLoad(string message)
	{
		OXAndroid.onBannerAdFailedToLoad();
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0005A55C File Offset: 0x0005875C
	public void bannerActionWillBegin(string message)
	{
		OXAndroid.onBannerActionWillBegin();
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x0005A568 File Offset: 0x00058768
	public void bannerActionDidBegin(string message)
	{
		OXAndroid.onBannerActionDidBegin();
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x0005A574 File Offset: 0x00058774
	public void bannerActionDidFinish(string message)
	{
		OXAndroid.onBannerActionDidFinish();
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0005A580 File Offset: 0x00058780
	public void bannerActionDenied(string message)
	{
		OXAndroid.onBannerActionDenied();
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x0005A58C File Offset: 0x0005878C
	public void bannerAdClose(string message)
	{
		OXAndroid.onBannerAdClose();
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0005A598 File Offset: 0x00058798
	public void interstitialAdDidLoad(string message)
	{
		OXAndroid.onInterstitialAdDidLoad();
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0005A5A4 File Offset: 0x000587A4
	public void interstitialAdFailedToLoad(string message)
	{
		OXAndroid.onInterstitialAdFailedToLoad();
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0005A5B0 File Offset: 0x000587B0
	public void interstitialActionWillBegin(string message)
	{
		OXAndroid.onInterstitialActionWillBegin();
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x0005A5BC File Offset: 0x000587BC
	public void interstitialActionDidBegin(string message)
	{
		OXAndroid.onInterstitialActionDidBegin();
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x0005A5C8 File Offset: 0x000587C8
	public void interstitialActionDidFinish(string message)
	{
		OXAndroid.onInterstitialActionDidFinish();
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0005A5D4 File Offset: 0x000587D4
	public void interstitialActionDenied(string message)
	{
		OXAndroid.onInterstitialActionDenied();
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x0005A5E0 File Offset: 0x000587E0
	public void interstitialAdClose(string message)
	{
		OXAndroid.onInterstitialAdClose();
	}

	// Token: 0x04000C0C RID: 3084
	public static int SMS = 1;

	// Token: 0x04000C0D RID: 3085
	public static int TEL = 2;

	// Token: 0x04000C0E RID: 3086
	public static int EMAIL = 4;

	// Token: 0x04000C0F RID: 3087
	public static int CALENDAR = 8;

	// Token: 0x04000C10 RID: 3088
	public static int STORE_PICTURE = 16;

	// Token: 0x04000C11 RID: 3089
	public static int INLINE_VIDEO = 32;

	// Token: 0x04000C12 RID: 3090
	private static AndroidJavaObject _plugin;
}
