using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002DD RID: 733
public class SelectLanguageUI : MonoBehaviour
{
	// Token: 0x060015C7 RID: 5575 RVA: 0x000942BC File Offset: 0x000924BC
	private void Start()
	{
		LanguageItem[] componentsInChildren = base.gameObject.GetComponentsInChildren<LanguageItem>();
		foreach (LanguageItem languageItem in componentsInChildren)
		{
			this._languageItemList[languageItem._language] = languageItem;
		}
		Language language = ((Profile.Instance.Language != Language.Unknown) ? Profile.Instance.Language : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		this._languageItemList[language].Select();
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x00094338 File Offset: 0x00092538
	private void OnContinue()
	{
		if (Profile.Instance.Language != this._curSelectedLanguage)
		{
			Language language = Profile.Instance.Language;
			Profile.Instance.Language = this._curSelectedLanguage;
			Localizer.Clear();
			Localizer.LoadAllFromResources(this._curSelectedLanguage, true);
			NameDB.Initialize();
			if (language == Language.Unknown)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			}
			else
			{
				ScreenManager.Instance.CloseAllScreens();
				Setup.Instance.LoadMainScene();
			}
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			if (ScreenManager.Instance.GetScreen("OptionsUI") != null)
			{
				ScreenManager.Instance.CloseScreen();
			}
		}
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x00094408 File Offset: 0x00092608
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x00094414 File Offset: 0x00092614
	private void OnLanguageItemClicked(Language selectedLanguage)
	{
		global::EB.Debug.Log("New Language Selected: " + selectedLanguage, new object[0]);
		this._curSelectedLanguage = selectedLanguage;
	}

	// Token: 0x04001605 RID: 5637
	private Language _curSelectedLanguage = Language.English;

	// Token: 0x04001606 RID: 5638
	private Dictionary<Language, LanguageItem> _languageItemList = new Dictionary<Language, LanguageItem>();
}
