using System;
using EB;
using UnityEngine;

// Token: 0x020000A0 RID: 160
public class FPSHUD : MonoBehaviour
{
	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000515 RID: 1301 RVA: 0x000201FC File Offset: 0x0001E3FC
	// (set) Token: 0x06000516 RID: 1302 RVA: 0x00020204 File Offset: 0x0001E404
	public static FPSHUD Instance { get; private set; }

	// Token: 0x06000517 RID: 1303 RVA: 0x0002020C File Offset: 0x0001E40C
	private void Awake()
	{
		FPSHUD.Instance = this;
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00020214 File Offset: 0x0001E414
	private void Start()
	{
		this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
		this._frames = 0;
		base.useGUILayout = false;
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00020230 File Offset: 0x0001E430
	private void Init()
	{
		if (DebugSettings.FpsOn)
		{
			this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
			this._frames = 0;
			GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			if (@object != null)
			{
				string text = "Misc/fpsHUD";
				this.screen = Util.GetObjectExactMatch(@object, text);
				if (this.screen == null)
				{
					GameObject gameObject = Resources.Load(text) as GameObject;
					this.screen = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
					this.screen.transform.parent = @object.transform;
					this.screen.transform.localScale = Vector3.one;
					this.screen.transform.localPosition = Vector3.zero;
					this.screen.name = gameObject.name;
					global::UnityEngine.Object.DontDestroyOnLoad(this.screen);
				}
			}
		}
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00020318 File Offset: 0x0001E518
	private void Update()
	{
		this._frames++;
		float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
		if (realtimeSinceStartup > this._lastInterval + this._updateInterval)
		{
			this._fps = (float)this._frames / (realtimeSinceStartup - this._lastInterval);
			this._frames = 0;
			this._lastInterval = realtimeSinceStartup;
			if (this._captureAvgRaceFps)
			{
				this._avgRaceFps = (this._avgRaceFps * (float)this._totalCapturedRaceFps + this._fps) / (float)(++this._totalCapturedRaceFps);
			}
		}
		if (DebugSettings.FpsOn)
		{
			if (this.screen != null)
			{
				UIUtils.SetLabelContents(this.screen, this._fps.ToString("f2"));
			}
			else
			{
				this.Init();
			}
		}
		else if (this.screen != null)
		{
			global::UnityEngine.Object.Destroy(this.screen);
			this.screen = null;
		}
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x0600051B RID: 1307 RVA: 0x00020414 File Offset: 0x0001E614
	public float FPS
	{
		get
		{
			return this._fps;
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x0600051C RID: 1308 RVA: 0x0002041C File Offset: 0x0001E61C
	public float AverageRaceFPS
	{
		get
		{
			return this._avgRaceFps;
		}
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x00020424 File Offset: 0x0001E624
	public void ToggleCaptureAverageRaceFps(bool capture)
	{
		if (!this._captureAvgRaceFps && capture)
		{
			this._totalCapturedRaceFps = 0;
			this._avgRaceFps = 0f;
		}
		this._captureAvgRaceFps = capture;
	}

	// Token: 0x0400049E RID: 1182
	public float _updateInterval = 0.5f;

	// Token: 0x0400049F RID: 1183
	private float _lastInterval;

	// Token: 0x040004A0 RID: 1184
	private int _frames;

	// Token: 0x040004A1 RID: 1185
	private float _fps;

	// Token: 0x040004A2 RID: 1186
	private float _avgRaceFps;

	// Token: 0x040004A3 RID: 1187
	private bool _captureAvgRaceFps;

	// Token: 0x040004A4 RID: 1188
	private int _totalCapturedRaceFps;

	// Token: 0x040004A5 RID: 1189
	private GameObject screen;
}
