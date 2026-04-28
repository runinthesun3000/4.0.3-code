using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013F RID: 319
[MenuItem(Path = "Conditions/Is Race Played")]
public class SequenceCondition_IsRacePlayed : Condition
{
	// Token: 0x06000709 RID: 1801 RVA: 0x0002A670 File Offset: 0x00028870
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			bool flag = false;
			if (this._raceIDs != null)
			{
				if (this._checkForAny)
				{
					flag = this.CheckForAny();
				}
				else
				{
					flag = this.CheckForAll();
				}
			}
			if (flag)
			{
				this.Played.Invoke();
			}
			else
			{
				this.NotPlayed.Invoke();
			}
			return false;
		}
		return true;
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x0002A6DC File Offset: 0x000288DC
	private bool CheckForAny()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0002A71C File Offset: 0x0002891C
	private bool CheckForAll()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (!Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006CD RID: 1741
	[Property]
	public string[] _raceIDs;

	// Token: 0x040006CE RID: 1742
	[Property]
	public bool _checkForAny;

	// Token: 0x040006CF RID: 1743
	[Trigger]
	public Trigger Played = new Trigger();

	// Token: 0x040006D0 RID: 1744
	[Trigger]
	public Trigger NotPlayed = new Trigger();
}
