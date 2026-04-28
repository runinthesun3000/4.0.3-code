using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000219 RID: 537
public class RenderQualitySettings : MonoBehaviour
{
	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00052650 File Offset: 0x00050850
	public static RenderQualitySettings Instance
	{
		get
		{
			if (RenderQualitySettings._this == null)
			{
				GameObject gameObject = new GameObject("RenderQualitySettings");
				gameObject.AddComponent<RenderQualitySettings>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return RenderQualitySettings._this;
		}
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0005268C File Offset: 0x0005088C
	public static bool IsSlowDevice()
	{
		return RenderQualitySettings.s_isSlowDevice;
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x00052694 File Offset: 0x00050894
	public RenderQualitySettings.EBG_ANDROID QualitySetting()
	{
		return this.m_qualitySetting;
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0005269C File Offset: 0x0005089C
	public bool IsInitialized()
	{
		return this.m_isInitialized;
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x000526A4 File Offset: 0x000508A4
	private void Awake()
	{
		if (RenderQualitySettings._this != null)
		{
			global::EB.Debug.LogError("More than one RenderQualitySettings", new object[0]);
		}
		RenderQualitySettings._this = this;
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x000526D8 File Offset: 0x000508D8
	private void LateUpdate()
	{
		if (!this.m_isInitialized)
		{
			this.m_environmentSetting = RenderQualitySettings.EBG_ENV.GARAGE;
			this.SetupEnvironment(false);
		}
		if (this.m_ShaderGlobal != null)
		{
		}
		PlanarReflectionManager.Instance.Render(this.m_environmentSetting);
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x00052720 File Offset: 0x00050920
	private IEnumerator Start()
	{
		this.SetupEnvironment(false);
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0005273C File Offset: 0x0005093C
	private void LoadDeviceRenderSettings(bool forceReload)
	{
		if (this.m_RenderSettings != null && !forceReload)
		{
			return;
		}
		this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.max1x;
		if (this.PlatformOverride != RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride)
		{
			this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)this.PlatformOverride;
		}
		else
		{
			TextAsset textAsset = Assets.Load("DeviceMappingAndroid", typeof(TextAsset)) as TextAsset;
			Hashtable hashtable = (Hashtable)JSON.Parse(textAsset.text);
			hashtable = Dot.Object("device_mapping", Hub.Instance.LoginManager.LoginData, hashtable);
			string text = SystemInfo.deviceModel.ToLower();
			string text2 = SystemInfo.graphicsDeviceName.ToLower();
			string text3 = Dot.String("device." + text + ".gpu." + text2, hashtable, "MISSING");
			if (text3 == "MISSING")
			{
				text3 = Dot.String("device." + text + ".qs", hashtable, "MISSING");
				if (text3 == "MISSING")
				{
					text3 = Dot.String("gpu." + text2 + ".qs", hashtable, "MISSING");
					if (text3 == "MISSING")
					{
						text3 = RenderQualitySettings.EBG_ANDROID.base1x.ToString();
						global::EB.Debug.Log("No device or GPU mapping, using Base1x", new object[0]);
					}
					else
					{
						global::EB.Debug.Log("Found GPU mapping " + text3, new object[0]);
					}
				}
				else
				{
					global::EB.Debug.Log("Found device mapping " + text3, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.Log("Found device and gpu mapping " + text3, new object[0]);
			}
			try
			{
				this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)((int)Enum.Parse(typeof(RenderQualitySettings.EBG_ANDROID), text3));
			}
			catch (Exception ex)
			{
				this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.base1x;
			}
		}
		TextAsset textAsset2 = Assets.Load("RenderSettingsAndroid", typeof(TextAsset)) as TextAsset;
		Hashtable hashtable2 = (Hashtable)JSON.Parse(textAsset2.text);
		this.m_RenderSettings = Dot.Object(this.m_qualitySetting.ToString(), hashtable2, null);
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x00052980 File Offset: 0x00050B80
	private void SetupEnvironment(bool forceReload = false)
	{
		this.LoadDeviceRenderSettings(forceReload);
		if (this.m_RenderSettings != null)
		{
			this.m_QualitySettingsName = Dot.String("qs", this.m_RenderSettings, "High");
			this.m_LOD = SnowManager.Instance.RemapLOD((RenderQualitySettings.EBG_LOD)Dot.Integer("lod." + this.m_environmentSetting.ToString(), this.m_RenderSettings, 500));
			ArrayList arrayList = Dot.Array("hide." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_lastPlatformHiddenLayerMask = RenderQualitySettings.m_platformHiddenLayerMask;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text);
			}
			ArrayList arrayList2 = Dot.Array("reflect." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
			foreach (object obj2 in arrayList2)
			{
				string text2 = (string)obj2;
				RenderQualitySettings.m_platformReflectionLayerMask |= 1 << LayerMask.NameToLayer(text2);
			}
			this.m_platformReflectionQuality = (PlanarReflectionManager.REFLECTION_QUALITY)Dot.Integer("reflectionq", this.m_RenderSettings, 0);
			RenderQualitySettings.s_isSlowDevice = Dot.Bool("slow", this.m_RenderSettings, false);
			this.m_MSAA = (RenderQualitySettings.EBG_MSAA)Dot.Integer("msaa", this.m_RenderSettings, 0);
		}
		else
		{
			global::EB.Debug.Log(this.m_qualitySetting + " could not be found in render settings", new object[0]);
			this.m_QualitySettingsName = "Low";
			this.m_LOD = SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._100);
			QualitySettings.antiAliasing = 1;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (string text3 in "blur,road_decal,props,fx,light_blooms,crowd".Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
			{
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text3);
			}
			RenderQualitySettings.s_isSlowDevice = true;
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
		}
		if (this.SetQualitySetting())
		{
			Shader.globalMaximumLOD = (int)this.m_LOD;
		}
		else
		{
			global::EB.Debug.LogError("Unknow Quality Settings " + this.m_QualitySettingsName, new object[0]);
			this.SetDefaultQualitySettings();
		}
		if (RenderQualitySettings.m_platformReflectionLayerMask != 0)
		{
			PlanarReflectionManager.Instance.Init(this.m_platformReflectionQuality);
		}
		PlanarReflectionManager.Instance.SetLayerMask(RenderQualitySettings.m_platformReflectionLayerMask);
		this.SetCullingMasks();
		this.SetupShaderGlobals();
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x00052CD8 File Offset: 0x00050ED8
	private void SetDefaultQualitySettings()
	{
		this.m_QualitySettingsName = "High";
		if (!this.SetQualitySetting())
		{
			global::EB.Debug.LogError("Unknow High Quality Settings!", new object[0]);
		}
		Shader.globalMaximumLOD = (int)SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._500);
		QualitySettings.antiAliasing = 1;
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x00052D28 File Offset: 0x00050F28
	private bool SetQualitySetting()
	{
		string[] names = QualitySettings.names;
		for (int i = 0; i < names.Length; i++)
		{
			if (this.m_QualitySettingsName.Equals(names[i]))
			{
				QualitySettings.SetQualityLevel(i, true);
				QualitySettings.antiAliasing = (int)this.m_MSAA;
				this.m_isInitialized = true;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x00052D80 File Offset: 0x00050F80
	private void SetCullingMasks()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null && gameObject.camera != null)
		{
			gameObject.camera.cullingMask |= RenderQualitySettings.m_lastPlatformHiddenLayerMask;
			gameObject.camera.cullingMask &= ~RenderQualitySettings.m_platformHiddenLayerMask;
			SnowManager.Instance.SetDCCamera(gameObject);
		}
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x00052DFC File Offset: 0x00050FFC
	private void SetupShaderGlobals()
	{
		Shader.EnableKeyword((!this.m_packUVs) ? "DONT_PACK_UVS" : "PACK_UVS");
		Shader.DisableKeyword((!this.m_packUVs) ? "PACK_UVS" : "DONT_PACK_UVS");
		string text = this.m_environmentSetting.ToString().ToLower();
		if (this.last_env_name != text)
		{
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.WillUnload();
				Assets.Unload(this.m_ShaderGlobal);
			}
			this.m_ShaderGlobal = Assets.Load<ShaderGlobals>("RenderSettings/" + text + ((!SnowManager.Instance.IsSnowing()) ? "_render_settings" : "_snow_render_settings"));
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.DidLoad();
			}
			else
			{
				global::EB.Debug.LogError("Couldn't load any render settings", new object[0]);
			}
			this.last_env_name = text;
		}
		if (this.m_ShaderGlobal != null)
		{
			this.m_ShaderGlobal.Apply();
		}
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x00052F20 File Offset: 0x00051120
	public void LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV env, bool forceReload = false)
	{
		this.m_environmentSetting = env;
		this.SetupEnvironment(forceReload);
		SnowManager.Instance.SwitchEnvironment();
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x00052F3C File Offset: 0x0005113C
	public void ReloadEnvironmentSettings()
	{
		this.LoadEnvironmentSettings(this.m_environmentSetting, true);
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x00052F4C File Offset: 0x0005114C
	public RenderQualitySettings.EBG_ENV CurrentEnvironment()
	{
		return this.m_environmentSetting;
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x00052F54 File Offset: 0x00051154
	public RenderQualitySettings.EBG_LOD CurrentLOD()
	{
		return this.m_LOD;
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x00052F5C File Offset: 0x0005115C
	public bool PackUVs()
	{
		return this.m_packUVs;
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x00052F64 File Offset: 0x00051164
	public void SetPackUVs(bool packUVs)
	{
		this.m_packUVs = packUVs;
		this.SetupShaderGlobals();
	}

	// Token: 0x04000CD7 RID: 3287
	public RenderQualitySettings.EBG_PLATFORM_OVERRIDE PlatformOverride = RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride;

	// Token: 0x04000CD8 RID: 3288
	private static RenderQualitySettings _this;

	// Token: 0x04000CD9 RID: 3289
	private static bool s_isSlowDevice = false;

	// Token: 0x04000CDA RID: 3290
	public static LayerMask m_platformHiddenLayerMask = 0;

	// Token: 0x04000CDB RID: 3291
	private static LayerMask m_lastPlatformHiddenLayerMask = 0;

	// Token: 0x04000CDC RID: 3292
	private static LayerMask m_platformReflectionLayerMask = 0;

	// Token: 0x04000CDD RID: 3293
	private PlanarReflectionManager.REFLECTION_QUALITY m_platformReflectionQuality;

	// Token: 0x04000CDE RID: 3294
	private RenderQualitySettings.EBG_LOD m_LOD;

	// Token: 0x04000CDF RID: 3295
	private RenderQualitySettings.EBG_ENV m_environmentSetting;

	// Token: 0x04000CE0 RID: 3296
	private RenderQualitySettings.EBG_MSAA m_MSAA = RenderQualitySettings.EBG_MSAA.x1;

	// Token: 0x04000CE1 RID: 3297
	private bool m_packUVs;

	// Token: 0x04000CE2 RID: 3298
	private string m_QualitySettingsName;

	// Token: 0x04000CE3 RID: 3299
	private ShaderGlobals m_ShaderGlobal;

	// Token: 0x04000CE4 RID: 3300
	private Hashtable m_RenderSettings;

	// Token: 0x04000CE5 RID: 3301
	private bool m_isInitialized;

	// Token: 0x04000CE6 RID: 3302
	public bool m_showOnStart;

	// Token: 0x04000CE7 RID: 3303
	private static string m_platformInfoDEBUG;

	// Token: 0x04000CE8 RID: 3304
	private RenderQualitySettings.EBG_ANDROID m_qualitySetting;

	// Token: 0x04000CE9 RID: 3305
	private string last_env_name = string.Empty;

	// Token: 0x0200021A RID: 538
	public enum EBG_IOS
	{
		// Token: 0x04000CEB RID: 3307
		Unknown,
		// Token: 0x04000CEC RID: 3308
		iPodTouch1Gen = 4,
		// Token: 0x04000CED RID: 3309
		iPodTouch2Gen,
		// Token: 0x04000CEE RID: 3310
		iPodTouch3Gen,
		// Token: 0x04000CEF RID: 3311
		iPodTouch4Gen = 9,
		// Token: 0x04000CF0 RID: 3312
		iPodTouch5Gen = 14,
		// Token: 0x04000CF1 RID: 3313
		iPad1Gen = 7,
		// Token: 0x04000CF2 RID: 3314
		iPad2Gen = 10,
		// Token: 0x04000CF3 RID: 3315
		iPad3Gen = 12,
		// Token: 0x04000CF4 RID: 3316
		iPad4Gen = 16,
		// Token: 0x04000CF5 RID: 3317
		iPadAir = 19,
		// Token: 0x04000CF6 RID: 3318
		iPadMini1Gen = 15,
		// Token: 0x04000CF7 RID: 3319
		iPadMini2Gen = 20,
		// Token: 0x04000CF8 RID: 3320
		iPhone = 1,
		// Token: 0x04000CF9 RID: 3321
		iPhone3G,
		// Token: 0x04000CFA RID: 3322
		iPhone3GS,
		// Token: 0x04000CFB RID: 3323
		iPhone4 = 8,
		// Token: 0x04000CFC RID: 3324
		iPhone4S = 11,
		// Token: 0x04000CFD RID: 3325
		iPhone5 = 13,
		// Token: 0x04000CFE RID: 3326
		iPhone5C = 17,
		// Token: 0x04000CFF RID: 3327
		iPhone5S,
		// Token: 0x04000D00 RID: 3328
		iPhoneUnknown = 10001,
		// Token: 0x04000D01 RID: 3329
		iPadUnknown,
		// Token: 0x04000D02 RID: 3330
		iPodTouchUnknown
	}

	// Token: 0x0200021B RID: 539
	public enum EBG_ANDROID
	{
		// Token: 0x04000D04 RID: 3332
		base1x = 10004,
		// Token: 0x04000D05 RID: 3333
		base2x,
		// Token: 0x04000D06 RID: 3334
		low1x,
		// Token: 0x04000D07 RID: 3335
		low2x,
		// Token: 0x04000D08 RID: 3336
		low4x,
		// Token: 0x04000D09 RID: 3337
		med1x,
		// Token: 0x04000D0A RID: 3338
		med2x,
		// Token: 0x04000D0B RID: 3339
		med4x,
		// Token: 0x04000D0C RID: 3340
		medhigh1x,
		// Token: 0x04000D0D RID: 3341
		medhigh2x,
		// Token: 0x04000D0E RID: 3342
		medhigh4x,
		// Token: 0x04000D0F RID: 3343
		high1x,
		// Token: 0x04000D10 RID: 3344
		high2x,
		// Token: 0x04000D11 RID: 3345
		high4x,
		// Token: 0x04000D12 RID: 3346
		higher1x,
		// Token: 0x04000D13 RID: 3347
		higher2x,
		// Token: 0x04000D14 RID: 3348
		higher4x,
		// Token: 0x04000D15 RID: 3349
		max1x,
		// Token: 0x04000D16 RID: 3350
		max2x,
		// Token: 0x04000D17 RID: 3351
		max4x
	}

	// Token: 0x0200021C RID: 540
	public enum EBG_PLATFORM_OVERRIDE
	{
		// Token: 0x04000D19 RID: 3353
		base1x = 10004,
		// Token: 0x04000D1A RID: 3354
		base2x,
		// Token: 0x04000D1B RID: 3355
		low1x,
		// Token: 0x04000D1C RID: 3356
		low2x,
		// Token: 0x04000D1D RID: 3357
		low4x,
		// Token: 0x04000D1E RID: 3358
		med1x,
		// Token: 0x04000D1F RID: 3359
		med2x,
		// Token: 0x04000D20 RID: 3360
		med4x,
		// Token: 0x04000D21 RID: 3361
		medhigh1x,
		// Token: 0x04000D22 RID: 3362
		medhigh2x,
		// Token: 0x04000D23 RID: 3363
		medhigh4x,
		// Token: 0x04000D24 RID: 3364
		high1x,
		// Token: 0x04000D25 RID: 3365
		high2x,
		// Token: 0x04000D26 RID: 3366
		high4x,
		// Token: 0x04000D27 RID: 3367
		higher1x,
		// Token: 0x04000D28 RID: 3368
		higher2x,
		// Token: 0x04000D29 RID: 3369
		higher4x,
		// Token: 0x04000D2A RID: 3370
		max1x,
		// Token: 0x04000D2B RID: 3371
		max2x,
		// Token: 0x04000D2C RID: 3372
		max4x,
		// Token: 0x04000D2D RID: 3373
		NoOverride
	}

	// Token: 0x0200021D RID: 541
	public enum EBG_ENV
	{
		// Token: 0x04000D2F RID: 3375
		GARAGE,
		// Token: 0x04000D30 RID: 3376
		CITY,
		// Token: 0x04000D31 RID: 3377
		TUNNEL,
		// Token: 0x04000D32 RID: 3378
		WAREHOUSE,
		// Token: 0x04000D33 RID: 3379
		RUNWAY,
		// Token: 0x04000D34 RID: 3380
		COUNT
	}

	// Token: 0x0200021E RID: 542
	public enum EBG_LOD
	{
		// Token: 0x04000D36 RID: 3382
		_100 = 100,
		// Token: 0x04000D37 RID: 3383
		_200 = 200,
		// Token: 0x04000D38 RID: 3384
		_300 = 300,
		// Token: 0x04000D39 RID: 3385
		_400 = 400,
		// Token: 0x04000D3A RID: 3386
		_500 = 500,
		// Token: 0x04000D3B RID: 3387
		_600 = 600,
		// Token: 0x04000D3C RID: 3388
		_700 = 700
	}

	// Token: 0x0200021F RID: 543
	public enum EBG_MSAA
	{
		// Token: 0x04000D3E RID: 3390
		x1 = 1,
		// Token: 0x04000D3F RID: 3391
		x2,
		// Token: 0x04000D40 RID: 3392
		x4 = 4
	}
}
