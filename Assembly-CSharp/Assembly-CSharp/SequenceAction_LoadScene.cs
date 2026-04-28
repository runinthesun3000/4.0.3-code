using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D1 RID: 209
[MenuItem(Path = "Actions/Load Scene")]
public class SequenceAction_LoadScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005D8 RID: 1496 RVA: 0x000242AC File Offset: 0x000224AC
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x000242C0 File Offset: 0x000224C0
	private IEnumerator LoadAsync()
	{
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(this.LevelName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(this.LevelName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x04000555 RID: 1365
	[Property]
	public string LevelName = string.Empty;

	// Token: 0x04000556 RID: 1366
	[Property]
	public bool Additive;

	// Token: 0x04000557 RID: 1367
	[Property]
	public bool Async;

	// Token: 0x04000558 RID: 1368
	[Trigger]
	public Trigger Finished = new Trigger();
}
