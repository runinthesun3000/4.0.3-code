using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001DB RID: 475
public class PhotoManager : MonoBehaviour
{
	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00046B08 File Offset: 0x00044D08
	// (set) Token: 0x06000BBF RID: 3007 RVA: 0x00046B10 File Offset: 0x00044D10
	public static PhotoManager Instance { get; private set; }

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00046B18 File Offset: 0x00044D18
	private void Awake()
	{
		PhotoManager.Instance = this;
		this._photos = new Dictionary<string, Texture2D>();
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x00046B2C File Offset: 0x00044D2C
	private void Start()
	{
		string text = "watermark/fb_watermark_logo_" + Misc.GetLocaleSuffix();
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x00046B64 File Offset: 0x00044D64
	private void OnTextureLoaded(Texture2D texture)
	{
		this._watermark = texture;
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x00046B70 File Offset: 0x00044D70
	public void StorePhoto(string key, Texture2D val)
	{
		this._photos[key] = val;
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x00046B80 File Offset: 0x00044D80
	public Texture2D GetPhoto(string key)
	{
		Texture2D texture2D = null;
		this._photos.TryGetValue(key, out texture2D);
		return texture2D;
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00046BA0 File Offset: 0x00044DA0
	public bool RemovePhoto(string key)
	{
		return this._photos.Remove(key);
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x00046BB0 File Offset: 0x00044DB0
	public void ClearPhotos()
	{
		this._photos.Clear();
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x00046BC0 File Offset: 0x00044DC0
	private void SetFlagGirlVisibility(bool show)
	{
		if (this._flaggirl == null)
		{
			this._flaggirl = GameObject.Find("flaggirl");
		}
		if (this._flaggirl != null)
		{
			this._flaggirl.SetActive(show);
		}
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x00046C0C File Offset: 0x00044E0C
	public void TakePlayerRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(false);
		}
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCam").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<PartitionCull>().EnableAllForAFrame();
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight);
			this.StorePhoto("player", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(true);
		}
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x00046D40 File Offset: 0x00044F40
	public void TakeAiRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		RaceManager.Instance.PlayerCarGameObject.SetActive(false);
		Camera camera = GameObject.Find("AICarScreenShotCam").camera;
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight);
			this.StorePhoto("ai", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		RaceManager.Instance.PlayerCarGameObject.SetActive(true);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x00046DC0 File Offset: 0x00044FC0
	public void TakeSharingPhoto()
	{
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamShare").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<PartitionCull>().EnableAllForAFrame();
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, 512, 384);
			base.StartCoroutine(this.GenerateCompositeImage(texture2D, delegate(Texture2D compositeTex)
			{
				this.StorePhoto("sharing", compositeTex);
			}));
		}
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x00046EB8 File Offset: 0x000450B8
	public IEnumerator GenerateCompositeImage(Texture2D sourceImage, global::EB.Action<Texture2D> callback)
	{
		yield return Assets.UnloadUnusedAssets();
		Texture2D outTex = sourceImage;
		global::UnityEngine.Object prefab = Assets.Load("Bundles/global/Branding/ScreenShotContainer");
		if (prefab != null)
		{
			GameObject container = global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity) as GameObject;
			Camera cam = container.GetComponentInChildren<Camera>();
			if (cam != null)
			{
				string overlayName = "WatermarkOverlay";
				global::UnityEngine.Object overlayPrefab = Assets.Load("Bundles/global/Branding/" + overlayName);
				if (overlayPrefab != null)
				{
					GameObject overlay = global::UnityEngine.Object.Instantiate(overlayPrefab, Vector3.zero, Quaternion.identity) as GameObject;
					GameObject panel = Util.GetObjectExactMatch(container, "Panel");
					overlay.transform.parent = panel.transform;
					overlay.transform.localPosition = Vector3.back * 5f;
					overlay.transform.localRotation = Quaternion.identity;
					overlay.transform.localScale = Vector3.one;
					UITexture overlayTex = Util.GetObjectExactMatch(overlay, "Texture").GetComponent<UITexture>();
					overlayTex.mainTexture = this._watermark;
					overlayTex.MakePixelPerfect();
					GameObject textureObj = Util.GetObjectExactMatch(container, "Texture");
					UITexture carTex = textureObj.GetComponent<UITexture>();
					if (carTex != null)
					{
						carTex.mainTexture = sourceImage;
						carTex.MakePixelPerfect();
					}
					yield return new WaitForEndOfFrame();
					RenderTexture rt = RenderTexture.GetTemporary(sourceImage.width, sourceImage.height, 32, RenderTextureFormat.ARGB32);
					cam.targetTexture = rt;
					cam.Render();
					cam.targetTexture = null;
					outTex = global::EB.TextureUtils.FromRenderTexture(rt, false, true);
					outTex.wrapMode = TextureWrapMode.Clamp;
					RenderTexture.ReleaseTemporary(rt);
					if (callback != null)
					{
						callback(outTex);
					}
				}
			}
			global::UnityEngine.Object.Destroy(container);
		}
		yield break;
	}

	// Token: 0x04000B3C RID: 2876
	public const string playerCar = "player";

	// Token: 0x04000B3D RID: 2877
	public const string aiCar = "ai";

	// Token: 0x04000B3E RID: 2878
	public const int MyCarsWidth = 300;

	// Token: 0x04000B3F RID: 2879
	public const int MyCarsHeight = 152;

	// Token: 0x04000B40 RID: 2880
	private Dictionary<string, Texture2D> _photos;

	// Token: 0x04000B41 RID: 2881
	private Texture2D _watermark;

	// Token: 0x04000B42 RID: 2882
	private GameObject _flaggirl;
}
