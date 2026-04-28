using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B0 RID: 176
[MenuItem(Path = "Actions/Debug Log")]
public class SequenceAction_DebugLog : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000548 RID: 1352 RVA: 0x000217DC File Offset: 0x0001F9DC
	[Entry]
	public void Log()
	{
		Debug.Log(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x000217FC File Offset: 0x0001F9FC
	[Entry]
	public void LogWarning()
	{
		Debug.LogWarning(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x0002181C File Offset: 0x0001FA1C
	[Entry]
	public void LogError()
	{
		Debug.LogError(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x040004E4 RID: 1252
	[Property]
	public string _debugMessage = string.Empty;

	// Token: 0x040004E5 RID: 1253
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
