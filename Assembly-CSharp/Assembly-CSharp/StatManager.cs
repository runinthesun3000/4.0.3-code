using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class StatManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0004EA5C File Offset: 0x0004CC5C
	// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0004EA64 File Offset: 0x0004CC64
	public static StatManager Instance { get; private set; }

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0004EA6C File Offset: 0x0004CC6C
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._saveRequired;
		}
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0004EA74 File Offset: 0x0004CC74
	public void Awake()
	{
		StatManager.Instance = this;
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE stat_TYPE = (StatManager.STAT_TYPE)((int)obj);
			this._stats.Add(stat_TYPE, 0f);
		}
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0004EAFC File Offset: 0x0004CCFC
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0004EB10 File Offset: 0x0004CD10
	public float GetStat(StatManager.STAT_TYPE statType)
	{
		float num = 0f;
		this._stats.TryGetValue(statType, out num);
		return num;
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0004EB34 File Offset: 0x0004CD34
	public void IncrementStat(StatManager.STAT_TYPE statType)
	{
		this.IncrementStatByValue(statType, 1f);
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0004EB44 File Offset: 0x0004CD44
	public void IncrementStatByValue(StatManager.STAT_TYPE statType, float val)
	{
		this.SetStat(statType, this.GetStat(statType) + val);
		this.UpdateStatAchievementProgress(statType);
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0004EB60 File Offset: 0x0004CD60
	private void UpdateStatAchievementProgress(StatManager.STAT_TYPE statType)
	{
		float stat = this.GetStat(statType);
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0004EB78 File Offset: 0x0004CD78
	public void SetStat(StatManager.STAT_TYPE statType, float val)
	{
		this._stats[statType] = val;
		this.SaveStats();
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0004EB90 File Offset: 0x0004CD90
	public void ResetAllStats()
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> keyValuePair in this._stats)
		{
			this.ResetStat(keyValuePair.Key, true);
		}
		this.SaveStats();
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0004EC04 File Offset: 0x0004CE04
	public void SaveStats()
	{
		this._saving = true;
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x0004EC10 File Offset: 0x0004CE10
	private void LateUpdate()
	{
		if (this._saving)
		{
			this._saving = false;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0004EC4C File Offset: 0x0004CE4C
	public void ResetStat(StatManager.STAT_TYPE statType, bool save = true)
	{
		this._stats[statType] = 0f;
		if (save)
		{
			this.SaveStats();
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0004EC6C File Offset: 0x0004CE6C
	public bool OnlyLoadLocal
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0004EC70 File Offset: 0x0004CE70
	public IEnumerator Save(Id userId, Hashtable data)
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> pair in this._stats)
		{
			data[pair.Key.ToString()] = this._stats[pair.Key];
		}
		yield break;
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x0004EC9C File Offset: 0x0004CE9C
	public IEnumerator Load(Id userId, Hashtable data)
	{
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE statType = (StatManager.STAT_TYPE)((int)obj);
			this._stats[statType] = 0f;
		}
		foreach (object key in data.Keys)
		{
			float val;
			if (!string.IsNullOrEmpty(key.ToString()) && float.TryParse(data[key].ToString(), out val))
			{
				foreach (object obj2 in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
				{
					StatManager.STAT_TYPE statType2 = (StatManager.STAT_TYPE)((int)obj2);
					if (key.ToString() == statType2.ToString())
					{
						this._stats[statType2] = val;
					}
				}
			}
		}
		this.SetStat(StatManager.STAT_TYPE.LOSS_STREAK, 0f);
		this.SetStat(StatManager.STAT_TYPE.WIN_STREAK, 0f);
		yield break;
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0004ECC8 File Offset: 0x0004CEC8
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0004ECDC File Offset: 0x0004CEDC
	public string Key
	{
		get
		{
			return "stats";
		}
	}

	// Token: 0x04000BF6 RID: 3062
	private Dictionary<StatManager.STAT_TYPE, float> _stats = new Dictionary<StatManager.STAT_TYPE, float>();

	// Token: 0x04000BF7 RID: 3063
	private bool _saving;

	// Token: 0x04000BF8 RID: 3064
	private bool _saveRequired;

	// Token: 0x02000201 RID: 513
	public enum STAT_TYPE
	{
		// Token: 0x04000BFB RID: 3067
		WINS,
		// Token: 0x04000BFC RID: 3068
		LOSSES,
		// Token: 0x04000BFD RID: 3069
		GAMES_PLAYED,
		// Token: 0x04000BFE RID: 3070
		UNIQUE_GAMES_PLAYED,
		// Token: 0x04000BFF RID: 3071
		UNIQUE_WINS,
		// Token: 0x04000C00 RID: 3072
		UNIQUE_LOSSES,
		// Token: 0x04000C01 RID: 3073
		TOTAL_DISTANCE_DRIVEN,
		// Token: 0x04000C02 RID: 3074
		WIN_STREAK,
		// Token: 0x04000C03 RID: 3075
		LOSS_STREAK,
		// Token: 0x04000C04 RID: 3076
		ONLINE_RACE_BEST_STREAK,
		// Token: 0x04000C05 RID: 3077
		LB_DRAG_CHALLENGE_1,
		// Token: 0x04000C06 RID: 3078
		LB_DRAG_CHALLENGE_2,
		// Token: 0x04000C07 RID: 3079
		LB_DRAG_CHALLENGE_3,
		// Token: 0x04000C08 RID: 3080
		LB_DRAG_CHALLENGE_4,
		// Token: 0x04000C09 RID: 3081
		LB_DRAG_CHALLENGE_5,
		// Token: 0x04000C0A RID: 3082
		LB_DRAG_CHALLENGE_6,
		// Token: 0x04000C0B RID: 3083
		LB_DRIFT_CHALLENGE_1_5,
		// Token: 0x04000C0C RID: 3084
		LB_DRIFT_CHALLENGE_2_5,
		// Token: 0x04000C0D RID: 3085
		LB_DRIFT_CHALLENGE_3_5,
		// Token: 0x04000C0E RID: 3086
		LB_DRIFT_CHALLENGE_4_5,
		// Token: 0x04000C0F RID: 3087
		LB_DRIFT_CHALLENGE_5_5,
		// Token: 0x04000C10 RID: 3088
		PREMIUM_ACCOUNT_PURCHASE,
		// Token: 0x04000C11 RID: 3089
		PREMIUM_ACCOUNT_OFFER_PURCHASE,
		// Token: 0x04000C12 RID: 3090
		GAMES_PLAYED_CLASS_ONE,
		// Token: 0x04000C13 RID: 3091
		GAMES_PLAYED_CLASS_TWO,
		// Token: 0x04000C14 RID: 3092
		GAMES_PLAYED_CLASS_THREE,
		// Token: 0x04000C15 RID: 3093
		GAMES_PLAYED_CLASS_FOUR,
		// Token: 0x04000C16 RID: 3094
		GAMES_PLAYED_CLASS_FIVE,
		// Token: 0x04000C17 RID: 3095
		GAMES_PLAYED_CLASS_SIX
	}
}
