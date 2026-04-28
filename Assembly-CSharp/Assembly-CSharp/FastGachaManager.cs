using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C2 RID: 450
public class FastGachaManager : MonoBehaviour
{
	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00043F28 File Offset: 0x00042128
	public static string[] Groups
	{
		get
		{
			return new string[] { "base", "trials", "racewars", "tutorial" };
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00043F5C File Offset: 0x0004215C
	public static FastGachaManager Instance
	{
		get
		{
			return FastGachaManager._this;
		}
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x00043F64 File Offset: 0x00042164
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.GetTables();
	}

	// Token: 0x06000AFD RID: 2813 RVA: 0x00043F78 File Offset: 0x00042178
	public List<string> GetRewardCars(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.RewardCars;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x00043FB0 File Offset: 0x000421B0
	public List<string> GetAttractImages(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.AttractImages;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x00043FE8 File Offset: 0x000421E8
	public List<string> GetSetPossiblePrizes(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.SetPossiblePrizes;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x00044024 File Offset: 0x00042224
	public List<string> GetBoxPossiblePrizes(string group, string box)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.GetBoxPossiblePrizes(box);
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x00044064 File Offset: 0x00042264
	public int GetTokenCount(string box)
	{
		return this.hub.GachaManager.GetTokenCount(box);
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x00044078 File Offset: 0x00042278
	public GachaBox GetBox(string group, int index)
	{
		GachaBox gachaBox = null;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			gachaBox = groupInfo.GetBoxByIndex(index);
		}
		return gachaBox;
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x000440A8 File Offset: 0x000422A8
	public int GetNumBoxes(string group)
	{
		int num = 0;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetNumBoxes();
		}
		return num;
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x000440D4 File Offset: 0x000422D4
	public int GetIndexFromBox(string group, string box)
	{
		int num = -1;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetIndexFromBox(box);
		}
		return num;
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x00044104 File Offset: 0x00042304
	public void DoGachaPick(string group, string box, int softPaid, string payment, global::EB.Action<FastGachaManager.GachaResult> resultCallback)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			this.hub.GachaManager.PickFromBox(group, groupInfo.Set, box, payment, delegate(string error, GachaPickResult pickResult)
			{
				if (pickResult != null)
				{
					FastGachaManager.GachaResult gachaResult = new FastGachaManager.GachaResult(pickResult);
					global::EB.Debug.Log(string.Concat(new object[] { "> Awarded item was: ", gachaResult.rewardType, " x", gachaResult.rewardCount }), new object[0]);
					if (gachaResult.rewardType == "fuel")
					{
						Profile.Instance.AddEnergy(gachaResult.rewardCount);
					}
					if (gachaResult.rewardType == "sc")
					{
						Profile.Instance.AddSoftCurrency(gachaResult.rewardCount);
						this.hub.InventoryManager.UseItem("coins", gachaResult.rewardCount);
					}
					Hub.Instance.InventoryManager.Sync();
					int num = softPaid - pickResult.SoftCurrentToPay;
					if (num != 0)
					{
						Profile.Instance.AdjustSoftCurrency(num);
					}
					if (pickResult.XpToGive > 0)
					{
						float num2 = ((!PremiumAccountManager.Instance.IsMember()) ? 1f : (1f + Tuning.Instance.PremiumAccountXpBonus));
						Profile.Instance.AddXP(Mathf.RoundToInt((float)pickResult.XpToGive * num2));
					}
					resultCallback(gachaResult);
				}
				else
				{
					resultCallback(null);
				}
			});
		}
		else
		{
			resultCallback(null);
		}
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x0004417C File Offset: 0x0004237C
	private void Awake()
	{
		FastGachaManager._this = this;
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x00044184 File Offset: 0x00042384
	private void GetTables()
	{
		foreach (string text in FastGachaManager.Groups)
		{
			GachaSet gachaSet = this.hub.GachaManager.GetGachaSet(text);
			if (gachaSet != null)
			{
				FastGachaManager.GroupInfo groupInfo = new FastGachaManager.GroupInfo(gachaSet);
				this._groups[text] = groupInfo;
			}
		}
	}

	// Token: 0x04000AC9 RID: 2761
	public const int NumVisibleGachaTables = 4;

	// Token: 0x04000ACA RID: 2762
	private const int GetTablesRetryTime = 5000;

	// Token: 0x04000ACB RID: 2763
	public readonly int version = 2;

	// Token: 0x04000ACC RID: 2764
	private Dictionary<string, FastGachaManager.GroupInfo> _groups = new Dictionary<string, FastGachaManager.GroupInfo>();

	// Token: 0x04000ACD RID: 2765
	private Hub hub;

	// Token: 0x04000ACE RID: 2766
	private static FastGachaManager _this;

	// Token: 0x020001C3 RID: 451
	public class GachaResult
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x000441E0 File Offset: 0x000423E0
		public GachaResult(GachaPickResult result)
		{
			GachaPickItem gachaPickItem = ((result.Items.Length <= 0) ? new GachaPickItem(null) : result.Items[0]);
			string rewardData = gachaPickItem.RewardData;
			this.rewardType = gachaPickItem.RewardType;
			this.rewardCount = gachaPickItem.RewardCount;
			this.carName = string.Empty;
			if (rewardData.Length > 0)
			{
				string rewardType = this.rewardType;
				switch (rewardType)
				{
				case "car":
					this.carName = "car_attribute_" + rewardData;
					this.rewardType = "hc";
					goto IL_0139;
				case "gs":
					this.rewardType = "gs_" + rewardData;
					goto IL_0139;
				case "elite":
					this.carName = "car_attribute_" + rewardData;
					this.rewardType = "elite";
					goto IL_0139;
				}
				this.rewardType = rewardData;
			}
			IL_0139:
			if (!string.IsNullOrEmpty(this.carName))
			{
				CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.carName);
				if (carMetaData != null)
				{
					this.rewardName = carMetaData.friendlyName;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_GS");
			}
			else if (this.rewardType.StartsWith("ecl"))
			{
				this.rewardName = Localizer.GetString("ID_UI_RACEWARS_PROMO_LICENSE");
			}
			if (string.IsNullOrEmpty(this.rewardName))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_" + this.rewardType.ToUpper());
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000443D8 File Offset: 0x000425D8
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x000443E0 File Offset: 0x000425E0
		public string rewardType { get; private set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000443EC File Offset: 0x000425EC
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x000443F4 File Offset: 0x000425F4
		public int rewardCount { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x00044400 File Offset: 0x00042600
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x00044408 File Offset: 0x00042608
		public string rewardName { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00044414 File Offset: 0x00042614
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x0004441C File Offset: 0x0004261C
		public string carName { get; private set; }

		// Token: 0x06000B11 RID: 2833 RVA: 0x00044428 File Offset: 0x00042628
		public string GetGachaIconPath()
		{
			string text = "ui_gacha/";
			string text2 = text + "Gacha_Icons_";
			string rewardType = this.rewardType;
			switch (rewardType)
			{
			case "ct":
				return text2 + "Token";
			case "fuel":
				return text2 + "Fuel";
			case "jcan":
			case "pvp_f_b":
				return text2 + "Jerrytank";
			case "pvp_f_p":
			case "refill":
				return text2 + "Refill";
			case "sc":
				return text2 + "Silver";
			case "pu":
				return text2 + "Perf";
			case "vu":
				return text2 + "Visual";
			case "gs_bronze":
				return text + "free_gagha_spin_black";
			case "gs_silver":
				return text + "free_gagha_spin_bronze";
			case "gs_gold":
				return text + "free_gagha_spin_silver";
			case "gs_platinum":
				return text + "free_gagha_spin_gold";
			case "hc":
			case "lc":
				return "ui_thumbnails/" + this.carName + "_large";
			case "elite":
				return "ui_elite_thumbnails/" + this.carName;
			}
			if (this.rewardType.StartsWith("ecl"))
			{
				return text2 + "Promote_license";
			}
			if (this.rewardType.StartsWith("all_"))
			{
				string text3 = this.rewardType.Substring(4);
				int num2 = 0;
				int.TryParse(text3, out num2);
				CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num2);
				if (visualUpgradeMetaData != null)
				{
					string text4 = ((!string.IsNullOrEmpty(visualUpgradeMetaData.visualUpgradeUIIconNameLarge)) ? visualUpgradeMetaData.visualUpgradeUIIconNameLarge : visualUpgradeMetaData.visualUpgradeUIIconName);
					return "ui_visualupgrade/" + text4;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				return text + "Gacha_Box_" + this.rewardType.Substring(3);
			}
			global::EB.Debug.LogError("GachaManager > GachaResult > missing path for reward: '{0}'", new object[] { this.rewardType });
			return string.Empty;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00044728 File Offset: 0x00042928
		public override string ToString()
		{
			return string.Format("rewardType:{0} rewardCount:{1}", this.rewardType, this.rewardCount);
		}
	}

	// Token: 0x020001C4 RID: 452
	private class PossiblePrizes
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x00044748 File Offset: 0x00042948
		public PossiblePrizes(GachaSet set, List<string> cars)
		{
			this.SetPossiblePrizes = new List<string>();
			if (set != null)
			{
				this.SetPossiblePrizes = this.ConvertPossiblePrizes(set.PossiblePrizes, cars);
				foreach (GachaBox gachaBox in set.Boxes)
				{
					List<string> list = this.ConvertPossiblePrizes(gachaBox.PossiblePrizes, null);
					this.BoxPossiblePrizes[gachaBox.Name] = list;
				}
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x000447FC File Offset: 0x000429FC
		private List<string> ConvertPossiblePrizes(List<GachaPossiblePrize> prizes, List<string> cars)
		{
			List<string> list = new List<string>();
			foreach (GachaPossiblePrize gachaPossiblePrize in prizes)
			{
				string text = gachaPossiblePrize.Data;
				if (!string.IsNullOrEmpty(text))
				{
					bool flag = gachaPossiblePrize.Data.StartsWith("car_attribute_") || gachaPossiblePrize.Type == "car";
					bool flag2 = gachaPossiblePrize.Type == "elite";
					if (cars != null && flag)
					{
						cars.Add(text);
					}
					if (flag && !text.StartsWith("car_attribute_"))
					{
						text = "car_attribute_" + text;
					}
					if (flag2)
					{
						text = "elite_car_attribute_" + text;
					}
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000448FC File Offset: 0x00042AFC
		public List<string> GetBoxPossiblePrizes(string box)
		{
			List<string> list = null;
			if (!this.BoxPossiblePrizes.TryGetValue(box, out list))
			{
				list = new List<string>();
			}
			return list;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00044928 File Offset: 0x00042B28
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00044930 File Offset: 0x00042B30
		public List<string> SetPossiblePrizes { get; private set; }

		// Token: 0x04000AD5 RID: 2773
		private Dictionary<string, List<string>> BoxPossiblePrizes = new Dictionary<string, List<string>>();
	}

	// Token: 0x020001C5 RID: 453
	private class GroupInfo
	{
		// Token: 0x06000B18 RID: 2840 RVA: 0x0004493C File Offset: 0x00042B3C
		public GroupInfo(GachaSet set)
		{
			this.RewardCars = new List<string>();
			this.PossiblePrizes = new FastGachaManager.PossiblePrizes(set, this.RewardCars);
			this._set = set;
			if (set != null)
			{
				this.AttractImages = set.AttractImages;
				this.Set = set.Name;
			}
			else
			{
				this.AttractImages = new List<string>();
				this.Set = "Unknown";
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000449AC File Offset: 0x00042BAC
		public int GetNumBoxes()
		{
			int num = 0;
			if (this._set != null)
			{
				num = this._set.Boxes.Count;
			}
			return num;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000449D8 File Offset: 0x00042BD8
		public GachaBox GetBoxByIndex(int index)
		{
			GachaBox gachaBox = null;
			if (this._set != null && index < this._set.Boxes.Count)
			{
				gachaBox = this._set.Boxes[index];
			}
			return gachaBox;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00044A1C File Offset: 0x00042C1C
		public int GetIndexFromBox(string boxName)
		{
			int num = -1;
			if (this._set != null)
			{
				foreach (GachaBox gachaBox in this._set.Boxes)
				{
					if (gachaBox.Name == boxName)
					{
						num = gachaBox.Index;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00044AAC File Offset: 0x00042CAC
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00044AB4 File Offset: 0x00042CB4
		public string Set { get; private set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00044AC0 File Offset: 0x00042CC0
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00044AC8 File Offset: 0x00042CC8
		public FastGachaManager.PossiblePrizes PossiblePrizes { get; private set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00044AD4 File Offset: 0x00042CD4
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00044ADC File Offset: 0x00042CDC
		public List<string> RewardCars { get; private set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00044AE8 File Offset: 0x00042CE8
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00044AF0 File Offset: 0x00042CF0
		public List<string> AttractImages { get; private set; }

		// Token: 0x04000AD7 RID: 2775
		private GachaSet _set;
	}
}
