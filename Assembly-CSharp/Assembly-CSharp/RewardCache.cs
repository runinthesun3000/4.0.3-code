using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001FD RID: 509
public class RewardCache
{
	// Token: 0x06000D44 RID: 3396 RVA: 0x0004E678 File Offset: 0x0004C878
	public RewardCache(Profile prof)
	{
		this._profile = prof;
		this._rewards = new List<RewardCache.RewardItem>();
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x0004E694 File Offset: 0x0004C894
	public void AddRewardItem(string key, RewardCache.RewardType type, int quantity)
	{
		RewardCache.RewardItem rewardItem = new RewardCache.RewardItem(key, type, quantity);
		this._rewards.Add(rewardItem);
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x0004E6B8 File Offset: 0x0004C8B8
	public void RemoveRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0004E714 File Offset: 0x0004C914
	public void GrantReward(RewardCache.RewardItem reward)
	{
		switch (reward._type)
		{
		case RewardCache.RewardType.SoftCurrency:
			this._profile.AddSoftCurrency(reward._quantity);
			break;
		case RewardCache.RewardType.Xp:
			this._profile.AddXP(reward._quantity);
			break;
		case RewardCache.RewardType.HardCurrency:
			if (reward._quantity > 0)
			{
				Hub.Instance.WalletManager.Credit(reward._quantity, "heistHardCur");
			}
			break;
		case RewardCache.RewardType.Respect:
			this._profile.AddRespectPoints(reward._quantity);
			break;
		default:
			Debug.LogError("Not implemented", new object[0]);
			break;
		}
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0004E7C8 File Offset: 0x0004C9C8
	public void GrantRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this.GrantReward(rewardItem);
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0004E828 File Offset: 0x0004CA28
	public void GrantAllRewards()
	{
		foreach (RewardCache.RewardItem rewardItem in this._rewards)
		{
			this.GrantReward(rewardItem);
		}
		this._rewards.Clear();
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0004E89C File Offset: 0x0004CA9C
	public void Save(ref Hashtable data)
	{
		data["rewardcachesize"] = this._rewards.Count;
		for (int i = 0; i < this._rewards.Count; i++)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			data["rewardcache" + i.ToString()] = rewardItem.ToHashtable();
		}
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x0004E90C File Offset: 0x0004CB0C
	public void Load(ref Hashtable data)
	{
		this._rewards.Clear();
		int num = Dot.Integer("rewardcachesize", data, 0);
		for (int i = 0; i < num; i++)
		{
			this._rewards.Add(new RewardCache.RewardItem(Dot.Object("rewardcache" + i.ToString(), data, new Hashtable())));
		}
	}

	// Token: 0x04000BEC RID: 3052
	private Profile _profile;

	// Token: 0x04000BED RID: 3053
	private List<RewardCache.RewardItem> _rewards;

	// Token: 0x020001FE RID: 510
	public enum RewardType
	{
		// Token: 0x04000BEF RID: 3055
		SoftCurrency,
		// Token: 0x04000BF0 RID: 3056
		Xp,
		// Token: 0x04000BF1 RID: 3057
		HardCurrency,
		// Token: 0x04000BF2 RID: 3058
		Respect
	}

	// Token: 0x020001FF RID: 511
	public class RewardItem
	{
		// Token: 0x06000D4C RID: 3404 RVA: 0x0004E974 File Offset: 0x0004CB74
		public RewardItem(string key, RewardCache.RewardType type, int quantity)
		{
			this._key = key;
			this._type = type;
			this._quantity = quantity;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0004E994 File Offset: 0x0004CB94
		public RewardItem(Hashtable obj)
		{
			this._key = Dot.String("key", obj, string.Empty);
			this._type = (RewardCache.RewardType)Dot.Integer("type", obj, 0);
			this._quantity = Dot.Integer("num", obj, 0);
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0004E9E4 File Offset: 0x0004CBE4
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["key"] = this._key;
			hashtable["type"] = this._type;
			hashtable["num"] = this._quantity;
			return hashtable;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0004EA38 File Offset: 0x0004CC38
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000BF3 RID: 3059
		public string _key;

		// Token: 0x04000BF4 RID: 3060
		public RewardCache.RewardType _type;

		// Token: 0x04000BF5 RID: 3061
		public int _quantity;
	}
}
