using System;
using EB;
using UnityEngine;

// Token: 0x02000220 RID: 544
[ExecuteInEditMode]
public class ShaderGlobals : MonoBehaviour
{
	// Token: 0x06000E02 RID: 3586 RVA: 0x000530DC File Offset: 0x000512DC
	private void UpdateCameras()
	{
		if (!this.DCCamera)
		{
			GameObject gameObject = GameObject.Find("DC");
			if (gameObject && gameObject.camera != null)
			{
				this.DCCamera = gameObject.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeist)
		{
			GameObject gameObject2 = GameObject.Find("PlayerCarScreenShotCamHeist");
			if (gameObject2 && gameObject2.camera != null)
			{
				this.PlayerCarScreenShotCamHeist = gameObject2.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeistShare)
		{
			GameObject gameObject3 = GameObject.Find("PlayerCarScreenShotCamHeistShare");
			if (gameObject3 && gameObject3.camera != null)
			{
				this.PlayerCarScreenShotCamHeistShare = gameObject3.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamShare)
		{
			GameObject gameObject4 = GameObject.Find("PlayerCarScreenShotCamShare");
			if (gameObject4 && gameObject4.camera != null)
			{
				this.PlayerCarScreenShotCamShare = gameObject4.camera;
			}
		}
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x000531F8 File Offset: 0x000513F8
	private void UpdateSkybox(Camera cam)
	{
		if (cam == null)
		{
			return;
		}
		Skybox component = cam.GetComponent<Skybox>();
		if (component == null)
		{
			return;
		}
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skybox != null)
		{
			component.material = this.skybox;
		}
		else
		{
			component.material = null;
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0005325C File Offset: 0x0005145C
	private void UpdateSkyboxes()
	{
		this.UpdateSkybox(this.DCCamera);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeist);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeistShare);
		this.UpdateSkybox(this.PlayerCarScreenShotCamShare);
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0005329C File Offset: 0x0005149C
	public void Apply()
	{
		Shader.SetGlobalColor("_FogColor", this.FogColor);
		Vector4 vector;
		vector.x = this.FogDistStart;
		vector.y = 1f / (this.FogDistEnd - this.FogDistStart);
		vector.z = this.FogHeightEnd;
		vector.w = 1f / (this.FogHeightEnd - this.FogHeightStart);
		Shader.SetGlobalVector("_FogParams", vector);
		Shader.SetGlobalColor("_PropAmbient", this.PropAmbient);
		Shader.SetGlobalColor("_PropColor", this.PropColor);
		this.PropLightPosition.Normalize();
		Shader.SetGlobalVector("_PropLightPosition", this.PropLightPosition);
		Vector4 vector2 = new Vector4(this.PlanarReflectionRoughnessX, this.PlanarReflectionRoughnessY, this.PlanarReflectionOffsetX, this.PlanarReflectionOffset);
		Shader.SetGlobalFloat("_PlanarReflectionRamp", this.PlanarReflectionRamp);
		Shader.SetGlobalVector("_PlanarReflectionRoughnessOffset", vector2);
		Shader.SetGlobalColor("_PlanarReflectionColor", this.PlanarReflectionColorRGBPuddleA);
		PlanarReflectionManager.Instance.SetBackgroundColor(this.PlanarReflectionCameraClearColor);
		if (SnowManager.Instance.IsSnowing())
		{
			Shader.SetGlobalVector("_SnowLightmapBoost", this.SnowLightmapBoost);
			Shader.SetGlobalFloat("_SnowAccumlationCar", this.SnowAccumulationCar);
			Shader.SetGlobalFloat("_SnowAccumlationWorld", this.SnowAccumulationWorld);
		}
		this.UpdateCameras();
		if (this.DCCamera != null)
		{
			this.DCCamera.clearFlags = this.cameraClearFlags;
			this.DCCamera.backgroundColor = this.cameraClearColor;
		}
		this.UpdateSkyboxes();
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x00053430 File Offset: 0x00051630
	public void DidLoad()
	{
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skyboxMaterialName != string.Empty)
		{
			this.skybox = Assets.Load<Material>("Bundles/environments/Skyboxes/" + this.skyboxMaterialName);
		}
		else
		{
			this.skybox = null;
		}
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x00053488 File Offset: 0x00051688
	public void WillUnload()
	{
		if (this.skybox != null)
		{
			Assets.Unload(this.skybox);
			this.skybox = null;
			this.UpdateSkyboxes();
		}
	}

	// Token: 0x04000D41 RID: 3393
	public Color FogColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000D42 RID: 3394
	public float FogDistStart = 5f;

	// Token: 0x04000D43 RID: 3395
	public float FogDistEnd = 50f;

	// Token: 0x04000D44 RID: 3396
	public float FogHeightStart = -1f;

	// Token: 0x04000D45 RID: 3397
	public float FogHeightEnd = 20f;

	// Token: 0x04000D46 RID: 3398
	public Color PropAmbient = new Color(0f, 0f, 0f, 1f);

	// Token: 0x04000D47 RID: 3399
	public Color PropColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000D48 RID: 3400
	public Vector3 PropLightPosition = new Vector3(1f, 1f, 1f);

	// Token: 0x04000D49 RID: 3401
	public Color PlanarReflectionCameraClearColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000D4A RID: 3402
	public float PlanarReflectionRamp = 3f;

	// Token: 0x04000D4B RID: 3403
	public Color PlanarReflectionColorRGBPuddleA = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000D4C RID: 3404
	public float PlanarReflectionRoughnessX;

	// Token: 0x04000D4D RID: 3405
	public float PlanarReflectionRoughnessY = 0.2f;

	// Token: 0x04000D4E RID: 3406
	public float PlanarReflectionOffsetX;

	// Token: 0x04000D4F RID: 3407
	public float PlanarReflectionOffset = -0.1f;

	// Token: 0x04000D50 RID: 3408
	public Color SnowLightmapBoost = new Color(0.35f, 0.35f, 0.35f, 1f);

	// Token: 0x04000D51 RID: 3409
	public float SnowAccumulationWorld = 0.8f;

	// Token: 0x04000D52 RID: 3410
	public float SnowAccumulationCar = 0.8f;

	// Token: 0x04000D53 RID: 3411
	public CameraClearFlags cameraClearFlags = CameraClearFlags.Skybox;

	// Token: 0x04000D54 RID: 3412
	public Color cameraClearColor = Color.black;

	// Token: 0x04000D55 RID: 3413
	public string skyboxMaterialName = string.Empty;

	// Token: 0x04000D56 RID: 3414
	private Material skybox;

	// Token: 0x04000D57 RID: 3415
	private Camera DCCamera;

	// Token: 0x04000D58 RID: 3416
	private Camera PlayerCarScreenShotCamHeist;

	// Token: 0x04000D59 RID: 3417
	private Camera PlayerCarScreenShotCamHeistShare;

	// Token: 0x04000D5A RID: 3418
	private Camera PlayerCarScreenShotCamShare;
}
