using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[MenuItem(Path = "Actions/Set Engine Volume")]
public class SequenceAction_SetEngineVolume : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600055A RID: 1370 RVA: 0x00021CA4 File Offset: 0x0001FEA4
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.GeneralModulateEngineVolume = this._volumeFactor;
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x00021CE0 File Offset: 0x0001FEE0
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x040004F5 RID: 1269
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x040004F6 RID: 1270
	[Property]
	public float _volumeFactor = 1f;

	// Token: 0x040004F7 RID: 1271
	private CarEngine _carEngine;
}
