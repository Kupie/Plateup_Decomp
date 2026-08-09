using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Controllers;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200054F RID: 1359
	public class LocalInputRouter : IViewRouter
	{
		// Token: 0x0600100C RID: 4108 RVA: 0x00042D42 File Offset: 0x00040F42
		public LocalInputRouter(IViewRouter target)
		{
			this.InputTarget = target;
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00042D5C File Offset: 0x00040F5C
		private void EnsurePlayer(int player_id)
		{
			if (!Players.Main.Has(player_id))
			{
				if (!PlatformSettings.UseAdvancedProfilesMode)
				{
					PlatformUser platformUser = InputSourceIdentifier.Default.GetPlatformUser(player_id);
					if (platformUser.IsValidUser)
					{
						PlayerProfile playerProfile = ProfileAccessor.EnsureProfile(platformUser);
						Players.Main.AddLocalPlayer(player_id, playerProfile.Identifier);
						return;
					}
				}
				Players.Main.AddLocalPlayer(player_id, default(ProfileIdentifier));
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00042DBF File Offset: 0x00040FBF
		private void RemovePlayer(int player_id)
		{
			Players.Main.RemoveLocalPlayer(player_id);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00042DCC File Offset: 0x00040FCC
		public void BroadcastCommand<T>(T update) where T : ICommandUpdate
		{
			if (update is UserInputUpdate)
			{
				UserInputUpdate userInputUpdate = update as UserInputUpdate;
				if (userInputUpdate.Data.State.Request == GameStateRequest.Disconnect)
				{
					this.RemovePlayer(userInputUpdate.Data.User);
				}
				else if (userInputUpdate.Data.State.IsAnyButtonHeldOrPressed)
				{
					this.EnsurePlayer(userInputUpdate.Data.User);
					Players.Main.ApplyBindings(userInputUpdate.Data.User);
				}
				ValueTuple<SourceIdentifier, int> valueTuple = new ValueTuple<SourceIdentifier, int>(userInputUpdate.SourceIdentifier, userInputUpdate.Data.User);
				ValueTuple<float, InputState> valueTuple2;
				if (this.PreviousUpdates.TryGetValue(valueTuple, out valueTuple2) && Time.realtimeSinceStartup - valueTuple2.Item1 < 1f && valueTuple2.Item2.ApproximatelyEqual(userInputUpdate.Data.State))
				{
					return;
				}
				this.PreviousUpdates[valueTuple] = new ValueTuple<float, InputState>(Time.realtimeSinceStartup, userInputUpdate.Data.State);
			}
			IViewRouter inputTarget = this.InputTarget;
			if (inputTarget == null)
			{
				return;
			}
			inputTarget.BroadcastCommand<T>(update);
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00042EE4 File Offset: 0x000410E4
		public void Update()
		{
			foreach (PlatformUser platformUser in Players.Main.LocalUsers)
			{
				int userID = InputSourceIdentifier.Default.GetUserID(platformUser);
				ProfileFlags flags = Players.Main.Get(userID).Profile.Flags;
				InputSourceIdentifier.Default.SetActHoldMode(userID, (flags & ProfileFlags.UseActHoldMode) > ProfileFlags.None);
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x000034D0 File Offset: 0x000016D0
		public void BroadcastUpdate<T>(ViewIdentifier id, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x000034D0 File Offset: 0x000016D0
		public void Dispose()
		{
		}

		// Token: 0x04000D92 RID: 3474
		public IViewRouter InputTarget;

		// Token: 0x04000D93 RID: 3475
		[TupleElementNames(new string[] { "id", "user", "time", "state" })]
		private Dictionary<ValueTuple<SourceIdentifier, int>, ValueTuple<float, InputState>> PreviousUpdates = new Dictionary<ValueTuple<SourceIdentifier, int>, ValueTuple<float, InputState>>();
	}
}
