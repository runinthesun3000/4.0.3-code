using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class CarCreator : MonoBehaviour
{
	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06000299 RID: 665 RVA: 0x0000F588 File Offset: 0x0000D788
	// (set) Token: 0x0600029A RID: 666 RVA: 0x0000F590 File Offset: 0x0000D790
	public Texture2D DecalBodyTex { get; private set; }

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x0600029B RID: 667 RVA: 0x0000F59C File Offset: 0x0000D79C
	// (set) Token: 0x0600029C RID: 668 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
	public Texture2D DecalHoodTex { get; private set; }

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x0600029D RID: 669 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
	// (set) Token: 0x0600029E RID: 670 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
	public Texture2D VinylTex { get; private set; }

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x0600029F RID: 671 RVA: 0x0000F5C4 File Offset: 0x0000D7C4
	// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000F5CC File Offset: 0x0000D7CC
	public Texture2D SpoilerTex { get; private set; }

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
	// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000F5E0 File Offset: 0x0000D7E0
	public Texture2D Composite
	{
		get
		{
			return this._composite;
		}
		set
		{
			if (value != this._composite)
			{
				if (this._composite != null)
				{
					global::EB.Debug.Log("Destroying old composite texture", new object[0]);
					global::UnityEngine.Object.Destroy(this._composite);
				}
				this._composite = value;
			}
		}
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0000F634 File Offset: 0x0000D834
	public void Cleanup(CarDB.VISUAL_UPGRADE_CATEGORY cat)
	{
		if (this._loadedPrefabs.ContainsKey(cat))
		{
			Assets.Unload(this._loadedPrefabs[cat]);
		}
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x0000F65C File Offset: 0x0000D85C
	private void Awake()
	{
		this._alphaTexture = (Texture2D)Assets.Load("Misc/alpha");
		this._carModelAttributes = base.gameObject.GetComponent<CarModelAttributes>();
		this._loadedPrefabs = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, string>();
		this.DecalBodyTex = this._alphaTexture;
		this.DecalHoodTex = this._alphaTexture;
		this.VinylTex = this._alphaTexture;
		this.AssembleCar();
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
	private void OnDestroy()
	{
		this.Composite = null;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x0000F6D0 File Offset: 0x0000D8D0
	public Coroutine BuildVisualUpgrade(CarDB.Recipe recipe, CarDB.ENVIRONMENT_TYPE envType, bool isAI = false)
	{
		return this.BuildVisualUpgrade(recipe, base.gameObject, envType, isAI, false);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
	public Coroutine BuildVisualUpgrade(CarDB.Recipe recipe, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType, bool isAI = false, bool waitOneFrame = false)
	{
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			if (i != 9 && i != 10)
			{
				this.BuildVisualUpgrade((CarDB.VISUAL_UPGRADE_CATEGORY)i, recipe, carObj, envType);
			}
		}
		LightProbeAnchor.Instance.AssignLightProbes(carObj, envType);
		this.ReplaceHeadlight(carObj);
		this.StripCar(carObj);
		return TextureCompositeManager.Instance.CompositeTextures(carObj, isAI, waitOneFrame);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0000F768 File Offset: 0x0000D968
	private void ReplaceHeadlight(GameObject carObj)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(carObj, "Headlight");
		if (objectExactMatch && objectExactMatch.renderer && objectExactMatch.renderer.material)
		{
			objectExactMatch.renderer.material.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_GroundLight");
		}
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x0000F7CC File Offset: 0x0000D9CC
	private void StripCar(GameObject carObj)
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			if (RenderQualitySettings.Instance.CurrentEnvironment() != RenderQualitySettings.EBG_ENV.GARAGE)
			{
				this.StripRenderer(Util.GetObjectExactMatch(carObj, "Lensflare"));
			}
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "LicensePlate"));
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "Brakes"));
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "Headlight"));
		}
		Assets.FixupEditorMaterials(carObj);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x0000F83C File Offset: 0x0000DA3C
	private void StripRenderer(GameObject obj)
	{
		if (obj)
		{
			global::UnityEngine.Object.Destroy(obj.renderer);
			foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>())
			{
				global::UnityEngine.Object.Destroy(renderer);
			}
		}
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0000F884 File Offset: 0x0000DA84
	public void BuildVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, CarDB.Recipe recipe, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType)
	{
		int visualUpgradeHash = recipe.GetVisualUpgradeHash(visualUpgradeCategory);
		if (visualUpgradeHash == -1)
		{
			this.DisassembleVisualUpgrade(visualUpgradeCategory, carObj);
			return;
		}
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHash);
		if (visualUpgradeMetaData == null)
		{
			global::EB.Debug.LogWarning(string.Concat(new object[]
			{
				"vuMetaData could not be found for the visual upgrade category while assembling visual upgrade: ",
				visualUpgradeCategory.ToString(),
				" --- visualUpgradeHash: ",
				visualUpgradeHash
			}), new object[0]);
			int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeCategory);
			if (visualUpgradeHashFromString == -1)
			{
				this.DisassembleVisualUpgrade(visualUpgradeCategory, carObj);
				return;
			}
			visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString);
		}
		if (visualUpgradeMetaData != null)
		{
			this.AssembleVisualUpgrade(visualUpgradeMetaData, carObj, envType, recipe);
		}
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0000F930 File Offset: 0x0000DB30
	public void AssembleVisualUpgrade(CarDB.VisualUpgradeMetaData vuMetaData, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType, CarDB.Recipe recipe)
	{
		global::EB.Debug.Log(vuMetaData.visualUpgradePrefabPath, new object[0]);
		GameObject gameObject = Assets.Load<GameObject>(vuMetaData.visualUpgradePrefabPath);
		CarMaterial carMaterial = gameObject.GetComponent<CarMaterial>();
		CarTexture component = gameObject.GetComponent<CarTexture>();
		CarVuPartPrefab carVuPartPrefab = gameObject.GetComponent<CarVuPartPrefab>();
		List<GameObject> parts = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		MeshRenderer bodyMeshRenderer = parts[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component2 = parts[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component3 = parts[0].transform.GetChild(2).gameObject.GetComponent<MeshRenderer>();
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_FRONT, carObj);
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_REAR, carObj);
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_FRONT, carObj);
		List<GameObject> bodyPartObjects4 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_REAR, carObj);
		this._loadedPrefabs[vuMetaData.VisualUpgradeCategory] = vuMetaData.visualUpgradePrefabPath;
		if (component != null)
		{
			component.Load(SafeAction.Wrap<Texture2D>(this, delegate(Texture2D text)
			{
				switch (vuMetaData.VisualUpgradeCategory)
				{
				case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
					this.DecalBodyTex = text;
					break;
				case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
					this.DecalHoodTex = text;
					break;
				case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
					this.VinylTex = text;
					this.SpoilerTex = text;
					this.ChangeSpoilerMaterial(carObj, parts, bodyMeshRenderer.material);
					break;
				case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
				{
					List<GameObject> bodyPartObjects7 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.UNDERGLOW, carObj);
					for (int k = 0; k < bodyPartObjects7.Count; k++)
					{
						MeshRenderer component5 = bodyPartObjects7[k].gameObject.GetComponent<MeshRenderer>();
						component5.material.SetTexture("_MainTex", text);
					}
					break;
				}
				}
			}));
		}
		switch (vuMetaData.VisualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.BODY:
			switch (envType)
			{
			case CarDB.ENVIRONMENT_TYPE.GARAGE:
				bodyMeshRenderer.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_GARAGE)._defaultMaterial;
				component2.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_GARAGE)._defaultMaterial;
				break;
			case CarDB.ENVIRONMENT_TYPE.CITY:
			case CarDB.ENVIRONMENT_TYPE.AIRPORT:
				bodyMeshRenderer.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_CITY)._defaultMaterial;
				component2.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_CITY)._defaultMaterial;
				break;
			case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
				bodyMeshRenderer.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_WAREHOUSE)._defaultMaterial;
				component2.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_WAREHOUSE)._defaultMaterial;
				break;
			}
			if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
			{
				int num = 0;
				Material[] sharedMaterials = component3.sharedMaterials;
				foreach (Material material in component3.sharedMaterials)
				{
					if (!(material == null) && material.name != null)
					{
						if (material.name.EndsWith("window"))
						{
							switch (envType)
							{
							case CarDB.ENVIRONMENT_TYPE.CITY:
							case CarDB.ENVIRONMENT_TYPE.AIRPORT:
							{
								Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/glass/" + material.name + "_city");
								if (material2 != null)
								{
									sharedMaterials[num] = material2;
								}
								else
								{
									component3.sharedMaterials[num].shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_City_v15_glass");
								}
								break;
							}
							case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
							{
								Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/glass/" + material.name + "_warehouse");
								if (material2)
								{
									sharedMaterials[num] = material2;
								}
								else
								{
									component3.sharedMaterials[num].shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_Warehouse_v15_glass");
								}
								break;
							}
							}
						}
						else if (material.name.EndsWith("chrome"))
						{
							Material material3 = null;
							if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT)
							{
								material3 = Assets.Load<Material>("Bundles/cars/env_swap/chrome/chrome_city");
							}
							else if (envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
							{
								material3 = Assets.Load<Material>("Bundles/cars/env_swap/chrome/chrome_warehouse");
							}
							if (material3 != null)
							{
								sharedMaterials[num] = material3;
							}
						}
						else if (material.name.EndsWith("carbon"))
						{
							Material material4 = null;
							if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT)
							{
								material4 = Assets.Load<Material>("Bundles/cars/env_swap/carbon/carbon_city");
							}
							else if (envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
							{
								material4 = Assets.Load<Material>("Bundles/cars/env_swap/carbon/carbon_warehouse");
							}
							if (material4 != null)
							{
								sharedMaterials[num] = material4;
							}
						}
						num++;
					}
				}
				component3.sharedMaterials = sharedMaterials;
			}
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		{
			List<GameObject> bodyPartObjects5 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.UNDERGLOW, carObj);
			for (int j = 0; j < bodyPartObjects5.Count; j++)
			{
				MeshRenderer component4 = bodyPartObjects5[j].gameObject.GetComponent<MeshRenderer>();
				component4.material.shader = Shader.Find("EBG/CarPaint/Underglow");
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
		{
			List<GameObject> bodyPartObjects6 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
			if (carVuPartPrefab._oem)
			{
				foreach (GameObject gameObject2 in bodyPartObjects6)
				{
					global::UnityEngine.Object.DestroyImmediate(gameObject2);
				}
				this.ChangeSpoilerMaterial(carObj, parts, bodyMeshRenderer.material);
				this.ToggleOEMSpoiler(true, false, carObj);
			}
			else
			{
				this.AssembleSpoiler(carVuPartPrefab._defaultGameObject, bodyPartObjects6);
				foreach (GameObject gameObject3 in bodyPartObjects6)
				{
					global::UnityEngine.Object.DestroyImmediate(gameObject3);
				}
				this.ChangeSpoilerMaterial(carObj, parts, bodyMeshRenderer.material);
				this.ToggleOEMSpoiler(false, true, carObj);
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM:
		{
			this.AssembleRimVisualUpgrade(bodyPartObjects, bodyPartObjects3, carVuPartPrefab);
			this.AdjustFrontRimSize(carObj, this.GetWheelPartSize(carVuPartPrefab._defaultGameObject.name));
			int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM);
			int visualUpgradeHashFromString2 = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM_REAR);
			bool flag = visualUpgradeHashFromString == vuMetaData.Hash;
			bool flag2 = visualUpgradeHashFromString2 != -1;
			if (flag && flag2)
			{
				vuMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString2);
				gameObject = Assets.Load<GameObject>(vuMetaData.visualUpgradePrefabPath);
				carVuPartPrefab = gameObject.GetComponent<CarVuPartPrefab>();
			}
			this.AssembleRimVisualUpgrade(bodyPartObjects2, bodyPartObjects4, carVuPartPrefab);
			this.AdjustRearRimSize(carObj, this.GetWheelPartSize(carVuPartPrefab._defaultGameObject.name));
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL:
		{
			this.AssembleRimMaterialVisualUpgrade(bodyPartObjects, bodyPartObjects3, carMaterial, envType);
			int visualUpgradeHashFromString3 = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM);
			int visualUpgradeHashFromString4 = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM_REAR);
			int visualUpgradeHash = recipe.GetVisualUpgradeHash(CarDB.VISUAL_UPGRADE_CATEGORY.RIM);
			bool flag3 = visualUpgradeHashFromString3 == visualUpgradeHash;
			bool flag4 = visualUpgradeHashFromString4 != -1;
			if (flag3 && flag4)
			{
				int visualUpgradeHashFromString5 = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR);
				vuMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString5);
				gameObject = Assets.Load<GameObject>(vuMetaData.visualUpgradePrefabPath);
				carMaterial = gameObject.GetComponent<CarMaterial>();
			}
			this.AssembleRimMaterialVisualUpgrade(bodyPartObjects2, bodyPartObjects4, carMaterial, envType);
			break;
		}
		}
	}

	// Token: 0x060002AD RID: 685 RVA: 0x000100C8 File Offset: 0x0000E2C8
	private void AssembleRimVisualUpgrade(List<GameObject> rimParts, List<GameObject> rimBlurParts, CarVuPartPrefab carVuPartPrefab)
	{
		for (int i = 0; i < rimParts.Count; i++)
		{
			if (carVuPartPrefab != null)
			{
				this.AssembleRim(carVuPartPrefab._defaultGameObject, rimParts[i]);
				global::UnityEngine.Object.Destroy(rimParts[i]);
			}
		}
		for (int j = 0; j < rimBlurParts.Count; j++)
		{
			if (carVuPartPrefab != null)
			{
				this.AssembleRim(carVuPartPrefab._blurGameObject, rimBlurParts[j]);
				global::UnityEngine.Object.Destroy(rimBlurParts[j]);
			}
		}
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0001015C File Offset: 0x0000E35C
	private void AssembleRimMaterialVisualUpgrade(List<GameObject> rimParts, List<GameObject> rimBlurParts, CarMaterial carMaterial, CarDB.ENVIRONMENT_TYPE envType)
	{
		foreach (GameObject gameObject in rimParts)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				meshRenderer.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.RIM_MATERIAL)._defaultMaterial;
				if ((envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE) && meshRenderer.sharedMaterial.name.Contains("rim"))
				{
					switch (envType)
					{
					case CarDB.ENVIRONMENT_TYPE.CITY:
					case CarDB.ENVIRONMENT_TYPE.AIRPORT:
					{
						Material material = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer.sharedMaterial.name + "_city");
						if (material != null)
						{
							meshRenderer.sharedMaterial = material;
						}
						else
						{
							meshRenderer.sharedMaterial.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_City_v15_WorldRot");
						}
						break;
					}
					case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
					{
						Material material = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer.sharedMaterial.name + "_warehouse");
						if (material != null)
						{
							meshRenderer.sharedMaterial = material;
						}
						else
						{
							meshRenderer.sharedMaterial.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_Warehouse_v15_WorldRot");
						}
						break;
					}
					}
				}
			}
		}
		foreach (GameObject gameObject2 in rimBlurParts)
		{
			MeshRenderer[] componentsInChildren2 = gameObject2.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in componentsInChildren2)
			{
				meshRenderer2.material = carMaterial.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.RIM_MATERIAL)._blurMaterial;
				if ((envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE) && meshRenderer2.sharedMaterial.name.Contains("blur"))
				{
					switch (envType)
					{
					case CarDB.ENVIRONMENT_TYPE.CITY:
					case CarDB.ENVIRONMENT_TYPE.AIRPORT:
					{
						Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer2.sharedMaterial.name + "_city");
						if (material2 != null)
						{
							meshRenderer2.sharedMaterial = material2;
						}
						break;
					}
					case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
					{
						Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer2.sharedMaterial.name + "_warehouse");
						if (material2 != null)
						{
							meshRenderer2.sharedMaterial = material2;
						}
						break;
					}
					}
				}
			}
		}
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00010448 File Offset: 0x0000E648
	private void ToggleOEMSpoiler(bool enableSpoiler, bool enableSpoilerBase, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		foreach (object obj in bodyPartObjects[0].transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("_spoiler_base"))
			{
				transform.gameObject.GetComponent<MeshRenderer>().enabled = enableSpoilerBase;
			}
			else if (transform.name.Contains("_spoiler_"))
			{
				transform.gameObject.GetComponent<MeshRenderer>().enabled = enableSpoiler;
			}
		}
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00010510 File Offset: 0x0000E710
	private void ChangeSpoilerMaterial(GameObject carObj, List<GameObject> bodyParts, Material material)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
		if (bodyPartObjects != null && bodyPartObjects.Count != 0)
		{
			MeshRenderer component = bodyPartObjects[0].GetComponent<MeshRenderer>();
			Material[] sharedMaterials = component.sharedMaterials;
			bool flag = false;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i].name.StartsWith("carpaint_"))
				{
					sharedMaterials[i] = material;
					flag = true;
				}
			}
			if (flag)
			{
				component.materials = sharedMaterials;
				if (this.SpoilerTex != null)
				{
					component.material.mainTexture = this.SpoilerTex;
				}
			}
		}
		foreach (object obj in bodyParts[0].transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("_spoiler_") && !transform.name.Contains("_spoiler_base"))
			{
				Material[] materials = transform.gameObject.GetComponent<MeshRenderer>().materials;
				foreach (Material material2 in materials)
				{
					if (material2.name.StartsWith("carpaint_"))
					{
						transform.gameObject.GetComponent<MeshRenderer>().material = material;
						if (this.SpoilerTex != null)
						{
							transform.gameObject.GetComponent<MeshRenderer>().material.mainTexture = this.SpoilerTex;
						}
					}
				}
			}
		}
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x000106D4 File Offset: 0x0000E8D4
	private void AssembleRim(GameObject newRimGameObject, GameObject oldRimGameObject)
	{
		CarDB.PART_CATEGORY category = oldRimGameObject.GetComponent<CarPartCategory>().Category;
		CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(category);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(newRimGameObject) as GameObject;
		gameObject.transform.parent = oldRimGameObject.transform.parent;
		gameObject.transform.localPosition = oldRimGameObject.transform.localPosition;
		gameObject.transform.localRotation = oldRimGameObject.transform.localRotation;
		gameObject.transform.localScale = oldRimGameObject.transform.localScale;
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = category;
		if (carPartCategory.Category == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || carPartCategory.Category == CarDB.PART_CATEGORY.RIM_BLUR_REAR)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				meshRenderer.enabled = false;
			}
		}
		if (modelAttribute != null && modelAttribute._assetPrefab != null)
		{
			modelAttribute._assetPrefab = newRimGameObject;
		}
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x000107E4 File Offset: 0x0000E9E4
	private void AssembleSpoiler(GameObject newSpoilerGameObject, List<GameObject> oldSpoilerPart)
	{
		GameObject attributeParent = this._carModelAttributes.GetAttributeParent(CarDB.PART_CATEGORY.SPOILER);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(newSpoilerGameObject) as GameObject;
		gameObject.transform.position = attributeParent.transform.position;
		gameObject.transform.localScale = attributeParent.transform.localScale;
		gameObject.transform.rotation = attributeParent.transform.rotation;
		gameObject.transform.parent = attributeParent.transform;
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = CarDB.PART_CATEGORY.SPOILER;
		CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(carPartCategory.Category);
		modelAttribute._assetPrefab = newSpoilerGameObject;
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00010890 File Offset: 0x0000EA90
	private void AdjustFrontRimSize(GameObject carObj, string rimSize = "")
	{
		this.AdjustRimSize(carObj, rimSize, CarDB.PART_CATEGORY.RIM_FRONT, CarDB.PART_CATEGORY.RIM_BLUR_FRONT, CarDB.PART_CATEGORY.TIRE_FRONT);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x000108A0 File Offset: 0x0000EAA0
	private void AdjustRearRimSize(GameObject carObj, string rimSize = "")
	{
		this.AdjustRimSize(carObj, rimSize, CarDB.PART_CATEGORY.RIM_REAR, CarDB.PART_CATEGORY.RIM_BLUR_REAR, CarDB.PART_CATEGORY.TIRE_REAR);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x000108B0 File Offset: 0x0000EAB0
	private void AdjustRimSize(GameObject carObj, string rimSize, CarDB.PART_CATEGORY rimCategory, CarDB.PART_CATEGORY rimBlurCategory, CarDB.PART_CATEGORY tireCategory)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(rimCategory, carObj);
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(rimBlurCategory, carObj);
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(tireCategory, carObj);
		if (bodyPartObjects3.Count == 0 || bodyPartObjects.Count == 0 || bodyPartObjects2.Count == 0)
		{
			return;
		}
		string wheelPartSize = this.GetWheelPartSize(bodyPartObjects3[0].name);
		if (rimSize.Equals(string.Empty))
		{
			rimSize = this.GetWheelPartSize(bodyPartObjects[0].name);
		}
		if (wheelPartSize.Equals(string.Empty))
		{
			global::EB.Debug.LogError("Tire size couldn't be found in tire name: " + bodyPartObjects3[0].name, new object[0]);
			return;
		}
		if (rimSize.Equals(string.Empty))
		{
			global::EB.Debug.LogError("Rim size couldn't be found in rim name: " + bodyPartObjects[0].name, new object[0]);
			return;
		}
		float num = (float)Convert.ToInt16(wheelPartSize) / (float)Convert.ToInt16(rimSize);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			gameObject.transform.localScale = new Vector3(1f, num, num);
		}
		foreach (GameObject gameObject2 in bodyPartObjects2)
		{
			gameObject2.transform.localScale = new Vector3(1f, num, num);
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00010A78 File Offset: 0x0000EC78
	private string GetWheelPartSize(string rimGameObjectName)
	{
		return rimGameObjectName.Substring(rimGameObjectName.LastIndexOf("_a") - 2, 2);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00010A90 File Offset: 0x0000EC90
	public void ResetWheelRotation(GameObject carObj)
	{
		Util.GetObjectExactMatch(carObj, "Wheel_FR").transform.localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RR").transform.localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_FR").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RR").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_FL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		Util.GetObjectExactMatch(carObj, "Wheel_RL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		Util.GetObjectExactMatch(carObj, "Wheel_FL").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RL").transform.GetChild(0).localEulerAngles = Vector3.zero;
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x00010BA4 File Offset: 0x0000EDA4
	public void DisassembleVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		MeshRenderer component = bodyPartObjects[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component2 = bodyPartObjects[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
			component.material.SetTexture("_MainTex", this._alphaTexture);
			this.DecalBodyTex = this._alphaTexture;
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
			component2.material.SetTexture("_MainTex", this._alphaTexture);
			this.DecalHoodTex = this._alphaTexture;
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
			this.VinylTex = this._alphaTexture;
			component.material.SetTexture("_DecalTex", this._alphaTexture);
			component2.material.SetTexture("_DecalTex", this._alphaTexture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		{
			List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.UNDERGLOW, carObj);
			for (int i = 0; i < bodyPartObjects2.Count; i++)
			{
				bodyPartObjects2[i].gameObject.GetComponent<MeshRenderer>().material.SetTexture("_MainTex", this._alphaTexture);
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
		{
			List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
			foreach (GameObject gameObject in bodyPartObjects3)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this.ToggleOEMSpoiler(false, false, carObj);
			break;
		}
		}
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00010D64 File Offset: 0x0000EF64
	public static void GetBodyPartObjects(List<GameObject> foundParts, CarDB.PART_CATEGORY partCategory, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(partCategory, carObj);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			foundParts.Add(gameObject);
		}
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00010DD0 File Offset: 0x0000EFD0
	public static List<GameObject> GetBodyPartObjects(CarDB.PART_CATEGORY partCategory, GameObject carObj)
	{
		List<GameObject> list = new List<GameObject>();
		if (carObj != null)
		{
			CarPartCategory[] componentsInChildren = carObj.GetComponentsInChildren<CarPartCategory>();
			foreach (CarPartCategory carPartCategory in componentsInChildren)
			{
				if (carPartCategory.Category == partCategory)
				{
					list.Add(carPartCategory.gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00010E30 File Offset: 0x0000F030
	private void AssembleCar()
	{
		if (this._carModelAttributes == null)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.PART_CATEGORY)))
		{
			CarDB.PART_CATEGORY part_CATEGORY = (CarDB.PART_CATEGORY)((int)obj);
			CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(part_CATEGORY);
			if (this.IsFrontWheelPart(part_CATEGORY) || this.IsRearWheelPart(part_CATEGORY))
			{
				this.AssembleWheel(modelAttribute, part_CATEGORY);
			}
			else if (part_CATEGORY == CarDB.PART_CATEGORY.BRAKE_FRONT)
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_FL"), part_CATEGORY);
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_FR"), part_CATEGORY);
			}
			else if (part_CATEGORY == CarDB.PART_CATEGORY.BRAKE_REAR)
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_RL"), part_CATEGORY);
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_RR"), part_CATEGORY);
			}
			else
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform, part_CATEGORY);
			}
		}
		this.AdjustFrontRimSize(base.gameObject, string.Empty);
		this.AdjustRearRimSize(base.gameObject, string.Empty);
		this.ResetWheelRotation(base.gameObject);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00010FB8 File Offset: 0x0000F1B8
	private void AssembleWheel(CarModelAttributes.CarModelAttribute attribute, CarDB.PART_CATEGORY partCategory)
	{
		if (attribute == null)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.BODY_PART_SIDE)))
		{
			CarDB.BODY_PART_SIDE body_PART_SIDE = (CarDB.BODY_PART_SIDE)((int)obj);
			if (!this.IsRearWheelPart(partCategory) || (body_PART_SIDE != CarDB.BODY_PART_SIDE.FR && body_PART_SIDE != CarDB.BODY_PART_SIDE.FL))
			{
				if (!this.IsRearWheelPart(partCategory) || (this.PartExist(partCategory) && !(attribute._assetPrefab == null)) || (body_PART_SIDE != CarDB.BODY_PART_SIDE.RL && body_PART_SIDE != CarDB.BODY_PART_SIDE.RR))
				{
					if (this.IsFrontWheelPart(partCategory) && (body_PART_SIDE == CarDB.BODY_PART_SIDE.RL || body_PART_SIDE == CarDB.BODY_PART_SIDE.RR))
					{
						if (partCategory != CarDB.PART_CATEGORY.RIM_FRONT)
						{
							if (partCategory != CarDB.PART_CATEGORY.RIM_BLUR_FRONT)
							{
								if (partCategory == CarDB.PART_CATEGORY.TIRE_FRONT)
								{
									if (this.PartExist(CarDB.PART_CATEGORY.TIRE_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.TIRE_REAR)._assetPrefab != null)
									{
										continue;
									}
								}
							}
							else if (this.PartExist(CarDB.PART_CATEGORY.RIM_BLUR_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.RIM_BLUR_REAR)._assetPrefab != null)
							{
								continue;
							}
						}
						else if (this.PartExist(CarDB.PART_CATEGORY.RIM_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.RIM_REAR)._assetPrefab != null)
						{
							continue;
						}
					}
					CarDB.PART_CATEGORY part_CATEGORY = partCategory;
					if (this.IsFrontWheelPart(partCategory) && (body_PART_SIDE == CarDB.BODY_PART_SIDE.RL || body_PART_SIDE == CarDB.BODY_PART_SIDE.RR))
					{
						part_CATEGORY = this.GetRearMatchingCategory(partCategory);
					}
					GameObject objectExactMatch = Util.GetObjectExactMatch(attribute._parentObj, "Wheel_" + body_PART_SIDE.ToString() + "_a");
					GameObject gameObject = this.AssemblePart(attribute, objectExactMatch.transform, part_CATEGORY);
					if (part_CATEGORY == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || part_CATEGORY == CarDB.PART_CATEGORY.RIM_BLUR_REAR)
					{
						MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
						if (component != null)
						{
							component.enabled = false;
						}
					}
				}
			}
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x000111EC File Offset: 0x0000F3EC
	private CarDB.PART_CATEGORY GetRearMatchingCategory(CarDB.PART_CATEGORY frontCategory)
	{
		if (frontCategory == CarDB.PART_CATEGORY.RIM_FRONT)
		{
			return CarDB.PART_CATEGORY.RIM_REAR;
		}
		if (frontCategory == CarDB.PART_CATEGORY.RIM_BLUR_FRONT)
		{
			return CarDB.PART_CATEGORY.RIM_BLUR_REAR;
		}
		if (frontCategory != CarDB.PART_CATEGORY.TIRE_FRONT)
		{
			return frontCategory;
		}
		return CarDB.PART_CATEGORY.TIRE_REAR;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00011220 File Offset: 0x0000F420
	private bool PartExist(CarDB.PART_CATEGORY partCategory)
	{
		return !(this._carModelAttributes == null) && this._carModelAttributes.GetModelAttribute(partCategory) != null;
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00011248 File Offset: 0x0000F448
	private bool IsFrontWheelPart(CarDB.PART_CATEGORY partCategory)
	{
		return partCategory == CarDB.PART_CATEGORY.RIM_FRONT || partCategory == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || partCategory == CarDB.PART_CATEGORY.TIRE_FRONT;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00011260 File Offset: 0x0000F460
	private bool IsRearWheelPart(CarDB.PART_CATEGORY partCategory)
	{
		return partCategory == CarDB.PART_CATEGORY.RIM_REAR || partCategory == CarDB.PART_CATEGORY.RIM_BLUR_REAR || partCategory == CarDB.PART_CATEGORY.TIRE_REAR;
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0001127C File Offset: 0x0000F47C
	private GameObject AssemblePart(CarModelAttributes.CarModelAttribute attribute, Transform parentTransform, CarDB.PART_CATEGORY category)
	{
		if (attribute._assetPrefab == null)
		{
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(attribute._assetPrefab) as GameObject;
		gameObject.transform.parent = parentTransform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = category;
		this._addedParts.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00011320 File Offset: 0x0000F520
	public void DebugAssembleCar()
	{
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00011324 File Offset: 0x0000F524
	public void DebugDisassembleCar()
	{
	}

	// Token: 0x04000217 RID: 535
	private const string ALPHA_TEXTURE_PATH = "Misc/alpha";

	// Token: 0x04000218 RID: 536
	private CarModelAttributes _carModelAttributes;

	// Token: 0x04000219 RID: 537
	private List<GameObject> _addedParts = new List<GameObject>();

	// Token: 0x0400021A RID: 538
	private Texture2D _alphaTexture;

	// Token: 0x0400021B RID: 539
	private Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, string> _loadedPrefabs;

	// Token: 0x0400021C RID: 540
	private Texture2D _composite;

	// Token: 0x0200005E RID: 94
	public enum DECAL_TYPE
	{
		// Token: 0x04000222 RID: 546
		BODY,
		// Token: 0x04000223 RID: 547
		HOOD
	}
}
