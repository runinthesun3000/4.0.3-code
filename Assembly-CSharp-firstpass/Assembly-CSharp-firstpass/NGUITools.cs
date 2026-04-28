using System;
using System.Collections.Generic;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x0200023A RID: 570
public static class NGUITools
{
	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06001077 RID: 4215 RVA: 0x0004927C File Offset: 0x0004747C
	// (set) Token: 0x06001078 RID: 4216 RVA: 0x000492A8 File Offset: 0x000474A8
	public static float soundVolume
	{
		get
		{
			if (!NGUITools.mLoaded)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = PlayerPrefs.GetFloat("Sound", 1f);
			}
			return NGUITools.mGlobalVolume;
		}
		set
		{
			if (NGUITools.mGlobalVolume != value)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = value;
				PlayerPrefs.SetFloat("Sound", value);
			}
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06001079 RID: 4217 RVA: 0x000492D8 File Offset: 0x000474D8
	public static bool fileAccess
	{
		get
		{
			return Application.platform != RuntimePlatform.WindowsWebPlayer && Application.platform != RuntimePlatform.OSXWebPlayer;
		}
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x000492F4 File Offset: 0x000474F4
	public static AudioSource PlaySound(AudioClip clip)
	{
		return NGUITools.PlaySound(clip, 1f, 1f);
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00049308 File Offset: 0x00047508
	public static AudioSource PlaySound(AudioClip clip, float volume)
	{
		return NGUITools.PlaySound(clip, volume, 1f);
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x00049318 File Offset: 0x00047518
	public static AudioSource PlaySound(AudioClip clip, float volume, float pitch)
	{
		volume *= NGUITools.soundVolume;
		if (clip != null && volume > 0.01f)
		{
			if (NGUITools.mListener == null)
			{
				NGUITools.mListener = global::UnityEngine.Object.FindObjectOfType(typeof(AudioListener)) as AudioListener;
				if (NGUITools.mListener == null)
				{
					Camera camera = Camera.main;
					if (camera == null)
					{
						camera = global::UnityEngine.Object.FindObjectOfType(typeof(Camera)) as Camera;
					}
					if (camera != null)
					{
						NGUITools.mListener = camera.gameObject.AddComponent<AudioListener>();
					}
				}
			}
			if (NGUITools.mListener != null)
			{
				AudioSource audioSource = NGUITools.mListener.audio;
				if (audioSource == null)
				{
					audioSource = NGUITools.mListener.gameObject.AddComponent<AudioSource>();
				}
				audioSource.pitch = pitch;
				audioSource.PlayOneShot(clip, volume);
				return audioSource;
			}
		}
		return null;
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x0004940C File Offset: 0x0004760C
	public static WWW OpenURL(string url)
	{
		WWW www = null;
		try
		{
			www = new WWW(url);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError(ex.Message, new object[0]);
		}
		return www;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0004945C File Offset: 0x0004765C
	public static WWW OpenURL(string url, WWWForm form)
	{
		if (form == null)
		{
			return NGUITools.OpenURL(url);
		}
		WWW www = null;
		try
		{
			www = new WWW(url, form);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError((ex == null) ? "<null>" : ex.Message, new object[0]);
		}
		return www;
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x000494CC File Offset: 0x000476CC
	public static int RandomRange(int min, int max)
	{
		if (min == max)
		{
			return min;
		}
		return global::UnityEngine.Random.Range(min, max + 1);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x000494E0 File Offset: 0x000476E0
	public static string GetHierarchy(GameObject obj)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = obj.name + "/" + text;
		}
		return "\"" + text + "\"";
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00049544 File Offset: 0x00047744
	public static Color ParseColor(string text, int offset)
	{
		int num = (NGUIMath.HexToDecimal(text[offset]) << 4) | NGUIMath.HexToDecimal(text[offset + 1]);
		int num2 = (NGUIMath.HexToDecimal(text[offset + 2]) << 4) | NGUIMath.HexToDecimal(text[offset + 3]);
		int num3 = (NGUIMath.HexToDecimal(text[offset + 4]) << 4) | NGUIMath.HexToDecimal(text[offset + 5]);
		float num4 = 0.003921569f;
		return new Color(num4 * (float)num, num4 * (float)num2, num4 * (float)num3);
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x000495C8 File Offset: 0x000477C8
	public static string EncodeColor(Color c)
	{
		int num = 16777215 & (NGUIMath.ColorToInt(c) >> 8);
		return NGUIMath.DecimalToHex(num);
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x000495EC File Offset: 0x000477EC
	public static int ParseSymbol(string text, int index, List<Color> colors, bool premultiply)
	{
		int length = text.Length;
		if (index + 2 < length)
		{
			if (text[index + 1] == '-')
			{
				if (text[index + 2] == ']')
				{
					if (colors != null && colors.Count > 1)
					{
						colors.RemoveAt(colors.Count - 1);
					}
					return 3;
				}
			}
			else if (index + 7 < length && text[index + 7] == ']')
			{
				if (colors != null)
				{
					Color color = NGUITools.ParseColor(text, index + 1);
					if (NGUITools.EncodeColor(color) != text.Substring(index + 1, 6).ToUpper())
					{
						return 0;
					}
					color.a = ((colors.Count < 1) ? 1f : colors[colors.Count - 1].a);
					if (premultiply && color.a != 1f)
					{
						color = Color.Lerp(NGUITools.mInvisible, color, color.a);
					}
					colors.Add(color);
				}
				return 8;
			}
		}
		return 0;
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00049704 File Offset: 0x00047904
	public static string StripSymbols(string text)
	{
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			int i = 0;
			int num = text.Length;
			while (i < num)
			{
				char c = text[i];
				if (c == '[')
				{
					int num2 = NGUITools.ParseSymbol(text, i, null, false);
					if (num2 > 0)
					{
						text = text.Remove(i, num2);
						num = text.Length;
						continue;
					}
				}
				i++;
			}
		}
		return text;
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x0004977C File Offset: 0x0004797C
	public static T[] FindActive<T>() where T : Component
	{
		return global::UnityEngine.Object.FindSceneObjectsOfType(typeof(T)) as T[];
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00049794 File Offset: 0x00047994
	public static Camera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		Camera[] array = NGUITools.FindActive<Camera>();
		int i = 0;
		int num2 = array.Length;
		while (i < num2)
		{
			Camera camera = array[i];
			if ((camera.cullingMask & num) != 0)
			{
				return camera;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x000497DC File Offset: 0x000479DC
	public static BoxCollider AddWidgetCollider(GameObject go)
	{
		if (go != null)
		{
			Collider component = go.GetComponent<Collider>();
			BoxCollider boxCollider = component as BoxCollider;
			if (boxCollider == null)
			{
				if (component != null)
				{
					if (Application.isPlaying)
					{
						global::UnityEngine.Object.Destroy(component);
					}
					else
					{
						global::UnityEngine.Object.DestroyImmediate(component);
					}
				}
				boxCollider = go.AddComponent<BoxCollider>();
			}
			int num = NGUITools.CalculateNextDepth(go);
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(go.transform);
			boxCollider.isTrigger = true;
			boxCollider.center = bounds.center + Vector3.back * ((float)num * 0.25f);
			boxCollider.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
			return boxCollider;
		}
		return null;
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x000498B0 File Offset: 0x00047AB0
	public static string GetName<T>() where T : Component
	{
		string text = typeof(T).ToString();
		if (text.StartsWith("UI"))
		{
			text = text.Substring(2);
		}
		else if (text.StartsWith("UnityEngine."))
		{
			text = text.Substring(12);
		}
		return text;
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00049904 File Offset: 0x00047B04
	public static GameObject AddChild(GameObject parent)
	{
		GameObject gameObject = new GameObject();
		if (parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00049964 File Offset: 0x00047B64
	public static GameObject AddChild(GameObject parent, GameObject prefab)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		if (gameObject != null && parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x000499D8 File Offset: 0x00047BD8
	public static int CalculateNextDepth(GameObject go)
	{
		int num = -1;
		UIWidget[] componentsInChildren = go.GetComponentsInChildren<UIWidget>();
		int i = 0;
		int num2 = componentsInChildren.Length;
		while (i < num2)
		{
			num = Mathf.Max(num, componentsInChildren[i].depth);
			i++;
		}
		return num + 1;
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x00049A18 File Offset: 0x00047C18
	public static T AddChild<T>(GameObject parent) where T : Component
	{
		GameObject gameObject = NGUITools.AddChild(parent);
		gameObject.name = NGUITools.GetName<T>();
		return gameObject.AddComponent<T>();
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x00049A40 File Offset: 0x00047C40
	public static T AddWidget<T>(GameObject go) where T : UIWidget
	{
		int num = NGUITools.CalculateNextDepth(go);
		T t = NGUITools.AddChild<T>(go);
		t.depth = num;
		Transform transform = t.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = new Vector3(100f, 100f, 1f);
		t.gameObject.layer = go.layer;
		return t;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00049AC0 File Offset: 0x00047CC0
	public static UISprite AddSprite(GameObject go, UIAtlas atlas, string spriteName)
	{
		UIAtlas.Sprite sprite = ((!(atlas != null)) ? null : atlas.GetSprite(spriteName));
		UISprite uisprite = ((sprite != null && !(sprite.inner == sprite.outer)) ? NGUITools.AddWidget<UISlicedSprite>(go) : NGUITools.AddWidget<UISprite>(go));
		uisprite.atlas = atlas;
		uisprite.spriteName = spriteName;
		return uisprite;
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00049B24 File Offset: 0x00047D24
	public static T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null)
		{
			return (T)((object)null);
		}
		object obj = go.GetComponent<T>();
		if (obj == null)
		{
			Transform transform = go.transform.parent;
			while (transform != null && obj == null)
			{
				obj = transform.gameObject.GetComponent<T>();
				transform = transform.parent;
			}
		}
		return (T)((object)obj);
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00049B98 File Offset: 0x00047D98
	public static void Destroy(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isPlaying)
			{
				if (obj is GameObject)
				{
					GameObject gameObject = obj as GameObject;
					gameObject.transform.parent = null;
				}
				global::UnityEngine.Object.Destroy(obj);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
		}
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00049BEC File Offset: 0x00047DEC
	public static void DestroyImmediate(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isEditor)
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00049C18 File Offset: 0x00047E18
	public static void Broadcast(string funcName)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00049C5C File Offset: 0x00047E5C
	public static void Broadcast(string funcName, object param)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00049CA0 File Offset: 0x00047EA0
	public static bool IsChild(Transform parent, Transform child)
	{
		if (parent == null || child == null)
		{
			return false;
		}
		while (child != null)
		{
			if (child == parent)
			{
				return true;
			}
			child = child.parent;
		}
		return false;
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00049CF0 File Offset: 0x00047EF0
	private static void Activate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, true);
		int i = 0;
		int childCount = t.GetChildCount();
		while (i < childCount)
		{
			Transform child = t.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				return;
			}
			i++;
		}
		int j = 0;
		int childCount2 = t.GetChildCount();
		while (j < childCount2)
		{
			Transform child2 = t.GetChild(j);
			NGUITools.Activate(child2);
			j++;
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00049D68 File Offset: 0x00047F68
	private static void Deactivate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, false);
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00049D78 File Offset: 0x00047F78
	public static void SetActive(GameObject go, bool state)
	{
		if (state)
		{
			NGUITools.Activate(go.transform);
		}
		else
		{
			NGUITools.Deactivate(go.transform);
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00049D9C File Offset: 0x00047F9C
	public static void SetActiveChildren(GameObject go, bool state)
	{
		Transform transform = go.transform;
		if (state)
		{
			int i = 0;
			int childCount = transform.GetChildCount();
			while (i < childCount)
			{
				Transform child = transform.GetChild(i);
				NGUITools.Activate(child);
				i++;
			}
		}
		else
		{
			int j = 0;
			int childCount2 = transform.GetChildCount();
			while (j < childCount2)
			{
				Transform child2 = transform.GetChild(j);
				NGUITools.Deactivate(child2);
				j++;
			}
		}
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00049E14 File Offset: 0x00048014
	public static bool GetActive(GameObject go)
	{
		return go && go.activeInHierarchy;
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x00049E2C File Offset: 0x0004802C
	public static void SetActiveSelf(GameObject go, bool state)
	{
		go.SetActive(state);
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x00049E38 File Offset: 0x00048038
	public static void SetLayer(GameObject go, int layer)
	{
		go.layer = layer;
		Transform transform = go.transform;
		int i = 0;
		int childCount = transform.GetChildCount();
		while (i < childCount)
		{
			Transform child = transform.GetChild(i);
			NGUITools.SetLayer(child.gameObject, layer);
			i++;
		}
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x00049E80 File Offset: 0x00048080
	public static Vector3 Round(Vector3 v)
	{
		v.x = Mathf.Round(v.x);
		v.y = Mathf.Round(v.y);
		v.z = Mathf.Round(v.z);
		return v;
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00049EC8 File Offset: 0x000480C8
	public static void MakePixelPerfect(Transform t)
	{
		UIWidget component = t.GetComponent<UIWidget>();
		if (component != null)
		{
			component.MakePixelPerfect();
		}
		else
		{
			t.localPosition = NGUITools.Round(t.localPosition);
			t.localScale = NGUITools.Round(t.localScale);
			int i = 0;
			int childCount = t.childCount;
			while (i < childCount)
			{
				NGUITools.MakePixelPerfect(t.GetChild(i));
				i++;
			}
		}
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x00049F3C File Offset: 0x0004813C
	public static bool Save(string fileName, byte[] bytes)
	{
		if (!NGUITools.fileAccess)
		{
			return false;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (bytes == null)
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return true;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.Create(text);
		}
		catch (Exception ex)
		{
			NGUIDebug.Log(ex.Message);
			return false;
		}
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
		return true;
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x00049FD8 File Offset: 0x000481D8
	public static byte[] Load(string fileName)
	{
		if (!NGUITools.fileAccess)
		{
			return null;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (File.Exists(text))
		{
			return File.ReadAllBytes(text);
		}
		return null;
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0004A018 File Offset: 0x00048218
	public static Color ApplyPMA(Color c)
	{
		if (c.a != 1f)
		{
			c.r *= c.a;
			c.g *= c.a;
			c.b *= c.a;
		}
		return c;
	}

	// Token: 0x04000A0E RID: 2574
	private static AudioListener mListener;

	// Token: 0x04000A0F RID: 2575
	private static bool mLoaded = false;

	// Token: 0x04000A10 RID: 2576
	private static float mGlobalVolume = 1f;

	// Token: 0x04000A11 RID: 2577
	private static Color mInvisible = new Color(0f, 0f, 0f, 0f);
}
