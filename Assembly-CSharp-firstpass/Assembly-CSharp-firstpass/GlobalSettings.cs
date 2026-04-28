using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class GlobalSettings : MonoBehaviour
{
	// Token: 0x06000210 RID: 528 RVA: 0x0000BB68 File Offset: 0x00009D68
	public static void SetUpGlobalGameSettingsGameObject()
	{
		if (null == GlobalSettings.s_GlobalSettingsGameObject)
		{
			GlobalSettings.s_GlobalSettingsGameObject = new GameObject("GlobalSettings");
			GlobalSettings.s_GlobalSettingsGameObject.AddComponent<Persistent>();
			GlobalSettings globalSettings = GlobalSettings.s_GlobalSettingsGameObject.AddComponent<GlobalSettings>();
			globalSettings.RegisterMessageHandlers();
			globalSettings.m_InitialScreenWidth = Screen.width;
			globalSettings.m_InitialScreenHeight = Screen.height;
			globalSettings.CachePlayerPrefs();
			globalSettings.SetFullScreen(globalSettings.GetCachedPlayerPref("IsFullScreen"));
			globalSettings.MuteAudio(globalSettings.GetCachedPlayerPref("IsAudioMuted"));
			globalSettings.MuteMusic(globalSettings.GetCachedPlayerPref("IsMusicMuted"));
		}
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000BC00 File Offset: 0x00009E00
	public static GameObject GetGlobalSettingsGameObject()
	{
		if (null == GlobalSettings.s_GlobalSettingsGameObject)
		{
			GlobalSettings.SetUpGlobalGameSettingsGameObject();
		}
		return GlobalSettings.s_GlobalSettingsGameObject;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000BC1C File Offset: 0x00009E1C
	public void Awake()
	{
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000BC20 File Offset: 0x00009E20
	public void OnDestroy()
	{
		this.UnregisterMessageHandlers();
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000BC28 File Offset: 0x00009E28
	private void RegisterMessageHandlers()
	{
		if (!this.m_AreMessageHandlersRegistered)
		{
			Messenger.AddListener(base.gameObject, "ToggleIsFullScreen", new Callback(this.OnToggleIsFullScreen));
			Messenger<bool>.AddListener(base.gameObject, "GetIsFullScreen", new Callback<bool>(this.OnGetIsFullScreen));
			Messenger<bool>.AddListener(base.gameObject, "SetIsFullScreen", new Callback<bool>(this.OnSetIsFullScreen));
			Messenger.AddListener(base.gameObject, "ToggleIsAudioMuted", new Callback(this.OnToggleIsAudioMuted));
			Messenger<bool>.AddListener(base.gameObject, "GetIsAudioMuted", new Callback<bool>(this.OnGetIsAudioMuted));
			Messenger.AddListener(base.gameObject, "ToggleIsMusicMuted", new Callback(this.OnToggleIsMusicMuted));
			Messenger<bool>.AddListener(base.gameObject, "GetIsMusicMuted", new Callback<bool>(this.OnGetIsMusicMuted));
			this.m_AreMessageHandlersRegistered = true;
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000BD0C File Offset: 0x00009F0C
	private void UnregisterMessageHandlers()
	{
		if (this.m_AreMessageHandlersRegistered)
		{
			Messenger.RemoveListener(base.gameObject, "ToggleIsFullScreen", new Callback(this.OnToggleIsFullScreen));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsFullScreen", new Callback<bool>(this.OnGetIsFullScreen));
			Messenger<bool>.RemoveListener(base.gameObject, "SetIsFullScreen", new Callback<bool>(this.OnSetIsFullScreen));
			Messenger.RemoveListener(base.gameObject, "ToggleIsAudioMuted", new Callback(this.OnToggleIsAudioMuted));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsAudioMuted", new Callback<bool>(this.OnGetIsAudioMuted));
			Messenger.RemoveListener(base.gameObject, "ToggleIsMusicMuted", new Callback(this.OnToggleIsMusicMuted));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsMusicMuted", new Callback<bool>(this.OnGetIsMusicMuted));
			this.m_AreMessageHandlersRegistered = false;
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000BDF0 File Offset: 0x00009FF0
	private void OnToggleIsFullScreen()
	{
		this.SetFullScreen(!this.GetCachedPlayerPref("IsFullScreen"));
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000BE08 File Offset: 0x0000A008
	private void OnGetIsFullScreen(ref bool IsFullScreen)
	{
		IsFullScreen = this.GetCachedPlayerPref("IsFullScreen");
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000BE18 File Offset: 0x0000A018
	private void OnSetIsFullScreen(ref bool DoIsFullScreen)
	{
		this.SetFullScreen(DoIsFullScreen);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000BE24 File Offset: 0x0000A024
	private void OnToggleIsAudioMuted()
	{
		this.MuteAudio(!this.GetCachedPlayerPref("IsAudioMuted"));
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000BE3C File Offset: 0x0000A03C
	private void OnGetIsAudioMuted(ref bool IsAudioMuted)
	{
		IsAudioMuted = this.GetCachedPlayerPref("IsAudioMuted");
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000BE4C File Offset: 0x0000A04C
	private void OnToggleIsMusicMuted()
	{
		this.MuteMusic(!this.GetCachedPlayerPref("IsMusicMuted"));
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000BE64 File Offset: 0x0000A064
	private void OnGetIsMusicMuted(ref bool IsMusicMuted)
	{
		IsMusicMuted = this.GetCachedPlayerPref("IsMusicMuted");
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000BE74 File Offset: 0x0000A074
	private void CachePlayerPrefs()
	{
		this.SetCachedPlayerPref("IsFullScreen", this.GetPlayerPref("IsFullScreen", false));
		this.SetCachedPlayerPref("IsAudioMuted", this.GetPlayerPref("IsAudioMuted", false));
		this.SetCachedPlayerPref("IsMusicMuted", this.GetPlayerPref("IsMusicMuted", false));
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
	private bool GetCachedPlayerPref(string Key)
	{
		return this.m_CachedPlayerPrefs[Key];
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000BED8 File Offset: 0x0000A0D8
	private void SetCachedPlayerPref(string Key, bool Value)
	{
		this.m_CachedPlayerPrefs[Key] = Value;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000BEE8 File Offset: 0x0000A0E8
	private bool GetPlayerPref(string Key, bool Default)
	{
		return PlayerPrefs.GetInt(Key, (!Default) ? 0 : 1) == 1;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000BF18 File Offset: 0x0000A118
	private void SetPlayerPref(string Key, bool Pref)
	{
		if (Pref != this.GetCachedPlayerPref(Key))
		{
			PlayerPrefs.SetInt(Key, (!Pref) ? 0 : 1);
			this.SetCachedPlayerPref(Key, Pref);
		}
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000BF50 File Offset: 0x0000A150
	private void SetFullScreen(bool DoFullScreen)
	{
		if (DoFullScreen != Screen.fullScreen)
		{
			int num;
			int num2;
			if (DoFullScreen)
			{
				num = Screen.resolutions[Screen.resolutions.Length - 1].width;
				num2 = Screen.resolutions[Screen.resolutions.Length - 1].height;
			}
			else
			{
				num = this.m_InitialScreenWidth;
				num2 = this.m_InitialScreenHeight;
			}
			Screen.SetResolution(num, num2, DoFullScreen);
		}
		this.SetPlayerPref("IsFullScreen", DoFullScreen);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000BFCC File Offset: 0x0000A1CC
	private void MuteAudio(bool DoMuteAudio)
	{
		if (DoMuteAudio)
		{
			AudioListener.volume = 0.0001f;
		}
		else
		{
			AudioListener.volume = 1f;
		}
		this.SetPlayerPref("IsAudioMuted", DoMuteAudio);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000BFFC File Offset: 0x0000A1FC
	private void MuteMusic(bool DoMuteMusic)
	{
		bool flag = true;
		Messenger<bool, bool>.BroadcastToAllListeners("MuteAudioJukebox", ref DoMuteMusic, ref flag);
		this.SetPlayerPref("IsMusicMuted", DoMuteMusic);
	}

	// Token: 0x04000184 RID: 388
	private const string s_GameObjectName = "GlobalSettings";

	// Token: 0x04000185 RID: 389
	private const string s_IsFullScreenPlayerPrefsKey = "IsFullScreen";

	// Token: 0x04000186 RID: 390
	private const string s_IsAudioMutedPlayerPrefsKey = "IsAudioMuted";

	// Token: 0x04000187 RID: 391
	private const string s_IsMusicMutedPlayerPrefsKey = "IsMusicMuted";

	// Token: 0x04000188 RID: 392
	private const bool s_DefaultIsFullScreenPlayerPref = false;

	// Token: 0x04000189 RID: 393
	private const bool s_DefaultIsAudioMutedPlayerPref = false;

	// Token: 0x0400018A RID: 394
	private const bool s_DefaultIsMusicMutedPlayerPref = false;

	// Token: 0x0400018B RID: 395
	private static GameObject s_GlobalSettingsGameObject;

	// Token: 0x0400018C RID: 396
	private bool m_AreMessageHandlersRegistered;

	// Token: 0x0400018D RID: 397
	private int m_InitialScreenWidth;

	// Token: 0x0400018E RID: 398
	private int m_InitialScreenHeight;

	// Token: 0x0400018F RID: 399
	private Dictionary<string, bool> m_CachedPlayerPrefs = new Dictionary<string, bool>();
}
