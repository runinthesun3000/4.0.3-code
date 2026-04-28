using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[MenuItem(Path = "Actions/PLayMusic")]
public class SequenceAction_PlayMusic : EB.Sequence.Runtime.Action
{
	// Token: 0x06000608 RID: 1544 RVA: 0x0002521C File Offset: 0x0002341C
	[Entry]
	public void Play()
	{
		if (this._audioEvent == null || this._audioEvent.GetComponent<AudioEvent>() == null)
		{
			Messenger.BroadcastToAllListeners("SetAudioJukeboxAudioEventNull");
		}
		else
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			Messenger<AudioEvent>.BroadcastToAllListeners("SetAudioJukeboxAudioEvent", ref component);
		}
	}

	// Token: 0x04000581 RID: 1409
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000582 RID: 1410
	[Trigger]
	public Trigger Finished = new Trigger();
}
