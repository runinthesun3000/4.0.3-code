using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000139 RID: 313
[MenuItem(Path = "Conditions/Is Player Ahead?")]
public class SequenceCondition_IsPlayerAhead : Condition
{
	// Token: 0x060006F9 RID: 1785 RVA: 0x0002A09C File Offset: 0x0002829C
	public override bool Update()
	{
		this.distanceThreshold = Tuning.Instance.CameraDistanceThreshold;
		this.reallyWinningThreshold = this.distanceThreshold * Tuning.Instance.ThresholdsForReallyWinning;
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = GameObject.Find("LOCATOR_AI");
		float num = 0f;
		float num2 = 0f;
		DirectorInformation.RaceState currentRaceState = DirectorInformation.CurrentRaceState;
		Trigger trigger = this.Check3;
		if (gameObject != null)
		{
			CarController componentInChildren = gameObject.GetComponentInChildren<CarController>();
			if (componentInChildren != null && componentInChildren.enabled)
			{
				num = componentInChildren.DistanceTravelled;
				if (gameObject2 != null)
				{
					CarController componentInChildren2 = gameObject2.GetComponentInChildren<CarController>();
					if (!(componentInChildren2 != null))
					{
						this.Check3.Invoke();
						return false;
					}
					num2 = componentInChildren2.DistanceTravelled;
				}
			}
		}
		if (num >= num2)
		{
			if (num - num2 > this.reallyWinningThreshold)
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.REALLY_WINNING;
				trigger = this.Check1;
			}
			else if (num - num2 > this.distanceThreshold)
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.WINNING;
				trigger = this.Check2;
			}
			else
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;
				trigger = this.Check3;
			}
		}
		else if (num2 - num > this.reallyWinningThreshold)
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.REALLY_LOSING;
			trigger = this.Check6;
		}
		else if (num2 - num > this.distanceThreshold)
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.LOSING;
			trigger = this.Check5;
		}
		else
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.NECK_LOSING;
			trigger = this.Check4;
		}
		trigger.Invoke();
		return false;
	}

	// Token: 0x040006B0 RID: 1712
	private float distanceThreshold;

	// Token: 0x040006B1 RID: 1713
	private float reallyWinningThreshold;

	// Token: 0x040006B2 RID: 1714
	[Trigger(EditorName = "Really Winning")]
	public Trigger Check1 = new Trigger();

	// Token: 0x040006B3 RID: 1715
	[Trigger(EditorName = "Winning")]
	public Trigger Check2 = new Trigger();

	// Token: 0x040006B4 RID: 1716
	[Trigger(EditorName = "Neck & Neck Winning")]
	public Trigger Check3 = new Trigger();

	// Token: 0x040006B5 RID: 1717
	[Trigger(EditorName = "Neck & Neck Losing")]
	public Trigger Check4 = new Trigger();

	// Token: 0x040006B6 RID: 1718
	[Trigger(EditorName = "Losing")]
	public Trigger Check5 = new Trigger();

	// Token: 0x040006B7 RID: 1719
	[Trigger(EditorName = "Really Losing")]
	public Trigger Check6 = new Trigger();
}
