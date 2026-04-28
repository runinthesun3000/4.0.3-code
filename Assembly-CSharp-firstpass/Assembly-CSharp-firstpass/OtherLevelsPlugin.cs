using System;
using EB;
using UnityEngine;

// Token: 0x02000288 RID: 648
public class OtherLevelsPlugin : MonoBehaviour
{
	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06001340 RID: 4928 RVA: 0x0005B1F8 File Offset: 0x000593F8
	// (set) Token: 0x06001341 RID: 4929 RVA: 0x0005B200 File Offset: 0x00059400
	public static OtherLevelsPlugin Instance { get; private set; }

	// Token: 0x170002E0 RID: 736
	// (set) Token: 0x06001342 RID: 4930 RVA: 0x0005B208 File Offset: 0x00059408
	public string naid
	{
		set
		{
			string naid = this._naid;
			if (!string.IsNullOrEmpty(value))
			{
				this._naid = value;
				global::EB.Debug.Log("setting naid to " + this._naid, new object[0]);
				if (!string.IsNullOrEmpty(this._naid) && !this._naid.Equals(naid))
				{
					this.UnregisterDevice();
				}
			}
		}
	}

	// Token: 0x170002E1 RID: 737
	// (set) Token: 0x06001343 RID: 4931 RVA: 0x0005B270 File Offset: 0x00059470
	public string deviceToken
	{
		set
		{
			this._deviceToken = value;
			global::EB.Debug.Log("_deviceToken set to " + this._deviceToken, new object[0]);
		}
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x0005B2A0 File Offset: 0x000594A0
	private void Awake()
	{
		OtherLevelsPlugin.Instance = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x0005B2B4 File Offset: 0x000594B4
	public void InitSettings(string gameId, string channel, string auth)
	{
		global::EB.Debug.Log(string.Concat(new string[] { "OtherLevel InitSettings: gameId = ", gameId, " channel = ", channel, " auth = ", auth }), new object[0]);
		this._gameId = gameId;
		this._channel = channel;
		this._auth = auth;
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x0005B310 File Offset: 0x00059510
	private void Update()
	{
		if (!this._initialized && OtherLevelsPlugin.enabledInTuning && !string.IsNullOrEmpty(this._channel) && !string.IsNullOrEmpty(this._auth) && !string.IsNullOrEmpty(this._naid) && !string.IsNullOrEmpty(this._deviceToken))
		{
			this._puid = this._naid + "-" + this._gameId;
			global::EB.Debug.Log(string.Concat(new string[] { "Registering device with OtherLevels with deviceToken ", this._deviceToken, ", puid ", this._puid, ", channel ", this._channel, ", auth ", this._auth }), new object[0]);
			OtherLevelsSDK.RegisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			global::EB.Debug.Log("Linking device with OtherLevels", new object[0]);
			OtherLevelsSDK.LinkDeviceWithTrackingId(this._puid);
			global::EB.Debug.Log("OtherLevels done", new object[0]);
			this._initialized = true;
		}
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0005B438 File Offset: 0x00059638
	private void UnregisterDevice()
	{
		if (this._initialized && OtherLevelsPlugin.enabledInTuning)
		{
			global::EB.Debug.Log("Unregistering device with OtherLevels with puid " + this._puid, new object[0]);
			OtherLevelsSDK.UnlinkDeviceWithTrackingId(this._puid);
			OtherLevelsSDK.UnregisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			this._initialized = false;
			this._puid = string.Empty;
		}
	}

	// Token: 0x04000C5D RID: 3165
	private string _naid;

	// Token: 0x04000C5E RID: 3166
	private string _deviceToken;

	// Token: 0x04000C5F RID: 3167
	private string _gameId = string.Empty;

	// Token: 0x04000C60 RID: 3168
	private string _channel = string.Empty;

	// Token: 0x04000C61 RID: 3169
	private string _auth = string.Empty;

	// Token: 0x04000C62 RID: 3170
	private bool _initialized;

	// Token: 0x04000C63 RID: 3171
	public static bool enabledInTuning;

	// Token: 0x04000C64 RID: 3172
	private string _puid = string.Empty;
}
