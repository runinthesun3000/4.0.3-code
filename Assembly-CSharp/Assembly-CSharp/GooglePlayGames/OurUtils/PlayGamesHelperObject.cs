using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x0200001A RID: 26
	public class PlayGamesHelperObject : MonoBehaviour
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000341C File Offset: 0x0000161C
		public static void CreateObject()
		{
			if (PlayGamesHelperObject.instance != null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				GameObject gameObject = new GameObject("PlayGames_QueueRunner");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				PlayGamesHelperObject.instance = gameObject.AddComponent<PlayGamesHelperObject>();
			}
			else
			{
				PlayGamesHelperObject.instance = new PlayGamesHelperObject();
				PlayGamesHelperObject.sIsDummy = true;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003478 File Offset: 0x00001678
		private void Awake()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003488 File Offset: 0x00001688
		private void OnDisable()
		{
			if (PlayGamesHelperObject.instance == this)
			{
				PlayGamesHelperObject.instance = null;
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000034A0 File Offset: 0x000016A0
		public static void RunOnGameThread(Action action)
		{
			if (PlayGamesHelperObject.sIsDummy)
			{
				return;
			}
			List<Action> list = PlayGamesHelperObject.sQueue;
			lock (list)
			{
				PlayGamesHelperObject.sQueue.Add(action);
				PlayGamesHelperObject.sQueueEmpty = false;
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003500 File Offset: 0x00001700
		private void Update()
		{
			if (PlayGamesHelperObject.sIsDummy)
			{
				return;
			}
			if (PlayGamesHelperObject.sQueueEmpty)
			{
				return;
			}
			List<Action> list = new List<Action>();
			List<Action> list2 = PlayGamesHelperObject.sQueue;
			lock (list2)
			{
				foreach (Action action in PlayGamesHelperObject.sQueue)
				{
					list.Add(action);
				}
				PlayGamesHelperObject.sQueue.Clear();
				PlayGamesHelperObject.sQueueEmpty = true;
			}
			foreach (Action action2 in list)
			{
				action2();
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003618 File Offset: 0x00001818
		private void OnApplicationFocus(bool focused)
		{
			Logger.d("PlayGamesHelperObject.OnApplicationFocus " + focused);
			if (PlayGamesHelperObject.sFocusCallback != null)
			{
				PlayGamesHelperObject.sFocusCallback(focused);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003650 File Offset: 0x00001850
		private void OnApplicationPause(bool paused)
		{
			Logger.d("PlayGamesHelperObject.OnApplicationPause " + paused);
			if (PlayGamesHelperObject.sPauseCallback != null)
			{
				PlayGamesHelperObject.sPauseCallback(paused);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003688 File Offset: 0x00001888
		public static void SetFocusCallback(Action<bool> callback)
		{
			PlayGamesHelperObject.sFocusCallback = callback;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003690 File Offset: 0x00001890
		public static void SetPauseCallback(Action<bool> callback)
		{
			PlayGamesHelperObject.sPauseCallback = callback;
		}

		// Token: 0x04000050 RID: 80
		private static PlayGamesHelperObject instance = null;

		// Token: 0x04000051 RID: 81
		private static bool sIsDummy = false;

		// Token: 0x04000052 RID: 82
		private static List<Action> sQueue = new List<Action>();

		// Token: 0x04000053 RID: 83
		private static volatile bool sQueueEmpty = true;

		// Token: 0x04000054 RID: 84
		private static Action<bool> sPauseCallback = null;

		// Token: 0x04000055 RID: 85
		private static Action<bool> sFocusCallback = null;
	}
}
