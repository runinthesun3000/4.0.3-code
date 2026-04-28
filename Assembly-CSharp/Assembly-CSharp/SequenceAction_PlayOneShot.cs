using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E5 RID: 229
[MenuItem(Path = "Actions/Play One Shot Audio")]
public class SequenceAction_PlayOneShot : EB.Sequence.Runtime.Action
{
	// Token: 0x0600060A RID: 1546 RVA: 0x00025290 File Offset: 0x00023490
	[Entry]
	public void Play()
	{
		if (this._audioEvent != null && this._audioEvent.GetComponent<AudioEvent>() != null)
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			if (component.m_Loop)
			{
				this._audioEmitter = AudioBridge.PlayLooping(component);
			}
			else
			{
				AudioBridge.Play(component);
				this.Finished.Invoke();
			}
		}
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00025300 File Offset: 0x00023500
	[Entry]
	public void Stop()
	{
		if (this._audioEmitter != null)
		{
			this._audioEmitter.Stop(false, false);
			global::UnityEngine.Object.Destroy(this._audioEmitter);
			this.Finished.Invoke();
		}
	}

	// Token: 0x04000583 RID: 1411
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000584 RID: 1412
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x04000585 RID: 1413
	private AudioEmitter _audioEmitter;
}
