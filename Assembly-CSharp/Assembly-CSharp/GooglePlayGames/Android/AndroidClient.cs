using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x0200001C RID: 28
	public class AndroidClient : IPlayGamesClient
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00003950 File Offset: 0x00001B50
		public AndroidClient()
		{
			this.mRtmpClient = new AndroidRtmpClient(this);
			this.mTbmpClient = new AndroidTbmpClient(this);
			this.RunOnUiThread(delegate
			{
				Logger.d("Initializing Android Client.");
				Logger.d("Creating GameHelperManager to manage GameHelper.");
				this.mGHManager = new GameHelperManager(this);
				this.mGHManager.AddOnStopDelegate(new GameHelperManager.OnStopDelegate(this.mRtmpClient.OnStop));
			});
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000039A4 File Offset: 0x00001BA4
		public void RegisterRevokeCallback(Action callback)
		{
			this.mRevocationCallback = callback;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000039B0 File Offset: 0x00001BB0
		public void UnregisterRevokeCallback()
		{
			this.mRevocationCallback = null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000039BC File Offset: 0x00001BBC
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (this.mAuthState != AndroidClient.AuthState.NoAuth)
			{
				Logger.w("Authenticate() called while an authentication process was active. " + this.mAuthState);
				this.mAuthCallback = callback;
				return;
			}
			Logger.d("Making sure PlayGamesHelperObject is ready.");
			PlayGamesHelperObject.CreateObject();
			Logger.d("PlayGamesHelperObject created.");
			this.mSilentAuth = silent;
			Logger.d("AUTH: starting auth process, silent=" + this.mSilentAuth);
			this.RunOnUiThread(delegate
			{
				GameHelperManager.ConnectionState state = this.mGHManager.State;
				if (state != GameHelperManager.ConnectionState.Connecting)
				{
					if (state != GameHelperManager.ConnectionState.Connected)
					{
						this.mAuthCallback = callback;
						if (this.mSilentAuth)
						{
							Logger.d("AUTH: not connected and silent=true, so failing.");
							this.mAuthState = AndroidClient.AuthState.NoAuth;
							this.InvokeAuthCallback(false);
						}
						else
						{
							Logger.d("AUTH: not connected and silent=false, so starting flow.");
							this.mAuthState = AndroidClient.AuthState.InProgress;
							this.mGHManager.BeginUserInitiatedSignIn();
						}
					}
					else
					{
						Logger.d("AUTH: already connected! Proceeding to achievement load phase.");
						this.mAuthCallback = callback;
						this.DoInitialAchievementLoad();
					}
				}
				else
				{
					Logger.d("AUTH: connection in progress; auth now pending.");
					this.mAuthCallback = callback;
					this.mAuthState = AndroidClient.AuthState.AuthPending;
				}
			});
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003A5C File Offset: 0x00001C5C
		private void DoInitialAchievementLoad()
		{
			Logger.d("AUTH: Now performing initial achievement load...");
			this.mAuthState = AndroidClient.AuthState.LoadingAchs;
			this.mGHManager.CallGmsApiWithResult("games.Games", "Achievements", "load", new AndroidClient.OnAchievementsLoadedResultProxy(this), new object[] { false });
			Logger.d("AUTH: Initial achievement load call made.");
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003AB4 File Offset: 0x00001CB4
		private void OnAchievementsLoaded(int statusCode, AndroidJavaObject buffer)
		{
			if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				Logger.d("AUTH: Initial achievement load finished.");
				if (statusCode == 0 || statusCode == 3 || statusCode == 5)
				{
					Logger.d("Processing achievement buffer.");
					this.mAchievementBank.ProcessBuffer(buffer);
					Logger.d("Closing achievement buffer.");
					buffer.Call("close", new object[0]);
					Logger.d("AUTH: Auth process complete!");
					this.mAuthState = AndroidClient.AuthState.Done;
					this.InvokeAuthCallback(true);
					this.CheckForConnectionExtras();
					this.mRtmpClient.OnSignInSucceeded();
					this.mTbmpClient.OnSignInSucceeded();
				}
				else
				{
					Logger.w("AUTH: Failed to load achievements, status code " + statusCode);
					this.mAuthState = AndroidClient.AuthState.NoAuth;
					this.InvokeAuthCallback(false);
				}
			}
			else
			{
				Logger.w("OnAchievementsLoaded called unexpectedly in auth state " + this.mAuthState);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003B98 File Offset: 0x00001D98
		private void InvokeAuthCallback(bool success)
		{
			if (this.mAuthCallback == null)
			{
				return;
			}
			Logger.d("AUTH: Calling auth callback: success=" + success);
			Action<bool> cb = this.mAuthCallback;
			this.mAuthCallback = null;
			PlayGamesHelperObject.RunOnGameThread(delegate
			{
				cb(success);
			});
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003BFC File Offset: 0x00001DFC
		private void RetrieveUserInfo()
		{
			Logger.d("Attempting to retrieve player info.");
			using (AndroidJavaObject androidJavaObject = this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Players", "getCurrentPlayer", new object[0]))
			{
				if (this.mUserId == null)
				{
					this.mUserId = androidJavaObject.Call<string>("getPlayerId", new object[0]);
					Logger.d("Player ID: " + this.mUserId);
				}
				if (this.mUserDisplayName == null)
				{
					this.mUserDisplayName = androidJavaObject.Call<string>("getDisplayName", new object[0]);
					Logger.d("Player display name: " + this.mUserDisplayName);
				}
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003CD0 File Offset: 0x00001ED0
		internal void OnSignInSucceeded()
		{
			Logger.d("AndroidClient got OnSignInSucceeded.");
			this.RetrieveUserInfo();
			if (this.mAuthState == AndroidClient.AuthState.AuthPending || this.mAuthState == AndroidClient.AuthState.InProgress)
			{
				Logger.d("AUTH: Auth succeeded. Proceeding to achievement loading.");
				this.DoInitialAchievementLoad();
			}
			else if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				Logger.w("AUTH: Got OnSignInSucceeded() while in achievement loading phase (unexpected).");
				Logger.w("AUTH: Trying to fix by issuing a new achievement load call.");
				this.DoInitialAchievementLoad();
			}
			else
			{
				Logger.d("Normal lifecycle OnSignInSucceeded received.");
				this.RunPendingActions();
				this.CheckForConnectionExtras();
				this.mRtmpClient.OnSignInSucceeded();
				this.mTbmpClient.OnSignInSucceeded();
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003D74 File Offset: 0x00001F74
		internal void OnSignInFailed()
		{
			Logger.d("AndroidClient got OnSignInFailed.");
			if (this.mAuthState == AndroidClient.AuthState.AuthPending)
			{
				if (this.mSilentAuth)
				{
					Logger.d("AUTH: Auth flow was pending, but silent=true, so failing.");
					this.mAuthState = AndroidClient.AuthState.NoAuth;
					this.InvokeAuthCallback(false);
				}
				else
				{
					Logger.d("AUTH: Auth flow was pending and silent=false, so doing noisy auth.");
					this.mAuthState = AndroidClient.AuthState.InProgress;
					this.mGHManager.BeginUserInitiatedSignIn();
				}
			}
			else if (this.mAuthState == AndroidClient.AuthState.InProgress)
			{
				Logger.d("AUTH: FAILED!");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.InvokeAuthCallback(false);
			}
			else if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				Logger.d("AUTH: FAILED (while loading achievements).");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.InvokeAuthCallback(false);
			}
			else if (this.mAuthState == AndroidClient.AuthState.NoAuth)
			{
				Logger.d("Normal OnSignInFailed received.");
			}
			else if (this.mAuthState == AndroidClient.AuthState.Done)
			{
				Logger.e("Authentication has been lost!");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				if (this.mRevocationCallback != null)
				{
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mRevocationCallback();
					});
				}
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003E88 File Offset: 0x00002088
		private void RunPendingActions()
		{
			if (this.mActionsPendingSignIn.Count > 0)
			{
				Logger.d("Running pending actions on the UI thread.");
				while (this.mActionsPendingSignIn.Count > 0)
				{
					Action action = this.mActionsPendingSignIn[0];
					this.mActionsPendingSignIn.RemoveAt(0);
					action();
				}
				Logger.d("Done running pending actions on the UI thread.");
			}
			else
			{
				Logger.d("No pending actions to run on UI thread.");
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003F00 File Offset: 0x00002100
		public bool IsAuthenticated()
		{
			return this.mAuthState == AndroidClient.AuthState.Done && !this.mSignOutInProgress;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003F1C File Offset: 0x0000211C
		public void SignOut()
		{
			Logger.d("AndroidClient.SignOut");
			this.mSignOutInProgress = true;
			this.RunWhenConnectionStable(delegate
			{
				Logger.d("Calling GHM.SignOut");
				this.mGHManager.SignOut();
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.mSignOutInProgress = false;
				Logger.d("Now signed out.");
			});
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003F44 File Offset: 0x00002144
		internal AndroidJavaObject GetActivity()
		{
			AndroidJavaObject @static;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				@static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			}
			return @static;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003F9C File Offset: 0x0000219C
		internal void RunOnUiThread(Action action)
		{
			using (AndroidJavaObject activity = this.GetActivity())
			{
				activity.Call("runOnUiThread", new object[]
				{
					new AndroidJavaRunnable(action.Invoke)
				});
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004000 File Offset: 0x00002200
		private void RunWhenConnectionStable(Action a)
		{
			this.RunOnUiThread(delegate
			{
				if (this.mGHManager.Paused || this.mGHManager.Connecting)
				{
					Logger.d("Action scheduled for later (connection currently in progress).");
					this.mActionsPendingSignIn.Add(a);
				}
				else
				{
					a();
				}
			});
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004034 File Offset: 0x00002234
		internal void CallClientApi(string desc, Action call, Action<bool> callback)
		{
			Logger.d("Requesting API call: " + desc);
			this.RunWhenConnectionStable(delegate
			{
				if (this.mGHManager.IsConnected())
				{
					Logger.d("Connected! Calling API: " + desc);
					call();
					if (callback != null)
					{
						PlayGamesHelperObject.RunOnGameThread(delegate
						{
							callback(true);
						});
					}
				}
				else
				{
					Logger.w("Not connected! Failed to call API :" + desc);
					if (callback != null)
					{
						PlayGamesHelperObject.RunOnGameThread(delegate
						{
							callback(false);
						});
					}
				}
			});
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000408C File Offset: 0x0000228C
		public string GetUserId()
		{
			return this.mUserId;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004094 File Offset: 0x00002294
		public string GetUserDisplayName()
		{
			return this.mUserDisplayName;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000409C File Offset: 0x0000229C
		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			Logger.d("AndroidClient.UnlockAchievement: " + achId);
			Achievement achievement = this.GetAchievement(achId);
			if (achievement != null && achievement.IsUnlocked)
			{
				Logger.d("...was already unlocked, so no-op.");
				if (callback != null)
				{
					callback(true);
				}
				return;
			}
			this.CallClientApi("unlock ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "unlock", new object[] { achId });
			}, callback);
			achievement = this.GetAchievement(achId);
			if (achievement != null)
			{
				achievement.IsUnlocked = (achievement.IsRevealed = true);
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004150 File Offset: 0x00002350
		public void RevealAchievement(string achId, Action<bool> callback)
		{
			Logger.d("AndroidClient.RevealAchievement: " + achId);
			Achievement achievement = this.GetAchievement(achId);
			if (achievement != null && achievement.IsRevealed)
			{
				Logger.d("...was already revealed, so no-op.");
				if (callback != null)
				{
					callback(true);
				}
				return;
			}
			this.CallClientApi("reveal ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "reveal", new object[] { achId });
			}, callback);
			achievement = this.GetAchievement(achId);
			if (achievement != null)
			{
				achievement.IsRevealed = true;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000041FC File Offset: 0x000023FC
		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			Logger.d(string.Concat(new object[] { "AndroidClient.IncrementAchievement: ", achId, ", steps ", steps }));
			this.CallClientApi("increment ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "increment", new object[] { achId, steps });
			}, callback);
			Achievement achievement = this.GetAchievement(achId);
			if (achievement != null)
			{
				achievement.CurrentSteps += steps;
				if (achievement.CurrentSteps >= achievement.TotalSteps)
				{
					achievement.CurrentSteps = achievement.TotalSteps;
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000042C4 File Offset: 0x000024C4
		public List<Achievement> GetAchievements()
		{
			return this.mAchievementBank.GetAchievements();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000042D4 File Offset: 0x000024D4
		public Achievement GetAchievement(string achId)
		{
			return this.mAchievementBank.GetAchievement(achId);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000042E4 File Offset: 0x000024E4
		public void ShowAchievementsUI()
		{
			Logger.d("AndroidClient.ShowAchievementsUI.");
			this.CallClientApi("show achievements ui", delegate
			{
				using (AndroidJavaObject androidJavaObject = this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Achievements", "getAchievementsIntent", new object[0]))
				{
					using (AndroidJavaObject activity = this.GetActivity())
					{
						Logger.d(string.Concat(new object[] { "About to show achievements UI with intent ", androidJavaObject, ", activity ", activity }));
						if (androidJavaObject != null && activity != null)
						{
							activity.Call("startActivityForResult", new object[] { androidJavaObject, 9999 });
						}
					}
				}
			}, null);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004314 File Offset: 0x00002514
		private AndroidJavaObject GetLeaderboardIntent(string lbId)
		{
			return (lbId != null) ? this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Leaderboards", "getLeaderboardIntent", new object[] { lbId }) : this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Leaderboards", "getAllLeaderboardsIntent", new object[0]);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004370 File Offset: 0x00002570
		public void ShowLeaderboardUI(string lbId)
		{
			Logger.d("AndroidClient.ShowLeaderboardUI, lb=" + ((lbId != null) ? lbId : "(all)"));
			this.CallClientApi("show LB ui", delegate
			{
				using (AndroidJavaObject leaderboardIntent = this.GetLeaderboardIntent(lbId))
				{
					using (AndroidJavaObject activity = this.GetActivity())
					{
						Logger.d(string.Concat(new object[] { "About to show LB UI with intent ", leaderboardIntent, ", activity ", activity }));
						if (leaderboardIntent != null && activity != null)
						{
							activity.Call("startActivityForResult", new object[] { leaderboardIntent, 9999 });
						}
					}
				}
			}, null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000043D4 File Offset: 0x000025D4
		public void SubmitScore(string lbId, long score, Action<bool> callback)
		{
			Logger.d(string.Concat(new object[] { "AndroidClient.SubmitScore, lb=", lbId, ", score=", score }));
			this.CallClientApi(string.Concat(new object[] { "submit score ", score, ", lb ", lbId }), delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Leaderboards", "submitScore", new object[] { lbId, score });
			}, callback);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00004478 File Offset: 0x00002678
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			Logger.d("AndroidClient.LoadState, slot=" + slot);
			this.CallClientApi("load state slot=" + slot, delegate
			{
				OnStateResultProxy onStateResultProxy = new OnStateResultProxy(this, listener);
				this.mGHManager.CallGmsApiWithResult("appstate.AppStateManager", null, "load", onStateResultProxy, new object[] { slot });
			}, null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000044E4 File Offset: 0x000026E4
		internal void ResolveState(int slot, string resolvedVersion, byte[] resolvedData, OnStateLoadedListener listener)
		{
			Logger.d(string.Format("AndroidClient.ResolveState, slot={0}, ver={1}, data={2}", slot, resolvedVersion, resolvedData));
			this.CallClientApi("resolve state slot=" + slot, delegate
			{
				this.mGHManager.CallGmsApiWithResult("appstate.AppStateManager", null, "resolve", new OnStateResultProxy(this, listener), new object[] { slot, resolvedVersion, resolvedData });
			}, null);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000456C File Offset: 0x0000276C
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
			Logger.d(string.Format("AndroidClient.UpdateState, slot={0}, data={1}", slot, Logger.describe(data)));
			this.CallClientApi("update state, slot=" + slot, delegate
			{
				this.mGHManager.CallGmsApi("appstate.AppStateManager", null, "update", new object[] { slot, data });
			}, null);
			listener.OnStateSaved(true, slot);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000045F0 File Offset: 0x000027F0
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
			Logger.d("Ignoring cloud cache encrypter (not used in Android)");
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000045FC File Offset: 0x000027FC
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			Logger.d("AndroidClient.RegisterInvitationDelegate");
			if (deleg == null)
			{
				Logger.w("AndroidClient.RegisterInvitationDelegate called w/ null argument.");
				return;
			}
			this.mInvitationDelegate = deleg;
			if (!this.mRegisteredInvitationListener)
			{
				Logger.d("Registering an invitation listener.");
				this.RegisterInvitationListener();
			}
			if (this.mInvitationFromNotification != null)
			{
				Logger.d("Delivering pending invitation from notification now.");
				Invitation inv = this.mInvitationFromNotification;
				this.mInvitationFromNotification = null;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					if (this.mInvitationDelegate != null)
					{
						this.mInvitationDelegate(inv, true);
					}
				});
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000468C File Offset: 0x0000288C
		public Invitation GetInvitationFromNotification()
		{
			Logger.d("AndroidClient.GetInvitationFromNotification");
			Logger.d("Returning invitation: " + ((this.mInvitationFromNotification != null) ? this.mInvitationFromNotification.ToString() : "(null)"));
			return this.mInvitationFromNotification;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000046D8 File Offset: 0x000028D8
		public bool HasInvitationFromNotification()
		{
			bool flag = this.mInvitationFromNotification != null;
			Logger.d("AndroidClient.HasInvitationFromNotification, returning " + flag);
			return flag;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004708 File Offset: 0x00002908
		private void RegisterInvitationListener()
		{
			Logger.d("AndroidClient.RegisterInvitationListener");
			this.CallClientApi("register invitation listener", delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Invitations", "registerInvitationListener", new object[]
				{
					new AndroidClient.OnInvitationReceivedProxy(this)
				});
			}, null);
			this.mRegisteredInvitationListener = true;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004734 File Offset: 0x00002934
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			return this.mRtmpClient;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000473C File Offset: 0x0000293C
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			return this.mTbmpClient;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00004744 File Offset: 0x00002944
		internal GameHelperManager GHManager
		{
			get
			{
				return this.mGHManager;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000474C File Offset: 0x0000294C
		internal void ClearInvitationIfFromNotification(string invitationId)
		{
			Logger.d("AndroidClient.ClearInvitationIfFromNotification: " + invitationId);
			if (this.mInvitationFromNotification != null && this.mInvitationFromNotification.InvitationId.Equals(invitationId))
			{
				Logger.d("Clearing invitation from notification: " + invitationId);
				this.mInvitationFromNotification = null;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000047A4 File Offset: 0x000029A4
		private void CheckForConnectionExtras()
		{
			Logger.d("AndroidClient: CheckInvitationFromNotification.");
			Logger.d("AndroidClient: looking for invitation in our GameHelper.");
			Invitation invFromNotif = null;
			AndroidJavaObject invitation = this.mGHManager.GetInvitation();
			AndroidJavaObject turnBasedMatch = this.mGHManager.GetTurnBasedMatch();
			this.mGHManager.ClearInvitationAndTurnBasedMatch();
			if (invitation != null)
			{
				Logger.d("Found invitation in GameHelper. Converting.");
				invFromNotif = this.ConvertInvitation(invitation);
				Logger.d("Found invitation in our GameHelper: " + invFromNotif);
			}
			else
			{
				Logger.d("No invitation in our GameHelper. Trying SignInHelperManager.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SignInHelperManager");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("getInstance", new object[0]))
				{
					if (androidJavaObject.Call<bool>("hasInvitation", new object[0]))
					{
						invFromNotif = this.ConvertInvitation(androidJavaObject.Call<AndroidJavaObject>("getInvitation", new object[0]));
						Logger.d("Found invitation in SignInHelperManager: " + invFromNotif);
						androidJavaObject.Call("forgetInvitation", new object[0]);
					}
					else
					{
						Logger.d("No invitation in SignInHelperManager either.");
					}
				}
			}
			TurnBasedMatch turnBasedMatch2 = null;
			if (turnBasedMatch != null)
			{
				Logger.d("Found match in GameHelper. Converting.");
				turnBasedMatch2 = JavaUtil.ConvertMatch(this.mUserId, turnBasedMatch);
				Logger.d("Match from GameHelper: " + turnBasedMatch2);
			}
			else
			{
				Logger.d("No match in our GameHelper. Trying SignInHelperManager.");
				AndroidJavaClass class2 = JavaUtil.GetClass("com.google.example.games.pluginsupport.SignInHelperManager");
				using (AndroidJavaObject androidJavaObject2 = class2.CallStatic<AndroidJavaObject>("getInstance", new object[0]))
				{
					if (androidJavaObject2.Call<bool>("hasTurnBasedMatch", new object[0]))
					{
						turnBasedMatch2 = JavaUtil.ConvertMatch(this.mUserId, androidJavaObject2.Call<AndroidJavaObject>("getTurnBasedMatch", new object[0]));
						Logger.d("Found match in SignInHelperManager: " + turnBasedMatch2);
						androidJavaObject2.Call("forgetTurnBasedMatch", new object[0]);
					}
					else
					{
						Logger.d("No match in SignInHelperManager either.");
					}
				}
			}
			if (invFromNotif != null)
			{
				if (this.mInvitationDelegate != null)
				{
					Logger.d("Invoking invitation received delegate to deal with invitation  from notification.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						if (this.mInvitationDelegate != null)
						{
							this.mInvitationDelegate(invFromNotif, true);
						}
					});
				}
				else
				{
					Logger.d("No delegate to handle invitation from notification; queueing.");
					this.mInvitationFromNotification = invFromNotif;
				}
			}
			if (turnBasedMatch2 != null)
			{
				this.mTbmpClient.HandleMatchFromNotification(turnBasedMatch2);
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004A50 File Offset: 0x00002C50
		private Invitation ConvertInvitation(AndroidJavaObject invObj)
		{
			Logger.d("Converting Android invitation to our Invitation object.");
			string text = invObj.Call<string>("getInvitationId", new object[0]);
			int num = invObj.Call<int>("getInvitationType", new object[0]);
			Participant participant;
			using (AndroidJavaObject androidJavaObject = invObj.Call<AndroidJavaObject>("getInviter", new object[0]))
			{
				participant = JavaUtil.ConvertParticipant(androidJavaObject);
			}
			int num2 = invObj.Call<int>("getVariant", new object[0]);
			int num3 = num;
			Invitation.InvType invType;
			if (num3 != 0)
			{
				if (num3 != 1)
				{
					Logger.e("Unknown invitation type " + num);
					invType = Invitation.InvType.Unknown;
				}
				else
				{
					invType = Invitation.InvType.TurnBased;
				}
			}
			else
			{
				invType = Invitation.InvType.RealTime;
			}
			Invitation invitation = new Invitation(invType, text, participant, num2);
			Logger.d("Converted invitation: " + invitation.ToString());
			return invitation;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00004B50 File Offset: 0x00002D50
		private void OnInvitationReceived(AndroidJavaObject invitationObj)
		{
			Logger.d("AndroidClient.OnInvitationReceived. Converting invitation...");
			Invitation inv = this.ConvertInvitation(invitationObj);
			Logger.d("Invitation: " + inv.ToString());
			if (this.mInvitationDelegate != null)
			{
				Logger.d("Delivering invitation to invitation received delegate.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					if (this.mInvitationDelegate != null)
					{
						this.mInvitationDelegate(inv, false);
					}
				});
			}
			else
			{
				Logger.w("AndroidClient.OnInvitationReceived discarding invitation because  delegate is null.");
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00004BD0 File Offset: 0x00002DD0
		private void OnInvitationRemoved(string invitationId)
		{
			Logger.d("AndroidClient.OnInvitationRemoved: " + invitationId);
			this.ClearInvitationIfFromNotification(invitationId);
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00004BEC File Offset: 0x00002DEC
		public string PlayerId
		{
			get
			{
				return this.mUserId;
			}
		}

		// Token: 0x04000057 RID: 87
		private const int RC_UNUSED = 9999;

		// Token: 0x04000058 RID: 88
		private GameHelperManager mGHManager;

		// Token: 0x04000059 RID: 89
		private AndroidClient.AuthState mAuthState;

		// Token: 0x0400005A RID: 90
		private bool mSilentAuth;

		// Token: 0x0400005B RID: 91
		private string mUserId;

		// Token: 0x0400005C RID: 92
		private string mUserDisplayName;

		// Token: 0x0400005D RID: 93
		private Action<bool> mAuthCallback;

		// Token: 0x0400005E RID: 94
		private Action mRevocationCallback;

		// Token: 0x0400005F RID: 95
		private AchievementBank mAchievementBank = new AchievementBank();

		// Token: 0x04000060 RID: 96
		private List<Action> mActionsPendingSignIn = new List<Action>();

		// Token: 0x04000061 RID: 97
		private bool mSignOutInProgress;

		// Token: 0x04000062 RID: 98
		private AndroidRtmpClient mRtmpClient;

		// Token: 0x04000063 RID: 99
		private AndroidTbmpClient mTbmpClient;

		// Token: 0x04000064 RID: 100
		private InvitationReceivedDelegate mInvitationDelegate;

		// Token: 0x04000065 RID: 101
		private bool mRegisteredInvitationListener;

		// Token: 0x04000066 RID: 102
		private Invitation mInvitationFromNotification;

		// Token: 0x0200001D RID: 29
		private enum AuthState
		{
			// Token: 0x04000068 RID: 104
			NoAuth,
			// Token: 0x04000069 RID: 105
			AuthPending,
			// Token: 0x0400006A RID: 106
			InProgress,
			// Token: 0x0400006B RID: 107
			LoadingAchs,
			// Token: 0x0400006C RID: 108
			Done
		}

		// Token: 0x0200001E RID: 30
		private class OnAchievementsLoadedResultProxy : AndroidJavaProxy
		{
			// Token: 0x0600011B RID: 283 RVA: 0x00004D9C File Offset: 0x00002F9C
			internal OnAchievementsLoadedResultProxy(AndroidClient c)
				: base("com.google.android.gms.common.api.ResultCallback")
			{
				this.mOwner = c;
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00004DB0 File Offset: 0x00002FB0
			public void onResult(AndroidJavaObject result)
			{
				Logger.d("OnAchievementsLoadedResultProxy invoked");
				Logger.d("    result=" + result);
				int statusCode = JavaUtil.GetStatusCode(result);
				AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getAchievements", new object[0]);
				this.mOwner.OnAchievementsLoaded(statusCode, androidJavaObject);
				if (androidJavaObject != null)
				{
					androidJavaObject.Dispose();
				}
			}

			// Token: 0x0400006D RID: 109
			private AndroidClient mOwner;
		}

		// Token: 0x0200001F RID: 31
		private class OnInvitationReceivedProxy : AndroidJavaProxy
		{
			// Token: 0x0600011D RID: 285 RVA: 0x00004E0C File Offset: 0x0000300C
			internal OnInvitationReceivedProxy(AndroidClient owner)
				: base("com.google.android.gms.games.multiplayer.OnInvitationReceivedListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00004E20 File Offset: 0x00003020
			public void onInvitationReceived(AndroidJavaObject invitationObj)
			{
				Logger.d("OnInvitationReceivedProxy.onInvitationReceived");
				this.mOwner.OnInvitationReceived(invitationObj);
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00004E38 File Offset: 0x00003038
			public void onInvitationRemoved(string invitationId)
			{
				Logger.d("OnInvitationReceivedProxy.onInvitationRemoved");
				this.mOwner.OnInvitationRemoved(invitationId);
			}

			// Token: 0x0400006E RID: 110
			private AndroidClient mOwner;
		}
	}
}
