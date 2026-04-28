using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EF RID: 239
[MenuItem(Path = "Actions/Set Camera Far")]
public class SequenceAction_SetCameraFar : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600062E RID: 1582 RVA: 0x00026340 File Offset: 0x00024540
	[Entry]
	public void SetCameraFar()
	{
		if (this._cameraName != null)
		{
			GameObject gameObject = GameObject.Find(this._cameraName);
			if (gameObject != null)
			{
				Camera camera = gameObject.camera;
				if (camera != null)
				{
					camera.far = this._farValue;
				}
				else
				{
					global::EB.Debug.LogWarning("NO CAMERA FOUND ON OBJECT: " + this._cameraName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("CANNOT FIND OBJECT: " + this._cameraName, new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("PLEASE ENTER CAMERA NAME ON SEQUENCEACTION_SETCAMERAFAR", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005B2 RID: 1458
	[Property]
	public string _cameraName = string.Empty;

	// Token: 0x040005B3 RID: 1459
	[Property]
	public float _farValue = 150f;

	// Token: 0x040005B4 RID: 1460
	[Trigger]
	public Trigger Finished = new Trigger();
}
