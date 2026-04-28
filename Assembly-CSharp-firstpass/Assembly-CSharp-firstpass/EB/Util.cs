using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009A RID: 154
	public static class Util
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x0001928C File Offset: 0x0001748C
		public static T[] GetEnumValues<T>()
		{
			return (T[])Enum.GetValues(typeof(T));
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000192A4 File Offset: 0x000174A4
		public static T GetEnumValueFromString<T>(string s)
		{
			T t;
			try
			{
				t = (T)((object)Enum.Parse(typeof(T), s, true));
			}
			catch
			{
				t = default(T);
			}
			return t;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00019304 File Offset: 0x00017504
		public static Hashtable FromList(params object[] list)
		{
			if ((list.Length & 1) == 1)
			{
				throw new Exception("List must be even length!");
			}
			Hashtable hashtable = new Hashtable();
			int num = list.Length / 2;
			for (int i = 0; i < num; i++)
			{
				hashtable.Add(list[i * 2], list[i * 2 + 1]);
			}
			return hashtable;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00019358 File Offset: 0x00017558
		public static Rect RectFromPointSize(Vector2 pt, Vector2 size)
		{
			Vector2 vector = size * 0.5f;
			return new Rect(pt.x - vector.x, pt.y - vector.y, size.x, size.y);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x000193A4 File Offset: 0x000175A4
		public static Vector2 ScreenSize
		{
			get
			{
				return new Vector2((float)Screen.width, (float)Screen.height);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x000193B8 File Offset: 0x000175B8
		public static Vector2 ScreenCenter
		{
			get
			{
				return Util.ScreenSize * 0.5f;
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x000193CC File Offset: 0x000175CC
		public static void SetActiveRecursive(GameObject obj, bool active)
		{
			if (obj != null)
			{
				obj.SetActive(active);
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetActiveRecursive(transform.gameObject, active);
				}
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00019454 File Offset: 0x00017654
		public static void SetActiveRecursive(GameObject obj, string name, bool active)
		{
			Util.SetActiveRecursive(Util.GetObject(obj, name, true), active);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00019464 File Offset: 0x00017664
		public static void SetLayerRecursive(GameObject obj, string name, int layer)
		{
			Util.SetLayerRecursive(Util.GetObject(obj, name), layer);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00019474 File Offset: 0x00017674
		public static void SetLayerRecursive(GameObject obj, int layer)
		{
			if (obj != null)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer);
				}
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000194FC File Offset: 0x000176FC
		public static void SetLayerRecursiveCheckRoot(GameObject obj, string name, int layer)
		{
			if (obj != null && obj.layer != layer)
			{
				Util.SetLayerRecursive(obj, name, layer);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001952C File Offset: 0x0001772C
		public static void SetLayerRecursiveCheckRoot(GameObject root, int layer)
		{
			if (root != null && root.layer != layer)
			{
				Util.SetLayerRecursive(root, layer);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00019550 File Offset: 0x00017750
		public static T FindComponent<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					t = Util.FindComponent<T>(transform.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00019610 File Offset: 0x00017810
		public static Component FindComponent(GameObject obj, Type type)
		{
			if (obj != null)
			{
				Component component = obj.GetComponent(type);
				if (component != null)
				{
					return component;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					component = Util.FindComponent(transform.gameObject, type);
					if (component != null)
					{
						return component;
					}
				}
			}
			return null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000196C0 File Offset: 0x000178C0
		public static T FindComponentUpwards<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					t = Util.FindComponentUpwards<T>(obj.transform.parent.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001973C File Offset: 0x0001793C
		public static Component[] FindAllComponents(GameObject obj, Type type)
		{
			List<Component> list = new List<Component>();
			if (obj != null)
			{
				Component[] array = obj.GetComponents(type);
				if (array != null)
				{
					foreach (Component component in array)
					{
						list.Add(component);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents(transform.gameObject, type);
					if (array != null)
					{
						foreach (Component component2 in array)
						{
							list.Add(component2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00019838 File Offset: 0x00017A38
		public static T[] FindAllComponents<T>(GameObject obj) where T : Component
		{
			List<T> list = new List<T>();
			if (obj != null)
			{
				T[] array = obj.GetComponents<T>();
				if (array != null)
				{
					foreach (T t in array)
					{
						list.Add(t);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents<T>(transform.gameObject);
					if (array != null)
					{
						foreach (T t2 in array)
						{
							list.Add(t2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001993C File Offset: 0x00017B3C
		public static void Parent(GameObject parent, string name, GameObject child)
		{
			Util.Parent(Util.GetObjectExactMatch(parent, name), child);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001994C File Offset: 0x00017B4C
		public static void Parent(Transform parent, Transform child)
		{
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			Vector3 localScale = child.localScale;
			child.parent = parent;
			child.localPosition = localPosition;
			child.localRotation = localRotation;
			child.localScale = localScale;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001998C File Offset: 0x00017B8C
		public static void Parent(GameObject parent, GameObject child)
		{
			if (parent != null && child != null)
			{
				Util.Parent(parent.transform, child.transform);
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000199C4 File Offset: 0x00017BC4
		public static GameObject[] GetObjects(GameObject obj, string name = null)
		{
			List<GameObject> list = new List<GameObject>();
			if (obj == null)
			{
				return list.ToArray();
			}
			if (name == null || obj.name.Contains(name))
			{
				list.Add(obj);
			}
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				GameObject[] objects = Util.GetObjects(transform.gameObject, name);
				foreach (GameObject gameObject in objects)
				{
					list.Add(gameObject);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00019AA4 File Offset: 0x00017CA4
		public static GameObject GetObject(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, false);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00019AB0 File Offset: 0x00017CB0
		public static GameObject GetObjectExactMatch(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, true);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00019ABC File Offset: 0x00017CBC
		public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
		{
			if (obj == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (!bExactMatch)
			{
				if (obj.name.Contains(name))
				{
					return obj;
				}
			}
			else if (obj.name == name)
			{
				return obj;
			}
			if (obj.transform)
			{
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					if (transform)
					{
						GameObject @object = Util.GetObject(transform.gameObject, name, bExactMatch);
						if (@object != null)
						{
							return @object;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00019BB8 File Offset: 0x00017DB8
		public static Material[] GatherMaterials(GameObject obj, string name)
		{
			List<Material> list = new List<Material>();
			if (obj != null)
			{
				if (obj.renderer != null)
				{
					if (string.IsNullOrEmpty(name))
					{
						foreach (Material material in obj.renderer.materials)
						{
							list.Add(material);
						}
					}
					else
					{
						foreach (Material material2 in obj.renderer.materials)
						{
							if (material2.name.Contains(name))
							{
								list.Add(material2);
							}
						}
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Material[] array = Util.GatherMaterials(transform.gameObject, name);
					foreach (Material material3 in array)
					{
						list.Add(material3);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00019D10 File Offset: 0x00017F10
		public static int[] GetIntArray(ArrayList data)
		{
			List<int> list = new List<int>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						int num = 0;
						if (int.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00019DA4 File Offset: 0x00017FA4
		public static void BroadcastMessage(string message)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00019DF4 File Offset: 0x00017FF4
		public static void BroadcastMessage(string message, object value)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, value, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00019E44 File Offset: 0x00018044
		public static float[] GetFloatArray(ArrayList data)
		{
			List<float> list = new List<float>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						float num = 0f;
						if (float.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00019EDC File Offset: 0x000180DC
		public static Transform Ascend(string ancestorName, Transform child)
		{
			if (!(child.transform.parent != null))
			{
				return null;
			}
			if (child.transform.parent.name == ancestorName)
			{
				return child.transform.parent;
			}
			return Util.Ascend(ancestorName, child.transform.parent);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00019F3C File Offset: 0x0001813C
		public static bool FloatEquals(float a, float b, float epsilon)
		{
			return Mathf.Abs(a - b) <= epsilon;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00019F4C File Offset: 0x0001814C
		public static Color ColourFromString(string rgba, Color defaultValue)
		{
			if (rgba != null && rgba.StartsWith("rgba(") && rgba.EndsWith(")"))
			{
				string text = rgba.Substring(5, rgba.Length - 6);
				string[] array = text.Split(new char[] { ',' });
				int num;
				int num2;
				int num3;
				float num4;
				if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out num4))
				{
					Color white = Color.white;
					white.r = (float)num / 255f;
					white.g = (float)num2 / 255f;
					white.b = (float)num3 / 255f;
					white.a = num4;
					return white;
				}
			}
			return defaultValue;
		}
	}
}
