using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C2 RID: 194
[MenuItem(Path = "Actions/Get Races Played By Class")]
public class SequenceAction_GetRacesPlayedByClass : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000579 RID: 1401 RVA: 0x00022340 File Offset: 0x00020540
	[Entry]
	public void In()
	{
		if (Profile.Instance != null)
		{
			float racesPlayedByClass = Profile.Instance.GetRacesPlayedByClass((MapManager.Class)this._mapClass);
			Debug.LogWarning("Races played in class {0} == {1}", new object[]
			{
				(MapManager.Class)this._mapClass,
				racesPlayedByClass
			});
			this._racesPlayed.Value = racesPlayedByClass;
		}
		this.Out.Invoke();
	}

	// Token: 0x04000517 RID: 1303
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x04000518 RID: 1304
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _racesPlayed = new Variable();

	// Token: 0x04000519 RID: 1305
	[Trigger]
	public Trigger Out = new Trigger();
}
