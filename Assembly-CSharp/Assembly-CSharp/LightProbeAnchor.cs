using System;
using EB;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class LightProbeAnchor : MonoBehaviour
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600052D RID: 1325 RVA: 0x00020FA4 File Offset: 0x0001F1A4
	public static LightProbeAnchor Instance
	{
		get
		{
			return LightProbeAnchor._instance;
		}
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x00020FAC File Offset: 0x0001F1AC
	private void Awake()
	{
		LightProbeAnchor._instance = this;
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x00020FB4 File Offset: 0x0001F1B4
	private void Update()
	{
		if (this._car == null)
		{
			this._car = GameObject.Find((!this.isAICar) ? "LOCATOR_PLAYER" : "LOCATOR_AI");
		}
		if (this._carController == null)
		{
			this._carController = this._car.GetComponentInChildren<CarController>();
		}
		if (this._car != null && this._carController != null)
		{
			float distanceTravelled = this._carController.DistanceTravelled;
			this.timer = distanceTravelled % this.distanceBetweenLights / this.distanceBetweenLights;
			this.timer = Mathf.Abs(this.timer - 0.5f) * 2f;
			base.transform.position = Vector3.Lerp(this.startPosition, this.endPosition, this.timer);
			this.UpdateLightProbes(this._car);
		}
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x000210A8 File Offset: 0x0001F2A8
	public void UpdateLightProbes(GameObject car)
	{
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.lightProbeAnchor = base.transform;
		}
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x000210E4 File Offset: 0x0001F2E4
	public void AssignLightProbes(GameObject car, CarDB.ENVIRONMENT_TYPE env)
	{
		LightProbes lightProbes;
		switch (env)
		{
		case CarDB.ENVIRONMENT_TYPE.CITY:
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			if (raceDB.sceneName.Contains("tunnel"))
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Tunnel");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.TUNNEL, false);
			}
			else
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_City");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.CITY, false);
			}
			break;
		}
		case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Warehouse");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.WAREHOUSE, false);
			break;
		case CarDB.ENVIRONMENT_TYPE.AIRPORT:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Runway");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.RUNWAY, false);
			break;
		default:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Garage");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.GARAGE, false);
			break;
		}
		if (lightProbes != null)
		{
			LightmapSettings.lightProbes = lightProbes;
		}
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.useLightProbes = true;
		}
	}

	// Token: 0x040004C6 RID: 1222
	public Vector3 startPosition;

	// Token: 0x040004C7 RID: 1223
	public Vector3 endPosition;

	// Token: 0x040004C8 RID: 1224
	public float distanceBetweenLights = 50f;

	// Token: 0x040004C9 RID: 1225
	public float timer = 1f;

	// Token: 0x040004CA RID: 1226
	public bool isAICar;

	// Token: 0x040004CB RID: 1227
	private Vector3 _carStart = Vector3.zero;

	// Token: 0x040004CC RID: 1228
	private GameObject _car;

	// Token: 0x040004CD RID: 1229
	private CarController _carController;

	// Token: 0x040004CE RID: 1230
	private static LightProbeAnchor _instance;
}
