using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class CarMaterial : MonoBehaviour
{
	// Token: 0x06000371 RID: 881 RVA: 0x00014D70 File Offset: 0x00012F70
	public CarMaterial.BodyPartMaterial GetMaterial(CarMaterial.CAR_MATERIAL_TYPE materialType)
	{
		foreach (CarMaterial.BodyPartMaterial bodyPartMaterial in this._materials)
		{
			if (bodyPartMaterial._materialType == materialType)
			{
				return bodyPartMaterial;
			}
		}
		return null;
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00014DE8 File Offset: 0x00012FE8
	public void AddMaterial(CarMaterial.CAR_MATERIAL_TYPE materialType, Material material, bool isBlur)
	{
		foreach (CarMaterial.BodyPartMaterial bodyPartMaterial in this._materials)
		{
			if (bodyPartMaterial._materialType == materialType)
			{
				if (isBlur)
				{
					bodyPartMaterial._blurMaterial = material;
				}
				else
				{
					bodyPartMaterial._defaultMaterial = material;
				}
				return;
			}
		}
		CarMaterial.BodyPartMaterial bodyPartMaterial2 = new CarMaterial.BodyPartMaterial();
		bodyPartMaterial2._materialType = materialType;
		if (isBlur)
		{
			bodyPartMaterial2._blurMaterial = material;
		}
		else
		{
			bodyPartMaterial2._defaultMaterial = material;
		}
		this._materials.Add(bodyPartMaterial2);
	}

	// Token: 0x04000309 RID: 777
	public CarDB.VISUAL_UPGRADE_CATEGORY _visualUpgradeCategory;

	// Token: 0x0400030A RID: 778
	public bool _oem;

	// Token: 0x0400030B RID: 779
	public List<CarMaterial.BodyPartMaterial> _materials = new List<CarMaterial.BodyPartMaterial>();

	// Token: 0x0200007B RID: 123
	public enum CAR_MATERIAL_TYPE
	{
		// Token: 0x0400030D RID: 781
		GENERIC,
		// Token: 0x0400030E RID: 782
		BODY_GARAGE,
		// Token: 0x0400030F RID: 783
		HOOD_GARAGE,
		// Token: 0x04000310 RID: 784
		RIM,
		// Token: 0x04000311 RID: 785
		RIM_BLUR,
		// Token: 0x04000312 RID: 786
		RIM_MATERIAL,
		// Token: 0x04000313 RID: 787
		SPOILER_MATERIAL,
		// Token: 0x04000314 RID: 788
		BODY_CITY,
		// Token: 0x04000315 RID: 789
		HOOD_CITY,
		// Token: 0x04000316 RID: 790
		BODY_WAREHOUSE,
		// Token: 0x04000317 RID: 791
		HOOD_WAREHOUSE
	}

	// Token: 0x0200007C RID: 124
	[Serializable]
	public class BodyPartMaterial
	{
		// Token: 0x04000318 RID: 792
		public CarMaterial.CAR_MATERIAL_TYPE _materialType;

		// Token: 0x04000319 RID: 793
		public Material _defaultMaterial;

		// Token: 0x0400031A RID: 794
		public Material _blurMaterial;
	}
}
