using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000113 RID: 275
[MenuItem(Path = "Actions/Toggle Scene GameObject")]
public class SequenceAction_ToggleSceneGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600068F RID: 1679 RVA: 0x00027E68 File Offset: 0x00026068
	[Entry]
	public void Enable()
	{
		this.ToggleGameObj(true);
		this.Finished.Invoke();
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x00027E7C File Offset: 0x0002607C
	[Entry]
	public void Disable()
	{
		this.ToggleGameObj(false);
		this.Finished.Invoke();
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x00027E90 File Offset: 0x00026090
	private void ToggleGameObj(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find(this._parentGameObjName), this._gameObjName);
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(enable);
		}
	}

	// Token: 0x0400061D RID: 1565
	[Property]
	public string _gameObjName = string.Empty;

	// Token: 0x0400061E RID: 1566
	[Property]
	public string _parentGameObjName = string.Empty;

	// Token: 0x0400061F RID: 1567
	[Trigger]
	public Trigger Finished = new Trigger();
}
