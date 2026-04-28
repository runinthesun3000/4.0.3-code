using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000BC RID: 188
[MenuItem(Path = "Actions/Force Wheel Blur")]
public class SequenceAction_ForceWheelBlur : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056A RID: 1386 RVA: 0x00021F80 File Offset: 0x00020180
	[Entry]
	public void ForceWheelBlurOn()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_ON);
		this.Out.Invoke();
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x00021F94 File Offset: 0x00020194
	[Entry]
	public void ForceWheelBlurOff()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_OFF);
		this.Out.Invoke();
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x00021FA8 File Offset: 0x000201A8
	[Entry]
	public void ForceWheelBlurNone()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.NONE);
		this.Out.Invoke();
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00021FBC File Offset: 0x000201BC
	private void ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE wheelBlurState)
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
		this._carController.WheelBlurState = wheelBlurState;
	}

	// Token: 0x04000504 RID: 1284
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x04000505 RID: 1285
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000506 RID: 1286
	private CarController _carController;
}
