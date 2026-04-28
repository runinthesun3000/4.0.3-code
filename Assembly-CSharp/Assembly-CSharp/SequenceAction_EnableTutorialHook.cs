using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[MenuItem(Path = "Actions/EnableTutorialHook")]
public class SequenceAction_EnableTutorialHook : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000557 RID: 1367 RVA: 0x00021B94 File Offset: 0x0001FD94
	[Entry]
	public void Process()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		parameters.alpha = this.alpha;
		parameters.toggleCollidersRecursively = this.toggleCollidersRecursively;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("EnableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("DisableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00021C18 File Offset: 0x0001FE18
	[Entry]
	public void Glow()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("TutorialHookEnableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("TutorialHookDisableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004F0 RID: 1264
	[Property]
	public bool Enable;

	// Token: 0x040004F1 RID: 1265
	[Property]
	public string TutorialId;

	// Token: 0x040004F2 RID: 1266
	[Property]
	public float alpha;

	// Token: 0x040004F3 RID: 1267
	[Property]
	public bool toggleCollidersRecursively;

	// Token: 0x040004F4 RID: 1268
	[Trigger]
	public Trigger Finished = new Trigger();
}
