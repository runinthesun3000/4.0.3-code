using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000157 RID: 343
[MenuItem(Path = "Conditions/Tutorial Throttle In Green Zone")]
public class SequenceCondition_TutorialThrottleInGreenZone : Condition
{
	// Token: 0x0600073B RID: 1851 RVA: 0x0002B704 File Offset: 0x00029904
	public override bool Update()
	{
		if (this.ThrottleInGreenZone())
		{
			this.InGreenZone.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x0002B734 File Offset: 0x00029934
	private bool ThrottleInGreenZone()
	{
		if (this._playerController == null)
		{
			this.Initialize();
			return false;
		}
		if (this._playerController.DriftThrottleInGreenZone)
		{
			this._totalTimeInGreenZone += Time.deltaTime;
			if (this._totalTimeInGreenZone >= this.TimeToStayInGreenZone)
			{
				this._totalTimeInGreenZone = 0f;
				return true;
			}
		}
		else
		{
			this._totalTimeInGreenZone = 0f;
		}
		return false;
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0002B7AC File Offset: 0x000299AC
	private void Initialize()
	{
		if (this._playerController != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerController = gameObject.GetComponentInChildren<PlayerController>();
		}
	}

	// Token: 0x04000729 RID: 1833
	[Trigger(EditorName = "In Green Zone")]
	public Trigger InGreenZone = new Trigger();

	// Token: 0x0400072A RID: 1834
	[Property]
	public float TimeToStayInGreenZone;

	// Token: 0x0400072B RID: 1835
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x0400072C RID: 1836
	private PlayerController _playerController;

	// Token: 0x0400072D RID: 1837
	private float _totalTimeInGreenZone;
}
