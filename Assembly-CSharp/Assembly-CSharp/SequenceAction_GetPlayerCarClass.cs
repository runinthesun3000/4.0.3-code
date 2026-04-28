using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C0 RID: 192
[MenuItem(Path = "Actions/Get Player Car Class")]
public class SequenceAction_GetPlayerCarClass : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000575 RID: 1397 RVA: 0x00022228 File Offset: 0x00020428
	[Entry]
	public void In()
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		if (car != null)
		{
			this._class.Value = (float)car.recipe.CarClass;
			this.Out.Invoke();
		}
		else
		{
			Debug.LogWarning("Car record not found! This can happen if we were disconnected - do nothing until we log back in again", new object[0]);
		}
	}

	// Token: 0x04000512 RID: 1298
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _class = new Variable();

	// Token: 0x04000513 RID: 1299
	[Trigger]
	public Trigger Out = new Trigger();
}
