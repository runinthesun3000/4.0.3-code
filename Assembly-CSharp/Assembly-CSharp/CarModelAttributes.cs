using System;
using EB;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class CarModelAttributes : MonoBehaviour
{
	// Token: 0x06000375 RID: 885 RVA: 0x00014EC0 File Offset: 0x000130C0
	public CarModelAttributes.CarModelAttribute GetCarModelAttribute(CarDB.PART_CATEGORY category)
	{
		return this._modelAttributes[(int)category];
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00014ECC File Offset: 0x000130CC
	public CarModelAttributes.CarModelAttribute GetModelAttribute(CarDB.PART_CATEGORY category)
	{
		int length = Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			if (i < this._modelAttributes.Length && this._modelAttributes[i]._category == category)
			{
				return this._modelAttributes[i];
			}
		}
		return null;
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000377 RID: 887 RVA: 0x00014F2C File Offset: 0x0001312C
	public string AttributeName
	{
		get
		{
			return base.gameObject.name;
		}
	}

	// Token: 0x06000378 RID: 888 RVA: 0x00014F3C File Offset: 0x0001313C
	public GameObject GetPartPrefab(CarDB.PART_CATEGORY category)
	{
		if (this._modelAttributes[(int)category]._assetPrefab == null)
		{
			global::EB.Debug.LogWarning("Asset prefab of type " + category.ToString() + " is not set for car model attribute " + base.gameObject.name, new object[0]);
		}
		return this._modelAttributes[(int)category]._assetPrefab;
	}

	// Token: 0x06000379 RID: 889 RVA: 0x00014FA0 File Offset: 0x000131A0
	public string GetPartPrefabName(CarDB.PART_CATEGORY category)
	{
		if (category >= (CarDB.PART_CATEGORY)this._modelAttributes.Length || this._modelAttributes[(int)category]._assetPrefab == null)
		{
			global::EB.Debug.LogWarning("Asset prefab of type " + category.ToString() + " is not set for car model attribute " + base.gameObject.name, new object[0]);
			return string.Empty;
		}
		return this._modelAttributes[(int)category]._assetPrefab.name;
	}

	// Token: 0x0600037A RID: 890 RVA: 0x0001501C File Offset: 0x0001321C
	public static int Compare(CarModelAttributes.CarModelAttribute data1, CarModelAttributes.CarModelAttribute data2)
	{
		return (data1._category >= data2._category) ? 1 : (-1);
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00015038 File Offset: 0x00013238
	public GameObject GetAttributeParent(CarDB.PART_CATEGORY category)
	{
		Transform transform = Util.GetObjectExactMatch(base.gameObject, "Model").transform;
		Transform transform2 = transform.FindChild("Body");
		switch (category)
		{
		case CarDB.PART_CATEGORY.BODY:
			return transform.FindChild("Body").gameObject;
		case CarDB.PART_CATEGORY.RIM_FRONT:
		case CarDB.PART_CATEGORY.RIM_BLUR_FRONT:
		case CarDB.PART_CATEGORY.TIRE_FRONT:
		case CarDB.PART_CATEGORY.TIRE_REAR:
		case CarDB.PART_CATEGORY.RIM_REAR:
		case CarDB.PART_CATEGORY.RIM_BLUR_REAR:
			return transform.FindChild("Wheels").gameObject;
		case CarDB.PART_CATEGORY.BRAKE_FRONT:
		case CarDB.PART_CATEGORY.BRAKE_REAR:
			return transform.FindChild("Brakes").gameObject;
		case CarDB.PART_CATEGORY.SPOILER:
			return transform2.FindChild("Spoiler").gameObject;
		case CarDB.PART_CATEGORY.LENS_FLARE_COLLIDER:
			return transform.gameObject;
		case CarDB.PART_CATEGORY.SHADOW:
			return transform.FindChild("Shadow").gameObject;
		case CarDB.PART_CATEGORY.UNDERGLOW:
			return transform.FindChild("Underglow").gameObject;
		case CarDB.PART_CATEGORY.LICENSE_PLATE:
			return transform2.FindChild("LicensePlate").gameObject;
		default:
			return null;
		}
	}

	// Token: 0x0400031B RID: 795
	public string _defaultVisualUpgrade = string.Empty;

	// Token: 0x0400031C RID: 796
	public CarModelAttributes.CarModelAttribute[] _modelAttributes;

	// Token: 0x0200007E RID: 126
	[global::System.Serializable]
	public class CarModelAttribute
	{
		// Token: 0x0400031D RID: 797
		public CarDB.PART_CATEGORY _category;

		// Token: 0x0400031E RID: 798
		public GameObject _assetPrefab;

		// Token: 0x0400031F RID: 799
		public GameObject _parentObj;
	}
}
