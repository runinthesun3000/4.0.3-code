using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x02000020 RID: 32
	internal class AndroidRtmpClient : IRealTimeMultiplayerClient
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00004E50 File Offset: 0x00003050
		public AndroidRtmpClient(AndroidClient client)
		{
			this.mClient = client;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004E8C File Offset: 0x0000308C
		public void CreateQuickGame(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener)
		{
			Logger.d(string.Format("AndroidRtmpClient.CreateQuickGame, opponents={0}-{1}, variant={2}", minOpponents, maxOpponents, variant));
			if (!this.PrepareToCreateRoom("CreateQuickGame", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mVariant = variant;
			this.mClient.CallClientApi("rtmp create quick game", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("createQuickGame", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					minOpponents,
					maxOpponents,
					variant,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to create game because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00004F3C File Offset: 0x0000313C
		public void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener)
		{
			Logger.d(string.Format("AndroidRtmpClient.CreateWithInvitationScreen, opponents={0}-{1}, variant={2}", minOpponents, maxOpponents, variant));
			if (!this.PrepareToCreateRoom("CreateWithInvitationScreen", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mVariant = variant;
			this.mClient.CallClientApi("rtmp create with invitation screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity");
				this.mLaunchedExternalActivity = true;
				@class.CallStatic("launch", new object[]
				{
					true,
					this.mClient.GetActivity(),
					new AndroidRtmpClient.SelectOpponentsProxy(this),
					Logger.DebugLogEnabled,
					minOpponents,
					maxOpponents
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to create game because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00004FDC File Offset: 0x000031DC
		public void AcceptFromInbox(RealTimeMultiplayerListener listener)
		{
			Logger.d("AndroidRtmpClient.AcceptFromInbox.");
			if (!this.PrepareToCreateRoom("AcceptFromInbox", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mClient.CallClientApi("rtmp accept with inbox screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.InvitationInboxHelperActivity");
				this.mLaunchedExternalActivity = true;
				@class.CallStatic("launch", new object[]
				{
					true,
					this.mClient.GetActivity(),
					new AndroidRtmpClient.InvitationInboxProxy(this),
					Logger.DebugLogEnabled
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to accept from inbox because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005034 File Offset: 0x00003234
		public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener)
		{
			Logger.d("AndroidRtmpClient.AcceptInvitation " + invitationId);
			if (!this.PrepareToCreateRoom("AcceptInvitation", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("rtmp accept invitation", delegate
			{
				Logger.d("Accepting invite via support lib.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("accept", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					invitationId,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to accept invitation because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000050BC File Offset: 0x000032BC
		public void SendMessage(bool reliable, string participantId, byte[] data)
		{
			this.SendMessage(reliable, participantId, data, 0, data.Length);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000050CC File Offset: 0x000032CC
		public void SendMessageToAll(bool reliable, byte[] data)
		{
			this.SendMessage(reliable, null, data, 0, data.Length);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000050DC File Offset: 0x000032DC
		public void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
		{
			this.SendMessage(reliable, null, data, offset, length);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000050EC File Offset: 0x000032EC
		public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
		{
			Logger.d(string.Format("AndroidRtmpClient.SendMessage, reliable={0}, participantId={1}, data[]={2} bytes, offset={3}, length={4}", new object[] { reliable, participantId, data.Length, offset, length }));
			if (!this.CheckConnectedRoom("SendMessage"))
			{
				return;
			}
			if (this.mSelf != null && this.mSelf.ParticipantId.Equals(participantId))
			{
				Logger.d("Ignoring request to send message to self, " + participantId);
				return;
			}
			byte[] dataToSend = GooglePlayGames.OurUtils.Misc.GetSubsetBytes(data, offset, length);
			if (participantId == null)
			{
				List<Participant> connectedParticipants = this.GetConnectedParticipants();
				foreach (Participant participant in connectedParticipants)
				{
					if (participant.ParticipantId != null && !participant.Equals(this.mSelf))
					{
						this.SendMessage(reliable, participant.ParticipantId, dataToSend, 0, dataToSend.Length);
					}
				}
				return;
			}
			this.mClient.CallClientApi("send message to " + participantId, delegate
			{
				if (this.mRoom != null)
				{
					string text = this.mRoom.Call<string>("getRoomId", new object[0]);
					if (reliable)
					{
						this.mClient.GHManager.CallGmsApi<int>("games.Games", "RealTimeMultiplayer", "sendReliableMessage", new object[] { null, dataToSend, text, participantId });
					}
					else
					{
						this.mClient.GHManager.CallGmsApi<int>("games.Games", "RealTimeMultiplayer", "sendUnreliableMessage", new object[] { dataToSend, text, participantId });
					}
				}
				else
				{
					Logger.w("Not sending message because real-time room was torn down.");
				}
			}, null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005284 File Offset: 0x00003484
		public List<Participant> GetConnectedParticipants()
		{
			Logger.d("AndroidRtmpClient.GetConnectedParticipants");
			if (!this.CheckConnectedRoom("GetConnectedParticipants"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			List<Participant> list;
			lock (obj)
			{
				list = this.mConnectedParticipants;
			}
			return list;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000052EC File Offset: 0x000034EC
		public Participant GetParticipant(string id)
		{
			Logger.d("AndroidRtmpClient.GetParticipant: " + id);
			if (!this.CheckConnectedRoom("GetParticipant"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			List<Participant> list;
			lock (obj)
			{
				list = this.mAllParticipants;
			}
			if (list == null)
			{
				Logger.e("RtmpGetParticipant called without a valid room!");
				return null;
			}
			foreach (Participant participant in list)
			{
				if (participant.ParticipantId.Equals(id))
				{
					return participant;
				}
			}
			Logger.e("Participant not found in room! id: " + id);
			return null;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000053E0 File Offset: 0x000035E0
		public Participant GetSelf()
		{
			Logger.d("AndroidRtmpClient.GetSelf");
			if (!this.CheckConnectedRoom("GetSelf"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			Participant participant;
			lock (obj)
			{
				participant = this.mSelf;
			}
			if (participant == null)
			{
				Logger.e("Call to RtmpGetSelf() can only be made when in a room. Returning null.");
			}
			return participant;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005458 File Offset: 0x00003658
		public void LeaveRoom()
		{
			Logger.d("AndroidRtmpClient.LeaveRoom");
			if (this.mRtmpActive && this.mRoom == null)
			{
				Logger.w("AndroidRtmpClient.LeaveRoom: waiting for room; deferring leave request.");
				this.mLeaveRoomRequested = true;
			}
			else
			{
				this.mClient.CallClientApi("leave room", delegate
				{
					this.Clear("LeaveRoom called");
				}, null);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000054B8 File Offset: 0x000036B8
		public void OnStop()
		{
			if (this.mLaunchedExternalActivity)
			{
				Logger.d("OnStop: EXTERNAL ACTIVITY is pending, so not clearing RTMP.");
			}
			else
			{
				this.Clear("leaving room because game is stopping.");
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000054E0 File Offset: 0x000036E0
		public bool IsRoomConnected()
		{
			return this.mRoom != null && this.mDeliveredRoomConnected;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000054F8 File Offset: 0x000036F8
		public void DeclineInvitation(string invitationId)
		{
			Logger.d("AndroidRtmpClient.DeclineInvitation " + invitationId);
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("rtmp decline invitation", delegate
			{
				this.mClient.GHManager.CallGmsApi("games.Games", "RealTimeMultiplayer", "declineInvitation", new object[] { invitationId });
			}, delegate(bool success)
			{
				if (!success)
				{
					Logger.w("Failed to decline invitation. GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005578 File Offset: 0x00003778
		private bool PrepareToCreateRoom(string method, RealTimeMultiplayerListener listener)
		{
			if (this.mRtmpActive)
			{
				Logger.e("Cannot call " + method + " while a real-time game is active.");
				if (listener != null)
				{
					Logger.d("Notifying listener of failure to create room.");
					listener.OnRoomConnected(false);
				}
				return false;
			}
			this.mAccumulatedProgress = 0f;
			this.mLastReportedProgress = 0f;
			this.mRtmpListener = listener;
			this.mRtmpActive = true;
			return true;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000055E4 File Offset: 0x000037E4
		private bool CheckConnectedRoom(string method)
		{
			if (this.mRoom == null || !this.mDeliveredRoomConnected)
			{
				Logger.e("Method " + method + " called without a connected room. You must create or join a room AND wait until you get the OnRoomConnected(true) callback.");
				return false;
			}
			return true;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005620 File Offset: 0x00003820
		private void Clear(string reason)
		{
			Logger.d("RtmpClear: clearing RTMP (reason: " + reason + ").");
			if (this.mRoom != null)
			{
				Logger.d("RtmpClear: Room still active, so leaving room.");
				string text = this.mRoom.Call<string>("getRoomId", new object[0]);
				Logger.d("RtmpClear: room id to leave is " + text);
				this.mClient.GHManager.CallGmsApi("games.Games", "RealTimeMultiplayer", "leave", new object[]
				{
					new NoopProxy("com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener"),
					text
				});
				Logger.d("RtmpClear: left room.");
				this.mRoom = null;
			}
			else
			{
				Logger.d("RtmpClear: no room active.");
			}
			if (this.mDeliveredRoomConnected)
			{
				Logger.d("RtmpClear: looks like we must call the OnLeftRoom() callback.");
				RealTimeMultiplayerListener listener = this.mRtmpListener;
				if (listener != null)
				{
					Logger.d("Calling OnLeftRoom() callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						listener.OnLeftRoom();
					});
				}
			}
			else
			{
				Logger.d("RtmpClear: no need to call OnLeftRoom() callback.");
			}
			this.mLeaveRoomRequested = false;
			this.mDeliveredRoomConnected = false;
			this.mRoom = null;
			this.mConnectedParticipants = null;
			this.mAllParticipants = null;
			this.mSelf = null;
			this.mRtmpListener = null;
			this.mVariant = 0;
			this.mRtmpActive = false;
			this.mAccumulatedProgress = 0f;
			this.mLastReportedProgress = 0f;
			this.mLaunchedExternalActivity = false;
			Logger.d("RtmpClear: RTMP cleared.");
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005798 File Offset: 0x00003998
		private string[] SubtractParticipants(List<Participant> a, List<Participant> b)
		{
			List<string> list = new List<string>();
			if (a != null)
			{
				foreach (Participant participant in a)
				{
					list.Add(participant.ParticipantId);
				}
			}
			if (b != null)
			{
				foreach (Participant participant2 in b)
				{
					if (list.Contains(participant2.ParticipantId))
					{
						list.Remove(participant2.ParticipantId);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005880 File Offset: 0x00003A80
		private void UpdateRoom()
		{
			List<AndroidJavaObject> list = new List<AndroidJavaObject>();
			Logger.d("UpdateRoom: Updating our cached data about the room.");
			string text = this.mRoom.Call<string>("getRoomId", new object[0]);
			Logger.d("UpdateRoom: room id: " + text);
			Logger.d("UpdateRoom: querying for my player ID.");
			string text2 = this.mClient.GHManager.CallGmsApi<string>("games.Games", "Players", "getCurrentPlayerId", new object[0]);
			Logger.d("UpdateRoom: my player ID is: " + text2);
			Logger.d("UpdateRoom: querying for my participant ID in the room.");
			string text3 = this.mRoom.Call<string>("getParticipantId", new object[] { text2 });
			Logger.d("UpdateRoom: my participant ID is: " + text3);
			AndroidJavaObject androidJavaObject = this.mRoom.Call<AndroidJavaObject>("getParticipantIds", new object[0]);
			list.Add(androidJavaObject);
			int num = androidJavaObject.Call<int>("size", new object[0]);
			Logger.d("UpdateRoom: # participants: " + num);
			List<Participant> list2 = new List<Participant>();
			List<Participant> list3 = new List<Participant>();
			this.mSelf = null;
			for (int i = 0; i < num; i++)
			{
				Logger.d("UpdateRoom: querying participant #" + i);
				string text4 = androidJavaObject.Call<string>("get", new object[] { i });
				Logger.d(string.Concat(new object[] { "UpdateRoom: participant #", i, " has id: ", text4 }));
				AndroidJavaObject androidJavaObject2 = this.mRoom.Call<AndroidJavaObject>("getParticipant", new object[] { text4 });
				list.Add(androidJavaObject2);
				Participant participant = JavaUtil.ConvertParticipant(androidJavaObject2);
				list3.Add(participant);
				if (participant.ParticipantId.Equals(text3))
				{
					Logger.d("Participant is SELF.");
					this.mSelf = participant;
				}
				if (participant.IsConnectedToRoom)
				{
					list2.Add(participant);
				}
			}
			if (this.mSelf == null)
			{
				Logger.e("List of room participants did not include self,  participant id: " + text3 + ", player id: " + text2);
				this.mSelf = new Participant("?", text3, Participant.ParticipantStatus.Unknown, new Player("?", text2), false);
			}
			list2.Sort();
			list3.Sort();
			object obj = this.mParticipantListsLock;
			string[] array;
			string[] array2;
			lock (obj)
			{
				array = this.SubtractParticipants(list2, this.mConnectedParticipants);
				array2 = this.SubtractParticipants(this.mConnectedParticipants, list2);
				this.mConnectedParticipants = list2;
				this.mAllParticipants = list3;
				Logger.d("UpdateRoom: participant list now has " + this.mConnectedParticipants.Count + " participants.");
			}
			Logger.d("UpdateRoom: cleanup.");
			foreach (AndroidJavaObject androidJavaObject3 in list)
			{
				androidJavaObject3.Dispose();
			}
			Logger.d("UpdateRoom: newly connected participants: " + array.Length);
			Logger.d("UpdateRoom: newly disconnected participants: " + array2.Length);
			if (this.mDeliveredRoomConnected)
			{
				if (array.Length > 0 && this.mRtmpListener != null)
				{
					Logger.d("UpdateRoom: calling OnPeersConnected callback");
					this.mRtmpListener.OnPeersConnected(array);
				}
				if (array2.Length > 0 && this.mRtmpListener != null)
				{
					Logger.d("UpdateRoom: calling OnPeersDisconnected callback");
					this.mRtmpListener.OnPeersDisconnected(array2);
				}
			}
			if (this.mLeaveRoomRequested)
			{
				this.Clear("deferred leave-room request");
			}
			if (!this.mDeliveredRoomConnected)
			{
				this.DeliverRoomSetupProgressUpdate();
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005C74 File Offset: 0x00003E74
		private void FailRoomSetup(string reason)
		{
			Logger.d("Failing room setup: " + reason);
			RealTimeMultiplayerListener listener = this.mRtmpListener;
			this.Clear("Room setup failed: " + reason);
			if (listener != null)
			{
				Logger.d("Invoking callback OnRoomConnected(false) to signal failure.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					listener.OnRoomConnected(false);
				});
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005CDC File Offset: 0x00003EDC
		private bool CheckRtmpActive(string method)
		{
			if (!this.mRtmpActive)
			{
				Logger.d("Got call to " + method + " with RTMP inactive. Ignoring.");
				return false;
			}
			return true;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005D04 File Offset: 0x00003F04
		private void OnJoinedRoom(int statusCode, AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnJoinedRoom, status " + statusCode);
			if (!this.CheckRtmpActive("OnJoinedRoom"))
			{
				return;
			}
			this.mRoom = room;
			this.mAccumulatedProgress += 20f;
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnJoinedRoom error code " + statusCode);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005D6C File Offset: 0x00003F6C
		private void OnLeftRoom(int statusCode, AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnLeftRoom, status " + statusCode);
			if (!this.CheckRtmpActive("OnLeftRoom"))
			{
				return;
			}
			this.Clear("Got OnLeftRoom " + statusCode);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005DB8 File Offset: 0x00003FB8
		private void OnRoomConnected(int statusCode, AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnRoomConnected, status " + statusCode);
			if (!this.CheckRtmpActive("OnRoomConnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnRoomConnected error code " + statusCode);
			}
			else
			{
				Logger.d("AndroidClient.OnRoomConnected: room setup succeeded!");
				RealTimeMultiplayerListener listener = this.mRtmpListener;
				if (listener != null)
				{
					Logger.d("Invoking callback OnRoomConnected(true) to report success.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mDeliveredRoomConnected = true;
						listener.OnRoomConnected(true);
					});
				}
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005E64 File Offset: 0x00004064
		private void OnRoomCreated(int statusCode, AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnRoomCreated, status " + statusCode);
			if (!this.CheckRtmpActive("OnRoomCreated"))
			{
				return;
			}
			this.mRoom = room;
			this.mAccumulatedProgress += 20f;
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnRoomCreated error code " + statusCode);
			}
			this.UpdateRoom();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005ED4 File Offset: 0x000040D4
		private void OnConnectedToRoom(AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnConnectedToRoom");
			if (!this.CheckRtmpActive("OnConnectedToRoom"))
			{
				return;
			}
			this.mAccumulatedProgress += 10f;
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005F1C File Offset: 0x0000411C
		private void OnDisconnectedFromRoom(AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnDisconnectedFromRoom");
			if (!this.CheckRtmpActive("OnDisconnectedFromRoom"))
			{
				return;
			}
			this.Clear("Got OnDisconnectedFromRoom");
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005F50 File Offset: 0x00004150
		private void OnP2PConnected(string participantId)
		{
			Logger.d("AndroidClient.OnP2PConnected: " + participantId);
			if (!this.CheckRtmpActive("OnP2PConnected"))
			{
				return;
			}
			this.UpdateRoom();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005F7C File Offset: 0x0000417C
		private void OnP2PDisconnected(string participantId)
		{
			Logger.d("AndroidClient.OnP2PDisconnected: " + participantId);
			if (!this.CheckRtmpActive("OnP2PDisconnected"))
			{
				return;
			}
			this.UpdateRoom();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005FA8 File Offset: 0x000041A8
		private void OnPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeerDeclined");
			if (!this.CheckRtmpActive("OnPeerDeclined"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (!this.mDeliveredRoomConnected)
			{
				this.FailRoomSetup("OnPeerDeclined received during setup");
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005FF4 File Offset: 0x000041F4
		private void OnPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeerInvitedToRoom");
			if (!this.CheckRtmpActive("OnPeerInvitedToRoom"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000602C File Offset: 0x0000422C
		private void OnPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeerJoined");
			if (!this.CheckRtmpActive("OnPeerJoined"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006064 File Offset: 0x00004264
		private void OnPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeerLeft");
			if (!this.CheckRtmpActive("OnPeerLeft"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (!this.mDeliveredRoomConnected)
			{
				this.FailRoomSetup("OnPeerLeft received during setup");
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000060B0 File Offset: 0x000042B0
		private void OnPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeersConnected");
			if (!this.CheckRtmpActive("OnPeersConnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000060E8 File Offset: 0x000042E8
		private void OnPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			Logger.d("AndroidClient.OnPeersDisconnected.");
			if (!this.CheckRtmpActive("OnPeersDisconnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006120 File Offset: 0x00004320
		private void OnRoomAutoMatching(AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnRoomAutoMatching");
			if (!this.CheckRtmpActive("OnRoomAutomatching"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006158 File Offset: 0x00004358
		private void OnRoomConnecting(AndroidJavaObject room)
		{
			Logger.d("AndroidClient.OnRoomConnecting.");
			if (!this.CheckRtmpActive("OnRoomConnecting"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006190 File Offset: 0x00004390
		private void OnRealTimeMessageReceived(AndroidJavaObject message)
		{
			Logger.d("AndroidClient.OnRealTimeMessageReceived.");
			if (!this.CheckRtmpActive("OnRealTimeMessageReceived"))
			{
				return;
			}
			RealTimeMultiplayerListener listener = this.mRtmpListener;
			if (listener != null)
			{
				byte[] messageData;
				using (AndroidJavaObject androidJavaObject = message.Call<AndroidJavaObject>("getMessageData", new object[0]))
				{
					messageData = JavaUtil.ConvertByteArray(androidJavaObject);
				}
				bool isReliable = message.Call<bool>("isReliable", new object[0]);
				string senderId = message.Call<string>("getSenderParticipantId", new object[0]);
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					listener.OnRealTimeMessageReceived(isReliable, senderId, messageData);
				});
			}
			message.Dispose();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006274 File Offset: 0x00004474
		private void OnSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
		{
			Logger.d("AndroidRtmpClient.OnSelectOpponentsResult, success=" + success);
			if (!this.CheckRtmpActive("OnSelectOpponentsResult"))
			{
				return;
			}
			this.mLaunchedExternalActivity = false;
			if (!success)
			{
				Logger.w("Room setup failed because select-opponents UI failed.");
				this.FailRoomSetup("Select opponents UI failed.");
				return;
			}
			this.mClient.CallClientApi("creating room w/ select-opponents result", delegate
			{
				Logger.d("Creating room via support lib's RtmpUtil.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("create", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					opponents,
					this.mVariant,
					(!hasAutoMatch) ? null : autoMatchCriteria,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool ok)
			{
				if (!ok)
				{
					this.FailRoomSetup("GoogleApiClient lost connection");
				}
			});
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006318 File Offset: 0x00004518
		private void OnInvitationInboxResult(bool success, string invitationId)
		{
			Logger.d(string.Concat(new object[] { "AndroidRtmpClient.OnInvitationInboxResult, success=", success, ", invitationId=", invitationId }));
			if (!this.CheckRtmpActive("OnInvitationInboxResult"))
			{
				return;
			}
			this.mLaunchedExternalActivity = false;
			if (!success || invitationId == null || invitationId.Length == 0)
			{
				Logger.w("Failed to setup room because invitation inbox UI failed.");
				this.FailRoomSetup("Invitation inbox UI failed.");
				return;
			}
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("accept invite from inbox", delegate
			{
				Logger.d("Accepting invite from inbox via support lib.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("accept", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					invitationId,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool ok)
			{
				if (!ok)
				{
					this.FailRoomSetup("GoogleApiClient lost connection.");
				}
			});
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000063F4 File Offset: 0x000045F4
		private void DeliverRoomSetupProgressUpdate()
		{
			Logger.d("AndroidRtmpClient: DeliverRoomSetupProgressUpdate");
			if (!this.mRtmpActive || this.mRoom == null || this.mDeliveredRoomConnected)
			{
				return;
			}
			float progress = this.CalcRoomSetupPercentage();
			if (progress < this.mLastReportedProgress)
			{
				progress = this.mLastReportedProgress;
			}
			else
			{
				this.mLastReportedProgress = progress;
			}
			Logger.d("room setup progress: " + progress + "%");
			if (this.mRtmpListener != null)
			{
				Logger.d("Delivering progress to callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mRtmpListener.OnRoomSetupProgress(progress);
				});
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000064BC File Offset: 0x000046BC
		private float CalcRoomSetupPercentage()
		{
			if (!this.mRtmpActive || this.mRoom == null)
			{
				return 0f;
			}
			if (this.mDeliveredRoomConnected)
			{
				return 100f;
			}
			float num = this.mAccumulatedProgress;
			if (num > 50f)
			{
				num = 50f;
			}
			float num2 = 100f - num;
			int num3 = ((this.mAllParticipants != null) ? this.mAllParticipants.Count : 0);
			int num4 = ((this.mConnectedParticipants != null) ? this.mConnectedParticipants.Count : 0);
			if (num3 == 0)
			{
				return num;
			}
			return num + num2 * ((float)num4 / (float)num3);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006564 File Offset: 0x00004764
		internal void OnSignInSucceeded()
		{
		}

		// Token: 0x0400006F RID: 111
		private AndroidClient mClient;

		// Token: 0x04000070 RID: 112
		private AndroidJavaObject mRoom;

		// Token: 0x04000071 RID: 113
		private RealTimeMultiplayerListener mRtmpListener;

		// Token: 0x04000072 RID: 114
		private bool mRtmpActive;

		// Token: 0x04000073 RID: 115
		private bool mLaunchedExternalActivity;

		// Token: 0x04000074 RID: 116
		private bool mDeliveredRoomConnected;

		// Token: 0x04000075 RID: 117
		private bool mLeaveRoomRequested;

		// Token: 0x04000076 RID: 118
		private int mVariant;

		// Token: 0x04000077 RID: 119
		private object mParticipantListsLock = new object();

		// Token: 0x04000078 RID: 120
		private List<Participant> mConnectedParticipants = new List<Participant>();

		// Token: 0x04000079 RID: 121
		private List<Participant> mAllParticipants = new List<Participant>();

		// Token: 0x0400007A RID: 122
		private Participant mSelf;

		// Token: 0x0400007B RID: 123
		private float mAccumulatedProgress;

		// Token: 0x0400007C RID: 124
		private float mLastReportedProgress;

		// Token: 0x02000021 RID: 33
		private class RoomUpdateProxy : AndroidJavaProxy
		{
			// Token: 0x06000151 RID: 337 RVA: 0x00006600 File Offset: 0x00004800
			internal RoomUpdateProxy(AndroidRtmpClient owner)
				: base("com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06000152 RID: 338 RVA: 0x00006614 File Offset: 0x00004814
			public void onJoinedRoom(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnJoinedRoom(statusCode, room);
			}

			// Token: 0x06000153 RID: 339 RVA: 0x00006624 File Offset: 0x00004824
			public void onLeftRoom(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnLeftRoom(statusCode, room);
			}

			// Token: 0x06000154 RID: 340 RVA: 0x00006634 File Offset: 0x00004834
			public void onRoomConnected(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnRoomConnected(statusCode, room);
			}

			// Token: 0x06000155 RID: 341 RVA: 0x00006644 File Offset: 0x00004844
			public void onRoomCreated(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnRoomCreated(statusCode, room);
			}

			// Token: 0x0400007E RID: 126
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x02000022 RID: 34
		private class RoomStatusUpdateProxy : AndroidJavaProxy
		{
			// Token: 0x06000156 RID: 342 RVA: 0x00006654 File Offset: 0x00004854
			internal RoomStatusUpdateProxy(AndroidRtmpClient owner)
				: base("com.google.android.gms.games.multiplayer.realtime.RoomStatusUpdateListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06000157 RID: 343 RVA: 0x00006668 File Offset: 0x00004868
			public void onConnectedToRoom(AndroidJavaObject room)
			{
				this.mOwner.OnConnectedToRoom(room);
			}

			// Token: 0x06000158 RID: 344 RVA: 0x00006678 File Offset: 0x00004878
			public void onDisconnectedFromRoom(AndroidJavaObject room)
			{
				this.mOwner.OnDisconnectedFromRoom(room);
			}

			// Token: 0x06000159 RID: 345 RVA: 0x00006688 File Offset: 0x00004888
			public void onP2PConnected(string participantId)
			{
				this.mOwner.OnP2PConnected(participantId);
			}

			// Token: 0x0600015A RID: 346 RVA: 0x00006698 File Offset: 0x00004898
			public void onP2PDisconnected(string participantId)
			{
				this.mOwner.OnP2PDisconnected(participantId);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x000066A8 File Offset: 0x000048A8
			public void onPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerDeclined(room, participantIds);
			}

			// Token: 0x0600015C RID: 348 RVA: 0x000066B8 File Offset: 0x000048B8
			public void onPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerInvitedToRoom(room, participantIds);
			}

			// Token: 0x0600015D RID: 349 RVA: 0x000066C8 File Offset: 0x000048C8
			public void onPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerJoined(room, participantIds);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x000066D8 File Offset: 0x000048D8
			public void onPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerLeft(room, participantIds);
			}

			// Token: 0x0600015F RID: 351 RVA: 0x000066E8 File Offset: 0x000048E8
			public void onPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeersConnected(room, participantIds);
			}

			// Token: 0x06000160 RID: 352 RVA: 0x000066F8 File Offset: 0x000048F8
			public void onPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeersDisconnected(room, participantIds);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x00006708 File Offset: 0x00004908
			public void onRoomAutoMatching(AndroidJavaObject room)
			{
				this.mOwner.OnRoomAutoMatching(room);
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00006718 File Offset: 0x00004918
			public void onRoomConnecting(AndroidJavaObject room)
			{
				this.mOwner.OnRoomConnecting(room);
			}

			// Token: 0x0400007F RID: 127
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x02000023 RID: 35
		private class RealTimeMessageReceivedProxy : AndroidJavaProxy
		{
			// Token: 0x06000163 RID: 355 RVA: 0x00006728 File Offset: 0x00004928
			internal RealTimeMessageReceivedProxy(AndroidRtmpClient owner)
				: base("com.google.android.gms.games.multiplayer.realtime.RealTimeMessageReceivedListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06000164 RID: 356 RVA: 0x0000673C File Offset: 0x0000493C
			public void onRealTimeMessageReceived(AndroidJavaObject message)
			{
				this.mOwner.OnRealTimeMessageReceived(message);
			}

			// Token: 0x04000080 RID: 128
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x02000024 RID: 36
		private class SelectOpponentsProxy : AndroidJavaProxy
		{
			// Token: 0x06000165 RID: 357 RVA: 0x0000674C File Offset: 0x0000494C
			internal SelectOpponentsProxy(AndroidRtmpClient owner)
				: base("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity$Listener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06000166 RID: 358 RVA: 0x00006760 File Offset: 0x00004960
			public void onSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
			{
				this.mOwner.OnSelectOpponentsResult(success, opponents, hasAutoMatch, autoMatchCriteria);
			}

			// Token: 0x04000081 RID: 129
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x02000025 RID: 37
		private class InvitationInboxProxy : AndroidJavaProxy
		{
			// Token: 0x06000167 RID: 359 RVA: 0x00006774 File Offset: 0x00004974
			internal InvitationInboxProxy(AndroidRtmpClient owner)
				: base("com.google.example.games.pluginsupport.InvitationInboxHelperActivity$Listener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06000168 RID: 360 RVA: 0x00006788 File Offset: 0x00004988
			public void onInvitationInboxResult(bool success, string invitationId)
			{
				this.mOwner.OnInvitationInboxResult(success, invitationId);
			}

			// Token: 0x06000169 RID: 361 RVA: 0x00006798 File Offset: 0x00004998
			public void onTurnBasedMatch(AndroidJavaObject match)
			{
				Logger.e("Bug: RTMP proxy got onTurnBasedMatch(). Shouldn't happen. Ignoring.");
			}

			// Token: 0x04000082 RID: 130
			private AndroidRtmpClient mOwner;
		}
	}
}
