using System;
using EB;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class AudioJukeboxSequenced : MonoBehaviour
{
	// Token: 0x060001D4 RID: 468 RVA: 0x0000AED0 File Offset: 0x000090D0
	public void Awake()
	{
		GlobalSettings.SetUpGlobalGameSettingsGameObject();
		this.m_AudioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitter.m_PlayAtStart = false;
		this.m_AudioEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this.m_Timer = new Timer(0f, true);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000AF1C File Offset: 0x0000911C
	public void Start()
	{
		if (this.m_IsForMusic)
		{
			bool flag = AudioControl.MusicLevel <= 0f;
			Messenger<bool>.Broadcast(GlobalSettings.GetGlobalSettingsGameObject(), "GetIsMusicMuted", ref flag);
			this.Mute(flag);
		}
		this.Restart();
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000AF64 File Offset: 0x00009164
	public void OnEnable()
	{
		global::EB.Debug.Log("Adding audiojukebox callbacks.", new object[0]);
		Messenger.AddListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger.AddListener(base.gameObject, "AudioJukeboxAdvance", new Callback(this.OnAudioJukeboxAdvance));
		Messenger<bool, bool>.AddListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000AFD8 File Offset: 0x000091D8
	public void OnDisable()
	{
		global::EB.Debug.Log("Removing audiojukebox callbacks.", new object[0]);
		Messenger.RemoveListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger.RemoveListener(base.gameObject, "AudioJukeboxAdvance", new Callback(this.OnAudioJukeboxAdvance));
		Messenger<bool, bool>.RemoveListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000B04C File Offset: 0x0000924C
	public void Update()
	{
		if (!this.m_Timer.GetIsElapsed())
		{
			this.m_Timer.Update();
			if (this.m_Timer.GetIsElapsed())
			{
				this.Advance();
			}
		}
		else if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length && !this.m_AudioEmitter.GetIsPlaying(this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_AudioEvent))
		{
			this.Advance();
		}
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000B0CC File Offset: 0x000092CC
	private void OnRestart()
	{
		this.Restart();
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000B0D4 File Offset: 0x000092D4
	private void OnAudioJukeboxAdvance()
	{
		this.Advance();
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000B0DC File Offset: 0x000092DC
	private void OnMuteAudioJukebox(ref bool DoMute, ref bool OnlyIfIsForMusic)
	{
		if (!OnlyIfIsForMusic || this.m_IsForMusic)
		{
			this.Mute(DoMute);
		}
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000B0F8 File Offset: 0x000092F8
	private void Restart()
	{
		int nextNodeIndex = this.GetNextNodeIndex(-1);
		if (nextNodeIndex != this.m_CurrentAudioJukeboxSequenceNodeIndex)
		{
			this.m_CurrentAudioJukeboxSequenceNodeIndex = -1;
			this.Advance();
		}
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000B128 File Offset: 0x00009328
	private void Mute(bool DoMute)
	{
		this.m_AudioEmitter.Mute(DoMute);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000B138 File Offset: 0x00009338
	private int GetNextNodeIndex(int CurrentNodeIndex)
	{
		do
		{
			CurrentNodeIndex++;
		}
		while (CurrentNodeIndex < this.m_AudioJukeboxSequenceNodes.Length && null == this.m_AudioJukeboxSequenceNodes[CurrentNodeIndex].m_AudioEvent);
		return CurrentNodeIndex;
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000B174 File Offset: 0x00009374
	private void Advance()
	{
		if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length)
		{
			this.m_CurrentAudioJukeboxSequenceNodeIndex = this.GetNextNodeIndex(this.m_CurrentAudioJukeboxSequenceNodeIndex);
			if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length)
			{
				this.m_AudioEmitter.m_AudioEvent = this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_AudioEvent;
				this.m_Timer.Elapse();
				if (this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_Duration > 0f)
				{
					this.m_Timer.SetLength(this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_Duration);
					this.m_Timer.Reset();
				}
				this.m_AudioEmitter.Stop(false, true);
				this.m_AudioEmitter.Play();
			}
		}
	}

	// Token: 0x04000166 RID: 358
	public AudioJukeboxSequenced.AudioJukeboxSequenceNode[] m_AudioJukeboxSequenceNodes;

	// Token: 0x04000167 RID: 359
	public bool m_IsForMusic = true;

	// Token: 0x04000168 RID: 360
	private AudioEmitter m_AudioEmitter;

	// Token: 0x04000169 RID: 361
	private int m_CurrentAudioJukeboxSequenceNodeIndex = -1;

	// Token: 0x0400016A RID: 362
	private Timer m_Timer;

	// Token: 0x02000031 RID: 49
	[global::System.Serializable]
	public class AudioJukeboxSequenceNode
	{
		// Token: 0x0400016B RID: 363
		public AudioEvent m_AudioEvent;

		// Token: 0x0400016C RID: 364
		public float m_Duration;
	}
}
