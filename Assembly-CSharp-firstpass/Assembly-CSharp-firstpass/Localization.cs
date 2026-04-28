using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000237 RID: 567
[AddComponentMenu("NGUI/Internal/Localization")]
public class Localization : MonoBehaviour
{
	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06001048 RID: 4168 RVA: 0x00047E00 File Offset: 0x00046000
	public static Localization instance
	{
		get
		{
			if (Localization.mInstance == null)
			{
				Localization.mInstance = global::UnityEngine.Object.FindObjectOfType(typeof(Localization)) as Localization;
				if (Localization.mInstance == null)
				{
					GameObject gameObject = new GameObject("_Localization");
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Localization.mInstance = gameObject.AddComponent<Localization>();
				}
			}
			return Localization.mInstance;
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06001049 RID: 4169 RVA: 0x00047E68 File Offset: 0x00046068
	// (set) Token: 0x0600104A RID: 4170 RVA: 0x00047E70 File Offset: 0x00046070
	public string currentLanguage
	{
		get
		{
			return this.mLanguage;
		}
		set
		{
			if (this.mLanguage != value)
			{
				this.startingLanguage = value;
				if (!string.IsNullOrEmpty(value))
				{
					if (this.languages != null)
					{
						int i = 0;
						int num = this.languages.Length;
						while (i < num)
						{
							TextAsset textAsset = this.languages[i];
							if (textAsset != null && textAsset.name == value)
							{
								this.Load(textAsset);
								return;
							}
							i++;
						}
					}
					TextAsset textAsset2 = Resources.Load(value, typeof(TextAsset)) as TextAsset;
					if (textAsset2 != null)
					{
						this.Load(textAsset2);
						return;
					}
				}
				this.mDictionary.Clear();
				PlayerPrefs.DeleteKey("Language");
			}
		}
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00047F34 File Offset: 0x00046134
	private void Awake()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.currentLanguage = PlayerPrefs.GetString("Language", this.startingLanguage);
			if (string.IsNullOrEmpty(this.mLanguage) && this.languages != null && this.languages.Length > 0)
			{
				this.currentLanguage = this.languages[0].name;
			}
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00047FC4 File Offset: 0x000461C4
	private void OnEnable()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
		}
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00047FDC File Offset: 0x000461DC
	private void OnDestroy()
	{
		if (Localization.mInstance == this)
		{
			Localization.mInstance = null;
		}
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00047FF4 File Offset: 0x000461F4
	private void Load(TextAsset asset)
	{
		this.mLanguage = asset.name;
		PlayerPrefs.SetString("Language", this.mLanguage);
		ByteReader byteReader = new ByteReader(asset);
		this.mDictionary = byteReader.ReadDictionary();
		UIRoot.Broadcast("OnLocalize", this);
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x0004803C File Offset: 0x0004623C
	public string Get(string key)
	{
		string text;
		if (this.mDictionary.TryGetValue(key + " Mobile", out text))
		{
			return text;
		}
		return (!this.mDictionary.TryGetValue(key, out text)) ? key : text;
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00048084 File Offset: 0x00046284
	public static string Localize(string key)
	{
		return (!(Localization.instance != null)) ? key : Localization.instance.Get(key);
	}

	// Token: 0x04000A07 RID: 2567
	private static Localization mInstance;

	// Token: 0x04000A08 RID: 2568
	public string startingLanguage = "English";

	// Token: 0x04000A09 RID: 2569
	public TextAsset[] languages;

	// Token: 0x04000A0A RID: 2570
	private Dictionary<string, string> mDictionary = new Dictionary<string, string>();

	// Token: 0x04000A0B RID: 2571
	private string mLanguage;
}
