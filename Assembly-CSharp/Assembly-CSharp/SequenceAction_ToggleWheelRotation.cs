using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000118 RID: 280
[MenuItem(Path = "Actions/Toggle Wheel Rotation")]
public class SequenceAction_ToggleWheelRotation : EB.Sequence.Runtime.Action
{
	// Token: 0x060006A1 RID: 1697 RVA: 0x00028390 File Offset: 0x00026590
	[Entry]
	public void DisableFrontWheelRotation()
	{
		this.ToggleWheelRotation(false);
		this.Out.Invoke();
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x000283A4 File Offset: 0x000265A4
	[Entry]
	public void EnableFrontWheelRotation()
	{
		this.ToggleWheelRotation(true);
		this.Out.Invoke();
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x000283B8 File Offset: 0x000265B8
	private void ToggleWheelRotation(bool enable)
	{
		if (this._carEngine == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carEngine = gameObject.GetComponent<CarEngine>();
			}
		}
		if (this._carEngine == null)
		{
			return;
		}
		this._carEngine.ToggleFrontWheelRotation(enable);
	}

	// Token: 0x04000637 RID: 1591
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x04000638 RID: 1592
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000639 RID: 1593
	private CarEngine _carEngine;
}
