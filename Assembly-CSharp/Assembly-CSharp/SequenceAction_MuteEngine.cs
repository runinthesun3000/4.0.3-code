using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D7 RID: 215
[MenuItem(Path = "Actions/Mute Engine")]
public class SequenceAction_MuteEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005E7 RID: 1511 RVA: 0x00024464 File Offset: 0x00022664
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineSoundOn(false);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x000244A8 File Offset: 0x000226A8
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x0400055F RID: 1375
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x04000560 RID: 1376
	private CarEngine _carEngine;
}
