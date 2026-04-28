using System;
using System.Collections;
using EB;

// Token: 0x02000204 RID: 516
public class UserSettings
{
	// Token: 0x06000D8A RID: 3466 RVA: 0x0004FB3C File Offset: 0x0004DD3C
	public UserSettings()
	{
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0004FB4C File Offset: 0x0004DD4C
	public UserSettings(string data)
		: this(JSON.Parse(data) as Hashtable)
	{
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0004FB60 File Offset: 0x0004DD60
	public UserSettings(Hashtable obj)
	{
		this._difficulty = (UserSettings.DIFFICULTY)Dot.Integer("usd", obj, 0);
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0004FB90 File Offset: 0x0004DD90
	// (set) Token: 0x06000D8D RID: 3469 RVA: 0x0004FB84 File Offset: 0x0004DD84
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
		}
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0004FB98 File Offset: 0x0004DD98
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["usd"] = (int)this._difficulty;
		return hashtable;
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0004FBC4 File Offset: 0x0004DDC4
	public string ToJson()
	{
		return JSON.Stringify(this.ToHashtable());
	}

	// Token: 0x04000C24 RID: 3108
	private const string DIFFICULTY_TAG = "usd";

	// Token: 0x04000C25 RID: 3109
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.MEDIUM;

	// Token: 0x02000205 RID: 517
	public enum DIFFICULTY
	{
		// Token: 0x04000C27 RID: 3111
		NOVICE,
		// Token: 0x04000C28 RID: 3112
		EASY,
		// Token: 0x04000C29 RID: 3113
		MEDIUM,
		// Token: 0x04000C2A RID: 3114
		HARD,
		// Token: 0x04000C2B RID: 3115
		EXPERT
	}
}
