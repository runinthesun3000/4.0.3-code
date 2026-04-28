using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010A RID: 266
[MenuItem(Path = "Actions/Toggle Car Engine")]
public class SequenceAction_ToggleEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000674 RID: 1652 RVA: 0x00027784 File Offset: 0x00025984
	[Entry]
	public void TurnEngineOn()
	{
		this.ToggleEngine((GameObject)this._AiCar.Value, true);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, true);
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x000277C0 File Offset: 0x000259C0
	[Entry]
	public void TurnEngineOff()
	{
		global::EB.Debug.Log("TURNING ENGINE OFF", new object[0]);
		this.ToggleEngine((GameObject)this._AiCar.Value, false);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, false);
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0002780C File Offset: 0x00025A0C
	private void ToggleEngine(GameObject carObj, bool turnEngineOn)
	{
		if (carObj == null)
		{
			return;
		}
		CarEngine component = carObj.GetComponent<CarEngine>();
		if (component != null)
		{
			component.ToggleEngineOn(turnEngineOn);
		}
	}

	// Token: 0x04000608 RID: 1544
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x04000609 RID: 1545
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;
}
