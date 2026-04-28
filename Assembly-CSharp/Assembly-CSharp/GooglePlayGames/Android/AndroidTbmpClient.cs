using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x02000026 RID: 38
	internal class AndroidTbmpClient : ITurnBasedMultiplayerClient
	{
		// Token: 0x0600016A RID: 362 RVA: 0x000067A4 File Offset: 0x000049A4
		internal AndroidTbmpClient(AndroidClient client)
		{
			this.mClient = client;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000067B4 File Offset: 0x000049B4
		public void OnSignInSucceeded()
		{
			Logger.d("AndroidTbmpClient.OnSignInSucceeded");
			Logger.d("Querying for max match data size...");
			this.mMaxMatchDataSize = this.mClient.GHManager.CallGmsApi<int>("games.Games", "TurnBasedMultiplayer", "getMaxMatchDataSize", new object[0]);
			Logger.d("Max match data size: " + this.mMaxMatchDataSize);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000681C File Offset: 0x00004A1C
		public void CreateQuickMatch(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d(string.Format("AndroidTbmpClient.CreateQuickMatch, opponents {0}-{1}, var {2}", minOpponents, maxOpponents, variant));
			this.mClient.CallClientApi("tbmp create quick game", delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, "createMatch");
				resultProxy.SetMatchCallback(callback);
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.TbmpUtils");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("createQuickMatch", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					minOpponents,
					maxOpponents,
					variant
				}))
				{
					androidJavaObject.Call("setResultCallback", new object[] { resultProxy });
				}
			}, delegate(bool success)
			{
				if (!success)
				{
					Logger.w("Failed to create tbmp quick match: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000068AC File Offset: 0x00004AAC
		public void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d(string.Format("AndroidTbmpClient.CreateWithInvitationScreen, opponents {0}-{1}, variant {2}", minOpponents, maxOpponents, variant));
			this.mClient.CallClientApi("tbmp launch invitation screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity");
				@class.CallStatic("launch", new object[]
				{
					false,
					this.mClient.GetActivity(),
					new AndroidTbmpClient.SelectOpponentsProxy(this, callback, variant),
					Logger.DebugLogEnabled,
					minOpponents,
					maxOpponents
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					Logger.w("Failed to create tbmp w/ invite screen: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000693C File Offset: 0x00004B3C
		public void AcceptFromInbox(Action<bool, TurnBasedMatch> callback)
		{
			Logger.d(string.Format("AndroidTbmpClient.AcceptFromInbox", new object[0]));
			this.mClient.CallClientApi("tbmp launch inbox", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.InvitationInboxHelperActivity");
				@class.CallStatic("launch", new object[]
				{
					false,
					this.mClient.GetActivity(),
					new AndroidTbmpClient.InvitationInboxProxy(this, callback),
					Logger.DebugLogEnabled
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					Logger.w("Failed to accept tbmp w/ inbox: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000699C File Offset: 0x00004B9C
		public void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d("AndroidTbmpClient.AcceptInvitation invitationId=" + invitationId);
			this.TbmpApiCall("accept invitation", "acceptInvitation", null, callback, new object[] { invitationId });
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000069D8 File Offset: 0x00004BD8
		public void DeclineInvitation(string invitationId)
		{
			Logger.d("AndroidTbmpClient.DeclineInvitation, invitationId=" + invitationId);
			this.TbmpApiCall("decline invitation", "declineInvitation", null, null, new object[] { invitationId });
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006A14 File Offset: 0x00004C14
		private void TbmpApiCall(string simpleDesc, string methodName, Action<bool> callback, Action<bool, TurnBasedMatch> tbmpCallback, params object[] args)
		{
			this.mClient.CallClientApi(simpleDesc, delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, methodName);
				if (callback != null)
				{
					resultProxy.SetSuccessCallback(callback);
				}
				if (tbmpCallback != null)
				{
					resultProxy.SetMatchCallback(tbmpCallback);
				}
				this.mClient.GHManager.CallGmsApiWithResult("games.Games", "TurnBasedMultiplayer", methodName, resultProxy, args);
			}, delegate(bool success)
			{
				if (!success)
				{
					Logger.w("Failed to " + simpleDesc + ": client disconnected.");
					if (callback != null)
					{
						callback(false);
					}
				}
			});
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006A7C File Offset: 0x00004C7C
		public void TakeTurn(string matchId, byte[] data, string pendingParticipantId, Action<bool> callback)
		{
			Logger.d(string.Format("AndroidTbmpClient.TakeTurn matchId={0}, data={1}, pending={2}", matchId, (data != null) ? ("[" + data.Length + "bytes]") : "(null)", pendingParticipantId));
			this.TbmpApiCall("tbmp take turn", "takeTurn", callback, null, new object[] { matchId, data, pendingParticipantId });
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006AE8 File Offset: 0x00004CE8
		public int GetMaxMatchDataSize()
		{
			return this.mMaxMatchDataSize;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006AF0 File Offset: 0x00004CF0
		public void Finish(string matchId, byte[] data, MatchOutcome outcome, Action<bool> callback)
		{
			Logger.d(string.Format("AndroidTbmpClient.Finish matchId={0}, data={1} outcome={2}", matchId, (data != null) ? (data.Length + " bytes") : "(null)", outcome));
			Logger.d("Preparing list of participant results as Android ArrayList.");
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.ArrayList", new object[0]);
			if (outcome != null)
			{
				foreach (string text in outcome.ParticipantIds)
				{
					Logger.d("Converting participant result to Android object: " + text);
					AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("com.google.android.gms.games.multiplayer.ParticipantResult", new object[]
					{
						text,
						JavaUtil.GetAndroidParticipantResult(outcome.GetResultFor(text)),
						outcome.GetPlacementFor(text)
					});
					Logger.d("Adding participant result to Android ArrayList.");
					androidJavaObject.Call<bool>("add", new object[] { androidJavaObject2 });
					androidJavaObject2.Dispose();
				}
			}
			this.TbmpApiCall("tbmp finish w/ outcome", "finishMatch", callback, null, new object[] { matchId, data, androidJavaObject });
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00006C38 File Offset: 0x00004E38
		public void AcknowledgeFinished(string matchId, Action<bool> callback)
		{
			Logger.d("AndroidTbmpClient.AcknowledgeFinished, matchId=" + matchId);
			this.TbmpApiCall("tbmp ack finish", "finishMatch", callback, null, new object[] { matchId });
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00006C74 File Offset: 0x00004E74
		public void Leave(string matchId, Action<bool> callback)
		{
			Logger.d("AndroidTbmpClient.Leave, matchId=" + matchId);
			this.TbmpApiCall("tbmp leave", "leaveMatch", callback, null, new object[] { matchId });
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006CB0 File Offset: 0x00004EB0
		public void LeaveDuringTurn(string matchId, string pendingParticipantId, Action<bool> callback)
		{
			Logger.d("AndroidTbmpClient.LeaveDuringTurn, matchId=" + matchId + ", pending=" + pendingParticipantId);
			this.TbmpApiCall("tbmp leave during turn", "leaveMatchDuringTurn", callback, null, new object[] { matchId, pendingParticipantId });
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006CF4 File Offset: 0x00004EF4
		public void Cancel(string matchId, Action<bool> callback)
		{
			Logger.d("AndroidTbmpClient.Cancel, matchId=" + matchId);
			this.TbmpApiCall("tbmp cancel", "cancelMatch", callback, null, new object[] { matchId });
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006D30 File Offset: 0x00004F30
		public void Rematch(string matchId, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d("AndroidTbmpClient.Rematch, matchId=" + matchId);
			this.TbmpApiCall("tbmp rematch", "rematch", null, callback, new object[] { matchId });
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006D6C File Offset: 0x00004F6C
		public void RegisterMatchDelegate(MatchDelegate deleg)
		{
			Logger.d("AndroidTbmpClient.RegisterMatchDelegate");
			if (deleg == null)
			{
				Logger.w("Can't register a null match delegate.");
				return;
			}
			this.mMatchDelegate = deleg;
			if (this.mMatchFromNotification != null)
			{
				Logger.d("Delivering pending match to the newly registered delegate.");
				TurnBasedMatch match = this.mMatchFromNotification;
				this.mMatchFromNotification = null;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					deleg(match, true);
				});
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006DF8 File Offset: 0x00004FF8
		private void OnSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria, Action<bool, TurnBasedMatch> callback, int variant)
		{
			Logger.d(string.Concat(new object[] { "AndroidTbmpClient.OnSelectOpponentsResult, success=", success, ", hasAutoMatch=", hasAutoMatch }));
			if (!success)
			{
				Logger.w("Tbmp select opponents dialog terminated with failure.");
				if (callback != null)
				{
					Logger.d("Reporting select-opponents dialog failure to callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						callback(false, null);
					});
				}
				return;
			}
			Logger.d("Creating TBMP match from opponents received from dialog.");
			this.mClient.CallClientApi("create match w/ opponents from dialog", delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, "createMatch");
				resultProxy.SetMatchCallback(callback);
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.TbmpUtils");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("create", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					opponents,
					variant,
					(!hasAutoMatch) ? null : autoMatchCriteria
				}))
				{
					androidJavaObject.Call("setResultCallback", new object[] { resultProxy });
				}
			}, delegate(bool ok)
			{
				if (!ok)
				{
					Logger.w("Failed to create match w/ opponents from dialog: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006ED8 File Offset: 0x000050D8
		private void OnInvitationInboxResult(bool success, string invitationId, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d(string.Concat(new object[] { "AndroidTbmpClient.OnInvitationInboxResult, success=", success, ", invitationId=", invitationId }));
			if (!success)
			{
				Logger.w("Tbmp invitation inbox returned failure result.");
				if (callback != null)
				{
					Logger.d("Reporting tbmp invitation inbox failure to callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						callback(false, null);
					});
				}
				return;
			}
			Logger.d("Accepting invite received from inbox: " + invitationId);
			this.TbmpApiCall("accept invite returned from inbox", "acceptInvitation", null, callback, new object[] { invitationId });
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006F88 File Offset: 0x00005188
		private void OnInvitationInboxTurnBasedMatch(AndroidJavaObject matchObj, Action<bool, TurnBasedMatch> callback)
		{
			Logger.d("AndroidTbmpClient.OnInvitationTurnBasedMatch");
			Logger.d("Converting received match to our format...");
			TurnBasedMatch match = JavaUtil.ConvertMatch(this.mClient.PlayerId, matchObj);
			Logger.d("Resulting match: " + match);
			if (callback != null)
			{
				Logger.d("Invoking match callback w/ success.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					callback(true, match);
				});
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007008 File Offset: 0x00005208
		internal void HandleMatchFromNotification(TurnBasedMatch match)
		{
			Logger.d("AndroidTbmpClient.HandleMatchFromNotification");
			Logger.d("Got match from notification: " + match);
			if (this.mMatchDelegate != null)
			{
				Logger.d("Delivering match directly to match delegate.");
				MatchDelegate del = this.mMatchDelegate;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					del(match, true);
				});
			}
			else
			{
				Logger.d("Since we have no match delegate, holding on to the match until we have one.");
				this.mMatchFromNotification = match;
			}
		}

		// Token: 0x04000083 RID: 131
		private AndroidClient mClient;

		// Token: 0x04000084 RID: 132
		private int mMaxMatchDataSize;

		// Token: 0x04000085 RID: 133
		private TurnBasedMatch mMatchFromNotification;

		// Token: 0x04000086 RID: 134
		private MatchDelegate mMatchDelegate;

		// Token: 0x02000027 RID: 39
		private class ResultProxy : AndroidJavaProxy
		{
			// Token: 0x0600017F RID: 383 RVA: 0x0000709C File Offset: 0x0000529C
			internal ResultProxy(AndroidTbmpClient owner, string method)
				: base("com.google.android.gms.common.api.ResultCallback")
			{
				this.mOwner = owner;
				this.mSuccessCodes.Add(0);
				this.mSuccessCodes.Add(5);
				this.mSuccessCodes.Add(3);
				this.mMethod = method;
			}

			// Token: 0x06000180 RID: 384 RVA: 0x000070FC File Offset: 0x000052FC
			public void SetSuccessCallback(Action<bool> callback)
			{
				this.mSuccessCallback = callback;
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00007108 File Offset: 0x00005308
			public void SetMatchCallback(Action<bool, TurnBasedMatch> callback)
			{
				this.mMatchCallback = callback;
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00007114 File Offset: 0x00005314
			public void AddSuccessCodes(params int[] codes)
			{
				foreach (int num in codes)
				{
					this.mSuccessCodes.Add(num);
				}
			}

			// Token: 0x06000183 RID: 387 RVA: 0x00007148 File Offset: 0x00005348
			public void onResult(AndroidJavaObject result)
			{
				Logger.d("ResultProxy got result for method: " + this.mMethod);
				int statusCode = JavaUtil.GetStatusCode(result);
				bool isSuccess = this.mSuccessCodes.Contains(statusCode);
				TurnBasedMatch match = null;
				if (isSuccess)
				{
					Logger.d(string.Concat(new object[] { "SUCCESS result from method ", this.mMethod, ": ", statusCode }));
					if (this.mMatchCallback != null)
					{
						Logger.d("Attempting to get match from result of " + this.mMethod);
						AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getMatch", new object[0]);
						if (androidJavaObject != null)
						{
							Logger.d("Successfully got match from result of " + this.mMethod);
							match = JavaUtil.ConvertMatch(this.mOwner.mClient.PlayerId, androidJavaObject);
							androidJavaObject.Dispose();
						}
						else
						{
							Logger.w("Got a NULL match from result of " + this.mMethod);
						}
					}
				}
				else
				{
					Logger.w(string.Concat(new object[] { "ERROR result from ", this.mMethod, ": ", statusCode }));
				}
				if (this.mSuccessCallback != null)
				{
					Logger.d(string.Concat(new object[] { "Invoking success callback (success=", isSuccess, ") for result of method ", this.mMethod }));
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mSuccessCallback(isSuccess);
					});
				}
				if (this.mMatchCallback != null)
				{
					Logger.d(string.Concat(new object[]
					{
						"Invoking match callback for result of method ",
						this.mMethod,
						": (success=",
						isSuccess,
						", match=",
						(match != null) ? match.ToString() : "(null)"
					}));
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mMatchCallback(isSuccess, match);
					});
				}
			}

			// Token: 0x04000087 RID: 135
			private AndroidTbmpClient mOwner;

			// Token: 0x04000088 RID: 136
			private string mMethod = "?";

			// Token: 0x04000089 RID: 137
			private Action<bool> mSuccessCallback;

			// Token: 0x0400008A RID: 138
			private Action<bool, TurnBasedMatch> mMatchCallback;

			// Token: 0x0400008B RID: 139
			private List<int> mSuccessCodes = new List<int>();
		}

		// Token: 0x02000028 RID: 40
		private class SelectOpponentsProxy : AndroidJavaProxy
		{
			// Token: 0x06000184 RID: 388 RVA: 0x00007368 File Offset: 0x00005568
			internal SelectOpponentsProxy(AndroidTbmpClient owner, Action<bool, TurnBasedMatch> callback, int variant)
				: base("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity$Listener")
			{
				this.mOwner = owner;
				this.mCallback = callback;
				this.mVariant = variant;
			}

			// Token: 0x06000185 RID: 389 RVA: 0x00007398 File Offset: 0x00005598
			public void onSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
			{
				this.mOwner.OnSelectOpponentsResult(success, opponents, hasAutoMatch, autoMatchCriteria, this.mCallback, this.mVariant);
			}

			// Token: 0x0400008C RID: 140
			private AndroidTbmpClient mOwner;

			// Token: 0x0400008D RID: 141
			private Action<bool, TurnBasedMatch> mCallback;

			// Token: 0x0400008E RID: 142
			private int mVariant;
		}

		// Token: 0x02000029 RID: 41
		private class InvitationInboxProxy : AndroidJavaProxy
		{
			// Token: 0x06000186 RID: 390 RVA: 0x000073B8 File Offset: 0x000055B8
			internal InvitationInboxProxy(AndroidTbmpClient owner, Action<bool, TurnBasedMatch> callback)
				: base("com.google.example.games.pluginsupport.InvitationInboxHelperActivity$Listener")
			{
				this.mOwner = owner;
				this.mCallback = callback;
			}

			// Token: 0x06000187 RID: 391 RVA: 0x000073D4 File Offset: 0x000055D4
			public void onInvitationInboxResult(bool success, string invitationId)
			{
				this.mOwner.OnInvitationInboxResult(success, invitationId, this.mCallback);
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000073EC File Offset: 0x000055EC
			public void onTurnBasedMatch(AndroidJavaObject match)
			{
				this.mOwner.OnInvitationInboxTurnBasedMatch(match, this.mCallback);
			}

			// Token: 0x0400008F RID: 143
			private AndroidTbmpClient mOwner;

			// Token: 0x04000090 RID: 144
			private Action<bool, TurnBasedMatch> mCallback;
		}
	}
}
