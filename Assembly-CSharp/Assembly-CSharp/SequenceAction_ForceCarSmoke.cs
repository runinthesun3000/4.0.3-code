using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000BB RID: 187
[MenuItem(Path = "Actions/Force Car Smoke")]
public class SequenceAction_ForceCarSmoke : EB.Sequence.Runtime.Action
{
	// Token: 0x06000566 RID: 1382 RVA: 0x00021ED0 File Offset: 0x000200D0
	[Entry]
	public void SmokeOn()
	{
		this.ToggleSmoke(true);
		this.Out.Invoke();
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00021EE4 File Offset: 0x000200E4
	[Entry]
	public void SmokeOff()
	{
		this.ToggleSmoke(false);
		this.Out.Invoke();
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x00021EF8 File Offset: 0x000200F8
	private void ToggleSmoke(bool enable)
	{
		if (this._carController == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carController = gameObject.GetComponent<CarController>();
			}
		}
		if (this._carController == null)
		{
			return;
		}
		this._carController.ForceSmokeOn = enable;
	}

	// Token: 0x04000501 RID: 1281
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x04000502 RID: 1282
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000503 RID: 1283
	private CarController _carController;
}
