using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200018C RID: 396
public class CarController : MonoBehaviour
{
	// Token: 0x0600087A RID: 2170 RVA: 0x000328A0 File Offset: 0x00030AA0
	private void Start()
	{
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this._soundRadiusRange = Tuning.Instance.SoundMaxRadius - Tuning.Instance.SoundMinRadius;
		this._engineSoundVolRange = ((!this._isAI) ? (Tuning.Instance.MaxPlayerEngineSoundModulation - Tuning.Instance.MinPlayerEngineSoundModulation) : (Tuning.Instance.MaxAiEngineSoundModulation - Tuning.Instance.MinAiEngineSoundModulation)) * AudioControl.SFXLevel;
		this._sfxVolRange = (Tuning.Instance.MaxCarSFXVolume - Tuning.Instance.MinCarSFXVolume) * AudioControl.SFXLevel;
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this.InitializeCarReflection();
		this.InitializeWheels();
		this.InitializeSmoke();
		this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00032994 File Offset: 0x00030B94
	private void InitializeSmoke()
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Model");
		if (objectExactMatch == null)
		{
			return;
		}
		Transform transform = objectExactMatch.transform;
		GameObject gameObject = new GameObject("Smoke_RR");
		gameObject.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RR").transform.position;
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0f, gameObject.transform.position.z);
		gameObject.transform.parent = transform;
		GameObject gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject2.transform.parent = gameObject.transform;
		gameObject2.transform.localPosition = Vector3.zero;
		GameObject gameObject3 = new GameObject("Start_Smoke_RR");
		gameObject3.transform.position = gameObject.transform.position;
		gameObject3.transform.parent = transform;
		GameObject gameObject4 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject4.transform.parent = gameObject3.transform;
		gameObject4.transform.localPosition = Vector3.zero;
		gameObject4.transform.rotation = base.gameObject.transform.root.rotation;
		GameObject gameObject5 = new GameObject("Smoke_RL");
		gameObject5.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RL").transform.position;
		gameObject5.transform.position = new Vector3(gameObject5.transform.position.x, 0f, gameObject5.transform.position.z);
		gameObject5.transform.parent = transform;
		GameObject gameObject6 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject6.transform.parent = gameObject5.transform;
		gameObject6.transform.localPosition = Vector3.zero;
		GameObject gameObject7 = new GameObject("Start_Smoke_RL");
		gameObject7.transform.position = gameObject5.transform.position;
		gameObject7.transform.parent = transform;
		GameObject gameObject8 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject8.transform.parent = gameObject7.transform;
		gameObject8.transform.localPosition = Vector3.zero;
		gameObject8.transform.rotation = base.gameObject.transform.root.rotation;
		foreach (ParticleSystem particleSystem in gameObject5.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem);
		}
		foreach (ParticleSystem particleSystem2 in gameObject.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem2);
		}
		foreach (ParticleSystem particleSystem3 in gameObject7.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem3);
		}
		foreach (ParticleSystem particleSystem4 in gameObject3.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem4);
		}
		foreach (ParticleSystem particleSystem5 in this._rearWheelStartSmokeParticles)
		{
			particleSystem5.enableEmission = false;
		}
		foreach (ParticleSystem particleSystem6 in this._rearWheelSmokeParticles)
		{
			particleSystem6.enableEmission = false;
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x0600087C RID: 2172 RVA: 0x00032E08 File Offset: 0x00031008
	// (set) Token: 0x0600087D RID: 2173 RVA: 0x00032E10 File Offset: 0x00031010
	public CarController.WHEEL_BLUR_STATE WheelBlurState
	{
		get
		{
			return this._wheelBlurState;
		}
		set
		{
			this._wheelBlurState = value;
			this.UpdateWheels();
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x0600087E RID: 2174 RVA: 0x00032E20 File Offset: 0x00031020
	public float TurnCompletionPercentage
	{
		get
		{
			return Mathf.Clamp(Mathf.Abs(this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / Mathf.Abs(this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle), 0.01f, 1f);
		}
	}

	// Token: 0x17000135 RID: 309
	// (set) Token: 0x0600087F RID: 2175 RVA: 0x00032E78 File Offset: 0x00031078
	public bool ForceSmokeOn
	{
		set
		{
			this._forceSmokeOn = value;
		}
	}

	// Token: 0x17000136 RID: 310
	// (set) Token: 0x06000880 RID: 2176 RVA: 0x00032E84 File Offset: 0x00031084
	public bool ForceStartSmokeOn
	{
		set
		{
			this._forceStartSmokeOn = value;
		}
	}

	// Token: 0x17000137 RID: 311
	// (set) Token: 0x06000881 RID: 2177 RVA: 0x00032E90 File Offset: 0x00031090
	public bool ForceTireSkidOn
	{
		set
		{
			this._forceTireSkidOn = value;
		}
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x00032E9C File Offset: 0x0003109C
	private void InitializeCarReflection()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			foreach (Material material in renderer.materials)
			{
				if (material.HasProperty("_SpeedZ"))
				{
					this._reflectionsToUpdate.Add(material);
				}
			}
		}
		this._updateReflections = true;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00032F1C File Offset: 0x0003111C
	private void InitializeWheels()
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects, CarDB.PART_CATEGORY.RIM_REAR, base.gameObject);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				this._wheelRenderers.Add(meshRenderer);
			}
		}
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects2, CarDB.PART_CATEGORY.RIM_BLUR_REAR, base.gameObject);
		foreach (GameObject gameObject2 in bodyPartObjects2)
		{
			MeshRenderer[] componentsInChildren2 = gameObject2.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in componentsInChildren2)
			{
				this._wheelBlurRenderers.Add(meshRenderer2);
				meshRenderer2.enabled = false;
			}
		}
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.TIRE_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects3, CarDB.PART_CATEGORY.TIRE_REAR, base.gameObject);
		foreach (GameObject gameObject3 in bodyPartObjects3)
		{
			Animation[] componentsInChildren3 = gameObject3.GetComponentsInChildren<Animation>();
			foreach (Animation animation in componentsInChildren3)
			{
				this._tireAnimations.Add(animation);
			}
		}
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0003311C File Offset: 0x0003131C
	private void FixedUpdate()
	{
		if (!this._carEngine.EngineOn)
		{
			this.UpdateWheels();
			return;
		}
		this.UpdateAudio();
		this.UpdateSmoke();
		this.UpdateStartSmoke();
		this.UpdateDistanceTravelled();
		this.UpdateWheels();
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00033160 File Offset: 0x00031360
	private void Update()
	{
		if (this._updateReflections)
		{
			this.UpdateReflections();
		}
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00033174 File Offset: 0x00031374
	private void UpdateDistanceTravelled()
	{
		if (this._carEngine.EngineOn)
		{
			this.DistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x000331B0 File Offset: 0x000313B0
	private void UpdateReflections()
	{
		if (this._carEngine.EngineOn)
		{
			this.ReflectionDistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
		foreach (Material material in this._reflectionsToUpdate)
		{
			if (material)
			{
				material.SetFloat("_SpeedZ", this.ReflectionDistanceTravelled * 0.5f);
			}
		}
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00033260 File Offset: 0x00031460
	private void UpdateWheels()
	{
		if (!this._carEngine.EngineOn)
		{
			foreach (Renderer renderer in this._wheelBlurRenderers)
			{
				if (renderer && renderer.animation && renderer.animation.isPlaying)
				{
					renderer.animation.Stop();
				}
			}
			foreach (Animation animation in this._tireAnimations)
			{
				if (animation.isPlaying)
				{
					animation.Stop();
				}
			}
			this._wheelsBlurred = false;
			return;
		}
		if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_ON || (this._carEngine.Speed > Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = true;
			this._carEngine.RotateWheels = false;
		}
		else if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_OFF || (this._carEngine.Speed <= Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (!this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = false;
			this._carEngine.RotateWheels = true;
		}
		foreach (Renderer renderer2 in this._wheelRenderers)
		{
			if (renderer2 != null)
			{
				renderer2.enabled = !this._wheelsBlurred;
			}
		}
		foreach (Renderer renderer3 in this._wheelBlurRenderers)
		{
			if (renderer3 != null)
			{
				renderer3.enabled = this._wheelsBlurred;
				if (this._wheelsBlurred)
				{
					if (renderer3.animation != null && !renderer3.animation.isPlaying)
					{
						renderer3.animation.Play();
					}
				}
				else if (renderer3.animation != null && renderer3.animation.isPlaying)
				{
					renderer3.animation.Stop();
				}
			}
		}
		foreach (Animation animation2 in this._tireAnimations)
		{
			if (this._wheelsBlurred)
			{
				if (!animation2.isPlaying)
				{
					animation2.Play();
				}
			}
			else if (animation2.isPlaying)
			{
				animation2.Stop();
			}
		}
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x000335E4 File Offset: 0x000317E4
	private void UpdateSmoke()
	{
		if (!this._smokeOn)
		{
			if (this._forceSmokeOn || this._carEngine.TiresSkidding || this._carEngine.EBraking)
			{
				foreach (ParticleSystem particleSystem in this._rearWheelSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._smokeOn = true;
			}
		}
		else if (!this._forceSmokeOn || (!this._carEngine.TiresSkidding && !this._carEngine.EBraking))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._smokeOn = false;
		}
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00033714 File Offset: 0x00031914
	private void UpdateStartSmoke()
	{
		if (!this._startSmokeOn)
		{
			if (this._forceStartSmokeOn || (this._carEngine.Speed == 0f && this._carEngine.TiresSkidding))
			{
				foreach (ParticleSystem particleSystem in this._rearWheelStartSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._startSmokeOn = true;
			}
		}
		else if (!this._forceStartSmokeOn || (this._carEngine.Speed == 0f && !this._carEngine.TiresSkidding))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelStartSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._startSmokeOn = false;
		}
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00033850 File Offset: 0x00031A50
	private void UpdateAudio()
	{
		if (this._directorCameraGameObj == null)
		{
			this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
		}
		if (this._directorCameraGameObj == null)
		{
			this._carEngine.DistanceModulateEngineVolume = this._audioMod;
			return;
		}
		float num = 1f - (Mathf.Clamp(Vector3.Distance(base.transform.position, this._directorCameraGameObj.transform.position), Tuning.Instance.SoundMinRadius, Tuning.Instance.SoundMaxRadius) - Tuning.Instance.SoundMinRadius) / this._soundRadiusRange;
		if (this._isAI)
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinAiEngineSoundModulation;
		}
		else
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinPlayerEngineSoundModulation;
		}
		this._carEngine.DistanceModulateEngineVolume = this._audioMod;
		if (!this._isAI || !RenderQualitySettings.IsSlowDevice())
		{
			float num2 = num * this._sfxVolRange + Tuning.Instance.MinCarSFXVolume;
			this._carEngine.DistanceModulateSFXVolume = num2;
			if (this._carEngine.TiresSkidding || this._carEngine.EBraking || this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, true, num2);
			}
			else if (!this._carEngine.TiresSkidding && !this._carEngine.EBraking && !this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, false, num2);
			}
			if (!this._carEngine.Braking || (this._carEngine.Braking && this._carEngine.Speed < 10f))
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, false, num2);
			}
			else if (this._carEngine.Braking)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, true, num2);
			}
		}
	}

	// Token: 0x04000828 RID: 2088
	private CarEngine _carEngine;

	// Token: 0x04000829 RID: 2089
	private List<Material> _reflectionsToUpdate = new List<Material>();

	// Token: 0x0400082A RID: 2090
	private bool _updateReflections;

	// Token: 0x0400082B RID: 2091
	public float DistanceTravelled;

	// Token: 0x0400082C RID: 2092
	private float ReflectionDistanceTravelled;

	// Token: 0x0400082D RID: 2093
	private List<Renderer> _wheelRenderers = new List<Renderer>();

	// Token: 0x0400082E RID: 2094
	private List<Renderer> _wheelBlurRenderers = new List<Renderer>();

	// Token: 0x0400082F RID: 2095
	private List<Animation> _tireAnimations = new List<Animation>();

	// Token: 0x04000830 RID: 2096
	private bool _wheelsBlurred;

	// Token: 0x04000831 RID: 2097
	private List<ParticleSystem> _rearWheelSmokeParticles = new List<ParticleSystem>();

	// Token: 0x04000832 RID: 2098
	private List<ParticleSystem> _rearWheelStartSmokeParticles = new List<ParticleSystem>();

	// Token: 0x04000833 RID: 2099
	private bool _smokeOn;

	// Token: 0x04000834 RID: 2100
	private bool _forceSmokeOn;

	// Token: 0x04000835 RID: 2101
	private bool _forceTireSkidOn;

	// Token: 0x04000836 RID: 2102
	private bool _startSmokeOn;

	// Token: 0x04000837 RID: 2103
	private bool _forceStartSmokeOn;

	// Token: 0x04000838 RID: 2104
	private CarController.WHEEL_BLUR_STATE _wheelBlurState;

	// Token: 0x04000839 RID: 2105
	private float _audioMod = 1f;

	// Token: 0x0400083A RID: 2106
	private bool _isAI;

	// Token: 0x0400083B RID: 2107
	private float _soundRadiusRange;

	// Token: 0x0400083C RID: 2108
	private float _engineSoundVolRange;

	// Token: 0x0400083D RID: 2109
	private float _sfxVolRange;

	// Token: 0x0400083E RID: 2110
	private GameObject _directorCameraGameObj;

	// Token: 0x0200018D RID: 397
	public enum WHEEL_BLUR_STATE
	{
		// Token: 0x04000840 RID: 2112
		NONE,
		// Token: 0x04000841 RID: 2113
		FORCE_ON,
		// Token: 0x04000842 RID: 2114
		FORCE_OFF
	}
}
