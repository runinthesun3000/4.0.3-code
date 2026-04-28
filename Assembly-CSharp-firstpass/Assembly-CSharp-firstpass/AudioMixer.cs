using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class AudioMixer : MonoBehaviour
{
	// Token: 0x060001FC RID: 508 RVA: 0x0000B524 File Offset: 0x00009724
	public static void SetUpAudioMixerGameObject()
	{
		if (null == AudioMixer.s_AudioMixerGameObject)
		{
			AudioMixer.s_AudioMixerGameObject = new GameObject("AudioMixer");
			AudioMixer.s_AudioMixerGameObject.AddComponent<Persistent>();
			AudioMixer audioMixer = AudioMixer.s_AudioMixerGameObject.AddComponent<AudioMixer>();
			audioMixer.RegisterMessageHandlers();
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000B56C File Offset: 0x0000976C
	public static GameObject GetAudioMixerGameObject()
	{
		if (null == AudioMixer.s_AudioMixerGameObject)
		{
			AudioMixer.SetUpAudioMixerGameObject();
		}
		return AudioMixer.s_AudioMixerGameObject;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000B588 File Offset: 0x00009788
	public static bool Exists()
	{
		return null != AudioMixer.s_AudioMixerGameObject;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000B598 File Offset: 0x00009798
	public void OnDestroy()
	{
		List<AudioMix> list = new List<AudioMix>(this.m_AudioMixes.Count);
		foreach (AudioMix audioMix in this.m_AudioMixes)
		{
			list.Add(audioMix);
		}
		foreach (AudioMix audioMix2 in list)
		{
			this.DeactivateAudioMix(audioMix2, true, false);
		}
		this.UnregisterMessageHandlers();
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000B66C File Offset: 0x0000986C
	public void Update()
	{
		this.UpdateAudioCategories();
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000B674 File Offset: 0x00009874
	public void ReapplyAudioMix(AudioMix AudioMixToReapply)
	{
		if (null != AudioMixToReapply)
		{
			this.DeactivateAudioMix(AudioMixToReapply, true, false);
			this.ActivateAudioMix(AudioMixToReapply, false);
		}
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000B694 File Offset: 0x00009894
	private void RegisterMessageHandlers()
	{
		Messenger<AudioMix>.AddListener(base.gameObject, "ActivateAudioMix", new Callback<AudioMix>(this.OnActivateAudioMix));
		Messenger<AudioMix, bool>.AddListener(base.gameObject, "DeactivateAudioMix", new Callback<AudioMix, bool>(this.OnDeactivateAudioMix));
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000B6DC File Offset: 0x000098DC
	private void UnregisterMessageHandlers()
	{
		Messenger<AudioMix>.RemoveListener(base.gameObject, "ActivateAudioMix", new Callback<AudioMix>(this.OnActivateAudioMix));
		Messenger<AudioMix, bool>.RemoveListener(base.gameObject, "DeactivateAudioMix", new Callback<AudioMix, bool>(this.OnDeactivateAudioMix));
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000B724 File Offset: 0x00009924
	private void OnActivateAudioMix(ref AudioMix AudioMixToActivate)
	{
		this.ActivateAudioMix(AudioMixToActivate, true);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000B730 File Offset: 0x00009930
	private void OnDeactivateAudioMix(ref AudioMix AudioMixToDeactivate, ref bool Force)
	{
		this.DeactivateAudioMix(AudioMixToDeactivate, Force, true);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000B740 File Offset: 0x00009940
	private void RegisterAudioCategory(AudioCategory AudioCategoryToRegister)
	{
		if (!this.m_AudioCategoryTrackers.ContainsKey(AudioCategoryToRegister))
		{
			this.m_AudioCategoryTrackers.Add(AudioCategoryToRegister, null);
		}
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000B760 File Offset: 0x00009960
	private void RegisterAudioMix(AudioMix AudioMixToRegister)
	{
		if (null != AudioMixToRegister && !this.m_AudioMixes.Contains(AudioMixToRegister))
		{
			this.m_AudioMixes.Add(AudioMixToRegister);
			foreach (AudioCategory audioCategory in AudioMixToRegister.m_AudioCategories)
			{
				this.RegisterAudioCategory(audioCategory);
			}
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000B7BC File Offset: 0x000099BC
	private void UnregisterAudioMix(AudioMix AudioMixToUnregister)
	{
		if (null != AudioMixToUnregister)
		{
			this.m_AudioMixes.Remove(AudioMixToUnregister);
		}
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000B7D8 File Offset: 0x000099D8
	private void ActivateAudioMix(AudioMix AudioMixToActivate, bool UseTransitionTime)
	{
		this.RegisterAudioMix(AudioMixToActivate);
		if (null != AudioMixToActivate)
		{
			bool isActive = AudioMixToActivate.GetIsActive();
			AudioMixToActivate.Activate();
			if (!isActive && AudioMixToActivate.GetIsActive())
			{
				float num = ((!UseTransitionTime) ? 0f : AudioMixToActivate.m_FadeInTime);
				foreach (AudioCategory audioCategory in AudioMixToActivate.m_AudioCategories)
				{
					AudioMix audioMix = this.m_AudioCategoryTrackers[audioCategory];
					if (null == audioMix || AudioMixToActivate.m_Priority < audioMix.m_Priority)
					{
						audioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(AudioMixToActivate.m_VolumeDB), num);
						this.m_AudioCategoryTrackers[audioCategory] = AudioMixToActivate;
					}
				}
			}
		}
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000B8A0 File Offset: 0x00009AA0
	private void DeactivateAudioMix(AudioMix AudioMixToDeactivate, bool Force, bool UseTransitionTime)
	{
		if (null != AudioMixToDeactivate)
		{
			bool isActive = AudioMixToDeactivate.GetIsActive();
			AudioMixToDeactivate.Deactivate(Force);
			if (isActive && !AudioMixToDeactivate.GetIsActive())
			{
				float num = ((!UseTransitionTime) ? 0f : AudioMixToDeactivate.m_FadeOutTime);
				List<AudioCategory> list = new List<AudioCategory>();
				foreach (KeyValuePair<AudioCategory, AudioMix> keyValuePair in this.m_AudioCategoryTrackers)
				{
					if (keyValuePair.Value == AudioMixToDeactivate)
					{
						list.Add(keyValuePair.Key);
					}
				}
				foreach (AudioCategory audioCategory in list)
				{
					this.RemoveAudioMixForAudioCategory(audioCategory, num);
				}
				this.UnregisterAudioMix(AudioMixToDeactivate);
			}
		}
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000B9C4 File Offset: 0x00009BC4
	private void RemoveAudioMixForAudioCategory(AudioCategory TargetAudioCategory, float TransitionTime)
	{
		AudioMix highestPriorityActiveAudioMixForAudioCategory = this.GetHighestPriorityActiveAudioMixForAudioCategory(TargetAudioCategory);
		if (null != highestPriorityActiveAudioMixForAudioCategory)
		{
			TargetAudioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(highestPriorityActiveAudioMixForAudioCategory.m_VolumeDB), TransitionTime);
		}
		else
		{
			TargetAudioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(TargetAudioCategory.m_VolumeDB), TransitionTime);
		}
		this.m_AudioCategoryTrackers[TargetAudioCategory] = highestPriorityActiveAudioMixForAudioCategory;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000BA1C File Offset: 0x00009C1C
	private AudioMix GetHighestPriorityActiveAudioMixForAudioCategory(AudioCategory TargetAudioCategory)
	{
		AudioMix audioMix = null;
		foreach (AudioMix audioMix2 in this.m_AudioMixes)
		{
			if (audioMix2.GetIsActive())
			{
				foreach (AudioCategory audioCategory in audioMix2.m_AudioCategories)
				{
					if (audioCategory == TargetAudioCategory)
					{
						if (null == audioMix || audioMix2.m_Priority < audioMix.m_Priority)
						{
							audioMix = audioMix2;
						}
						break;
					}
				}
			}
		}
		return audioMix;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000BAE0 File Offset: 0x00009CE0
	private void UpdateAudioCategories()
	{
		foreach (KeyValuePair<AudioCategory, AudioMix> keyValuePair in this.m_AudioCategoryTrackers)
		{
			keyValuePair.Key.UpdateLerpers(Time.deltaTime);
		}
	}

	// Token: 0x04000177 RID: 375
	private const string s_GameObjectName = "AudioMixer";

	// Token: 0x04000178 RID: 376
	private static GameObject s_AudioMixerGameObject;

	// Token: 0x04000179 RID: 377
	private List<AudioMix> m_AudioMixes = new List<AudioMix>();

	// Token: 0x0400017A RID: 378
	private Dictionary<AudioCategory, AudioMix> m_AudioCategoryTrackers = new Dictionary<AudioCategory, AudioMix>();
}
