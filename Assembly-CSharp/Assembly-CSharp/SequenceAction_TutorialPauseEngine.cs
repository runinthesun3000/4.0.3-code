using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011C RID: 284
[MenuItem(Path = "Actions/Tutorial Pause Engine")]
public class SequenceAction_TutorialPauseEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006AF RID: 1711 RVA: 0x00028E78 File Offset: 0x00027078
	[Entry]
	public void EngineOn()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineOn(true);
		this.EngineIsOn.Invoke();
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x00028EC4 File Offset: 0x000270C4
	[Entry]
	public void EngineOff()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			global::EB.Debug.LogWarning("Car Engine is NULL", new object[0]);
			return;
		}
		this._carEngine.ToggleEngineOn(false);
		this.EngineIsOff.Invoke();
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x00028F10 File Offset: 0x00027110
	private void Initialize()
	{
		if (this.CarGameObject.Value == null)
		{
			return;
		}
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x04000655 RID: 1621
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x04000656 RID: 1622
	private CarEngine _carEngine;

	// Token: 0x04000657 RID: 1623
	[Trigger(EditorName = "Engine Off")]
	public Trigger EngineIsOff = new Trigger();

	// Token: 0x04000658 RID: 1624
	[Trigger(EditorName = "Engine On")]
	public Trigger EngineIsOn = new Trigger();
}
