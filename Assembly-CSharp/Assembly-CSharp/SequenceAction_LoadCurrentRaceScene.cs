using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CE RID: 206
[MenuItem(Path = "Actions/Load Current Race Scene")]
public class SequenceAction_LoadCurrentRaceScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005D1 RID: 1489 RVA: 0x00024204 File Offset: 0x00022404
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x00024218 File Offset: 0x00022418
	private IEnumerator LoadAsync()
	{
		string sceneName = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).sceneName;
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(sceneName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(sceneName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x04000550 RID: 1360
	[Property]
	public bool Additive;

	// Token: 0x04000551 RID: 1361
	[Property]
	public bool Async;

	// Token: 0x04000552 RID: 1362
	[Trigger]
	public Trigger Finished = new Trigger();
}
