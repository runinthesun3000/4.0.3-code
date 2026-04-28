using System;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class CarVisualUpgrade : MonoBehaviour
{
	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000389 RID: 905 RVA: 0x000151E8 File Offset: 0x000133E8
	// (set) Token: 0x06000388 RID: 904 RVA: 0x000151DC File Offset: 0x000133DC
	public string UiName
	{
		get
		{
			return this._uiName;
		}
		set
		{
			this._uiName = value;
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x0600038B RID: 907 RVA: 0x000151FC File Offset: 0x000133FC
	// (set) Token: 0x0600038A RID: 906 RVA: 0x000151F0 File Offset: 0x000133F0
	public float HardCurrency
	{
		get
		{
			return this._hardCurrency;
		}
		set
		{
			this._hardCurrency = value;
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x0600038D RID: 909 RVA: 0x00015210 File Offset: 0x00013410
	// (set) Token: 0x0600038C RID: 908 RVA: 0x00015204 File Offset: 0x00013404
	public float HardCurrencySale
	{
		get
		{
			return this._hardCurrencySale;
		}
		set
		{
			this._hardCurrencySale = value;
		}
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x0600038F RID: 911 RVA: 0x00015224 File Offset: 0x00013424
	// (set) Token: 0x0600038E RID: 910 RVA: 0x00015218 File Offset: 0x00013418
	public float SoftCurrency
	{
		get
		{
			return this._softCurrency;
		}
		set
		{
			this._softCurrency = value;
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000391 RID: 913 RVA: 0x00015238 File Offset: 0x00013438
	// (set) Token: 0x06000390 RID: 912 RVA: 0x0001522C File Offset: 0x0001342C
	public float SoftCurrencySale
	{
		get
		{
			return this._softCurrencySale;
		}
		set
		{
			this._softCurrencySale = value;
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000393 RID: 915 RVA: 0x0001524C File Offset: 0x0001344C
	// (set) Token: 0x06000392 RID: 914 RVA: 0x00015240 File Offset: 0x00013440
	public string UiIconName
	{
		get
		{
			return this._uiIconName;
		}
		set
		{
			this._uiIconName = value;
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000395 RID: 917 RVA: 0x00015260 File Offset: 0x00013460
	// (set) Token: 0x06000394 RID: 916 RVA: 0x00015254 File Offset: 0x00013454
	public string UiIconNameLarge
	{
		get
		{
			return this._uiIconNameLarge;
		}
		set
		{
			this._uiIconNameLarge = value;
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000397 RID: 919 RVA: 0x00015274 File Offset: 0x00013474
	// (set) Token: 0x06000396 RID: 918 RVA: 0x00015268 File Offset: 0x00013468
	public bool Locked
	{
		get
		{
			return this._locked;
		}
		set
		{
			this._locked = value;
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x06000399 RID: 921 RVA: 0x00015288 File Offset: 0x00013488
	// (set) Token: 0x06000398 RID: 920 RVA: 0x0001527C File Offset: 0x0001347C
	public float SoftCurrencyStyleBonus
	{
		get
		{
			return this._softCurrencyStyleBonus;
		}
		set
		{
			this._softCurrencyStyleBonus = value;
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600039B RID: 923 RVA: 0x0001529C File Offset: 0x0001349C
	// (set) Token: 0x0600039A RID: 922 RVA: 0x00015290 File Offset: 0x00013490
	public int UiScreenOrder
	{
		get
		{
			return this._uiScreenOrder;
		}
		set
		{
			this._uiScreenOrder = value;
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x0600039D RID: 925 RVA: 0x000152B0 File Offset: 0x000134B0
	// (set) Token: 0x0600039C RID: 924 RVA: 0x000152A4 File Offset: 0x000134A4
	public CarDB.VISUAL_UPGRADE_DEVICE_TYPE VisualUpgradeDeviceType
	{
		get
		{
			return this._visualUpgradeDeviceType;
		}
		set
		{
			this._visualUpgradeDeviceType = value;
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x0600039F RID: 927 RVA: 0x000152C4 File Offset: 0x000134C4
	// (set) Token: 0x0600039E RID: 926 RVA: 0x000152B8 File Offset: 0x000134B8
	public bool Hidden
	{
		get
		{
			return this._hidden;
		}
		set
		{
			this._hidden = value;
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060003A1 RID: 929 RVA: 0x000152D8 File Offset: 0x000134D8
	// (set) Token: 0x060003A0 RID: 928 RVA: 0x000152CC File Offset: 0x000134CC
	public bool Customizable
	{
		get
		{
			return this._customizable;
		}
		set
		{
			this._customizable = value;
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x060003A3 RID: 931 RVA: 0x000152EC File Offset: 0x000134EC
	// (set) Token: 0x060003A2 RID: 930 RVA: 0x000152E0 File Offset: 0x000134E0
	public bool New
	{
		get
		{
			return this._new;
		}
		set
		{
			this._new = value;
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x060003A5 RID: 933 RVA: 0x00015300 File Offset: 0x00013500
	// (set) Token: 0x060003A4 RID: 932 RVA: 0x000152F4 File Offset: 0x000134F4
	public int DeafaultMaterialHash
	{
		get
		{
			return this._defaultMaterialHash;
		}
		set
		{
			this._defaultMaterialHash = value;
		}
	}

	// Token: 0x04000326 RID: 806
	public string _uiName;

	// Token: 0x04000327 RID: 807
	public float _hardCurrency;

	// Token: 0x04000328 RID: 808
	public float _softCurrency;

	// Token: 0x04000329 RID: 809
	public float _hardCurrencySale;

	// Token: 0x0400032A RID: 810
	public float _softCurrencySale;

	// Token: 0x0400032B RID: 811
	public string _uiIconName;

	// Token: 0x0400032C RID: 812
	public string _uiIconNameLarge;

	// Token: 0x0400032D RID: 813
	public bool _locked;

	// Token: 0x0400032E RID: 814
	public float _softCurrencyStyleBonus;

	// Token: 0x0400032F RID: 815
	public int _uiScreenOrder;

	// Token: 0x04000330 RID: 816
	public CarDB.VISUAL_UPGRADE_DEVICE_TYPE _visualUpgradeDeviceType;

	// Token: 0x04000331 RID: 817
	public bool _hidden;

	// Token: 0x04000332 RID: 818
	public bool _customizable = true;

	// Token: 0x04000333 RID: 819
	public bool _new;

	// Token: 0x04000334 RID: 820
	public int _defaultMaterialHash;
}
