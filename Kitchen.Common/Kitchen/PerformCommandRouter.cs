using System;
using System.Collections.Generic;
using Controllers;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200055F RID: 1375
	public class PerformCommandRouter : IViewRouter
	{
		// Token: 0x06001063 RID: 4195 RVA: 0x00044FB2 File Offset: 0x000431B2
		public PerformCommandRouter(PlayerManager pm, World world)
		{
			this.PlayerManager = pm;
			this.PauseManager = world.GetExistingSystem<PlayerPauseManager>();
			this.EntityViewManager = world.GetExistingSystem<EntityViewManager>();
			this.UpdateHandlers(world);
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00044FE0 File Offset: 0x000431E0
		public void BroadcastCommand<T>(T update) where T : ICommandUpdate
		{
			if (update is UserInputUpdate)
			{
				UserInputUpdate userInputUpdate = update as UserInputUpdate;
				this.PlayerManager.HandleNewInputData(userInputUpdate);
			}
			if (update is ResponseUpdateCommand)
			{
				ResponseUpdateCommand responseUpdateCommand = update as ResponseUpdateCommand;
				IHandleStateUpdates handleStateUpdates;
				if (this.Handlers.TryGetValue(responseUpdateCommand.HandleType, out handleStateUpdates))
				{
					handleStateUpdates.HandleStateUpdate(responseUpdateCommand.ViewSourceIdentifier, responseUpdateCommand.Data);
				}
				else
				{
					Debug.LogError(string.Format("No handler for type {0}", responseUpdateCommand.HandleType));
				}
			}
			if (update is ControlCommand)
			{
				ControlCommand controlCommand = update as ControlCommand;
				switch (controlCommand.Type)
				{
				case CommandType.RequestFullRefresh:
					if (controlCommand.SourceIdentifier != InputSourceIdentifier.Identifier)
					{
						this.EntityViewManager.PerformFullRefresh();
					}
					break;
				case CommandType.RequestPause:
					this.PauseManager.RequestPause(controlCommand.SourceIdentifier);
					return;
				case CommandType.RequestUnpause:
					this.PauseManager.RequestUnpause(controlCommand.SourceIdentifier);
					return;
				case CommandType.Disconnecting:
					this.PlayerManager.DisconnectPlayersOfSource(controlCommand.SourceIdentifier);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00045118 File Offset: 0x00043318
		private void UpdateHandlers(World world)
		{
			this.Handlers = new Dictionary<Type, IHandleStateUpdates>();
			foreach (ComponentSystemBase componentSystemBase in world.Systems)
			{
				IHandleStateUpdates handleStateUpdates = componentSystemBase as IHandleStateUpdates;
				if (handleStateUpdates != null)
				{
					this.Handlers[handleStateUpdates.HandleType] = handleStateUpdates;
				}
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x000034D0 File Offset: 0x000016D0
		public void BroadcastUpdate<T>(ViewIdentifier e, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x000034D0 File Offset: 0x000016D0
		public void Update()
		{
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x000034D0 File Offset: 0x000016D0
		public void Dispose()
		{
		}

		// Token: 0x04000DC5 RID: 3525
		private PlayerManager PlayerManager;

		// Token: 0x04000DC6 RID: 3526
		private PlayerPauseManager PauseManager;

		// Token: 0x04000DC7 RID: 3527
		private EntityViewManager EntityViewManager;

		// Token: 0x04000DC8 RID: 3528
		private Dictionary<Type, IHandleStateUpdates> Handlers;
	}
}
