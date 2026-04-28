using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000108 RID: 264
[MenuItem(Path = "Actions/Toggle Camera")]
public class SequenceAction_ToggleCamera : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600066D RID: 1645 RVA: 0x00027678 File Offset: 0x00025878
	[Entry]
	public void Enable()
	{
		this.ToggleCamera(true);
		this.Out.Invoke();
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0002768C File Offset: 0x0002588C
	[Entry]
	public void Disable()
	{
		this.ToggleCamera(false);
		this.Out.Invoke();
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x000276A0 File Offset: 0x000258A0
	private void ToggleCamera(bool enable)
	{
		if (this._camera == null)
		{
			this._camera = GameObject.Find(this.CameraObjectName);
		}
		if (this._camera == null)
		{
			global::EB.Debug.LogError("Camera couldn't be found: " + this.CameraObjectName, new object[0]);
		}
		else
		{
			this._camera.camera.enabled = enable;
		}
	}

	// Token: 0x04000603 RID: 1539
	[Property]
	public string CameraObjectName;

	// Token: 0x04000604 RID: 1540
	private GameObject _camera;

	// Token: 0x04000605 RID: 1541
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
