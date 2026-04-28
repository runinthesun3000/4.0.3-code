using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[MenuItem(Path = "Actions/Set Player Mode")]
public class SequenceAction_SetPlayerMode : EB.Sequence.Runtime.Action
{
	// Token: 0x0600063C RID: 1596 RVA: 0x00026688 File Offset: 0x00024888
	[Entry]
	public void SetShiftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.SHIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x000266D4 File Offset: 0x000248D4
	[Entry]
	public void SetDriftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.DRIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x040005C6 RID: 1478
	[Trigger(EditorName = "Out")]
	public Trigger Check1 = new Trigger();
}
