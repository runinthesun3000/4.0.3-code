using System;
using EB;
using UnityEngine;

// Token: 0x02000221 RID: 545
public class SnowManager : MonoBehaviour
{
	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000534E4 File Offset: 0x000516E4
	// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000534D8 File Offset: 0x000516D8
	public bool DoHoliday
	{
		get
		{
			return this._doHoliday;
		}
		set
		{
			this._doHoliday = value;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06000E0C RID: 3596 RVA: 0x000534EC File Offset: 0x000516EC
	public static SnowManager Instance
	{
		get
		{
			if (SnowManager._this == null)
			{
				GameObject gameObject = new GameObject("SnowManager");
				SnowManager._this = gameObject.AddComponent<SnowManager>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return SnowManager._this;
		}
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0005352C File Offset: 0x0005172C
	public void Init()
	{
		this.holidayLightAnimator = Assets.Load<HolidayLightAnimator>("Holiday/HolidayLightsAnimations");
		this.holidayLayer = 1 << LayerMask.NameToLayer("holiday");
		if (this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.Init();
		}
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x0005357C File Offset: 0x0005177C
	public void SetDCCamera(GameObject go)
	{
		this.snowParticleSystem = go.GetComponentInChildren<ParticleSystem>();
		this.player = go.transform.parent.gameObject;
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = false;
		}
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x000535C8 File Offset: 0x000517C8
	public bool IsSnowing()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._200 && (instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.CITY || instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.RUNWAY);
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00053614 File Offset: 0x00051814
	public bool IsHolidayLights()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._100 && instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.GARAGE;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0005364C File Offset: 0x0005184C
	public void Update()
	{
		if (this.IsSnowing() && this.snowParticleSystem != null)
		{
			Vector3 position = this.player.transform.position;
			Vector3 vector = position - this.lastPosition;
			if (global::UnityEngine.Time.smoothDeltaTime > 0f)
			{
				float num = vector.magnitude / global::UnityEngine.Time.smoothDeltaTime;
				float num2 = Mathf.Min(num, 40f) / 40f;
				this.snowParticleSystem.startLifetime = Mathf.Lerp(2f, 1.3f, num2);
				this.snowParticleSystem.emissionRate = Mathf.Lerp(500f, 1500f, num2);
				this.snowParticleSystem.gravityModifier = Mathf.Lerp(0.1f, 0.2f, num2);
				this.snowParticleSystem.transform.position = position + vector.normalized * num + new Vector3(0f, 4f, 0f);
				this.lastPosition = position;
			}
		}
		if (this.IsHolidayLights() && this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.DoUpdate();
		}
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x00053780 File Offset: 0x00051980
	public RenderQualitySettings.EBG_LOD RemapLOD(RenderQualitySettings.EBG_LOD lod)
	{
		if (!this._doHoliday || !this.IsSnowing())
		{
			return lod;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._500)
		{
			return RenderQualitySettings.EBG_LOD._700;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._200)
		{
			return RenderQualitySettings.EBG_LOD._600;
		}
		return lod;
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x000537C0 File Offset: 0x000519C0
	public void SwitchEnvironment()
	{
		RenderQualitySettings.EBG_ENV ebg_ENV = RenderQualitySettings.Instance.CurrentEnvironment();
		if (ebg_ENV == RenderQualitySettings.EBG_ENV.RUNWAY)
		{
			Shader.EnableKeyword("INV_SNOW_REF_ALPHA");
			Shader.DisableKeyword("SNOW_REF_ALPHA");
		}
		else
		{
			Shader.EnableKeyword("SNOW_REF_ALPHA");
			Shader.DisableKeyword("INV_SNOW_REF_ALPHA");
		}
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = this.IsSnowing();
			this.lastPosition = Vector3.zero;
			if (this.IsSnowing())
			{
				this.snowParticleSystem.Simulate(5f);
				this.snowParticleSystem.Play();
			}
		}
		Camera main = Camera.main;
		if (main != null)
		{
			if (this.IsHolidayLights())
			{
				if (main.cullingMask != 0)
				{
					main.cullingMask |= this.holidayLayer;
				}
			}
			else if (ebg_ENV == RenderQualitySettings.EBG_ENV.GARAGE)
			{
				main.cullingMask &= ~this.holidayLayer;
			}
		}
	}

	// Token: 0x04000D5B RID: 3419
	private static SnowManager _this;

	// Token: 0x04000D5C RID: 3420
	private bool _doHoliday;

	// Token: 0x04000D5D RID: 3421
	private GameObject player;

	// Token: 0x04000D5E RID: 3422
	private ParticleSystem snowParticleSystem;

	// Token: 0x04000D5F RID: 3423
	private HolidayLightAnimator holidayLightAnimator;

	// Token: 0x04000D60 RID: 3424
	private int holidayLayer;

	// Token: 0x04000D61 RID: 3425
	private Vector3 lastPosition = Vector3.zero;
}
