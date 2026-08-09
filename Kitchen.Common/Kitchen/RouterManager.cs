using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.NetworkSupport;
using Kitchen.Serializers;
using UnityEngine;
using Utility;

namespace Kitchen
{
	// Token: 0x02000542 RID: 1346
	[FilterModes(AllowedModes = GameSetupMode.All)]
	public class RouterManager : GenericSystemBase
	{
		// Token: 0x06000FF1 RID: 4081 RVA: 0x000426CC File Offset: 0x000408CC
		public T GetRouter<T>() where T : IViewRouter
		{
			foreach (IViewRouter viewRouter in this.Routers)
			{
				if (viewRouter is T)
				{
					return (T)((object)viewRouter);
				}
			}
			return default(T);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00042738 File Offset: 0x00040938
		public void AddInputSource(IInputSource source)
		{
			this.InputSource = source;
			this.InputSource.OnInputUpdate += this.InputSourceOnInputUpdate;
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x00042758 File Offset: 0x00040958
		public void SetViewBoundsMaintainer(ViewBoundsMaintainer vbm)
		{
			this.ViewBoundsMaintainer = vbm;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00042761 File Offset: 0x00040961
		protected override void Initialise()
		{
			base.Initialise();
			this.Routers = new List<IViewRouter>();
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00042774 File Offset: 0x00040974
		protected override void OnUpdate()
		{
			if (this.Routers != null)
			{
				foreach (IViewRouter viewRouter in this.Routers)
				{
					viewRouter.Update();
					LocalViewRouter localViewRouter = viewRouter as LocalViewRouter;
					if (localViewRouter != null)
					{
						localViewRouter.UpdateBounds(base.UIBounds);
					}
					NetworkRouter networkRouter = viewRouter as NetworkRouter;
					if (networkRouter != null && !this.CurrentNetworkTarget.IsHostMode)
					{
						if (!networkRouter.IsLive)
						{
							EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ClientRouterNotLive);
							Debug.LogWarning("Network router no longer live");
							SentryConnector.Report("Network router no longer live");
							Session.ResetGame();
							break;
						}
						if (!networkRouter.IsConnectedTo(this.CurrentNetworkTarget))
						{
							EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ClientNotConnectedToHost);
							Session.ResetGame();
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00042854 File Offset: 0x00040A54
		public void OnLateUpdate()
		{
			foreach (IViewRouter viewRouter in this.Routers)
			{
				ILateUpdateRouter lateUpdateRouter = viewRouter as ILateUpdateRouter;
				if (lateUpdateRouter != null)
				{
					lateUpdateRouter.LateUpdate();
				}
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x000428B0 File Offset: 0x00040AB0
		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (this.InputSource != null)
			{
				this.InputSource.OnInputUpdate -= this.InputSourceOnInputUpdate;
			}
			if (this.Routers != null)
			{
				foreach (IViewRouter viewRouter in this.Routers)
				{
					viewRouter.Dispose();
				}
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00042930 File Offset: 0x00040B30
		public void SetupRouters(INetworkTarget target, bool start_networked)
		{
			if (this.Routers != null)
			{
				foreach (IViewRouter viewRouter in this.Routers)
				{
					viewRouter.Dispose();
				}
				this.Routers.Clear();
			}
			else
			{
				this.Routers = new List<IViewRouter>();
			}
			this.CurrentNetworkTarget = target;
			if (target.IsHostMode)
			{
				MessagePackSerializer<List<INetworkData>> messagePackSerializer = new MessagePackSerializer<List<INetworkData>>();
				LocalViewRouter localViewRouter = new LocalViewRouter(base.AssetDirectory, base.EntityViewManager, base.UIContainer, this.ViewBoundsMaintainer, base.UIBounds);
				PerformCommandRouter performCommandRouter = new PerformCommandRouter(base.World.GetExistingSystem<PlayerManager>(), base.World);
				List<INetworkTransport> allTransports = NetworkServices.GetAllTransports();
				NetworkRouter networkRouter = new NetworkRouter(allTransports, performCommandRouter, messagePackSerializer);
				localViewRouter.SetBroadcastTarget(performCommandRouter);
				SplitRouter splitRouter = new SplitRouter();
				splitRouter.AddDestination(localViewRouter);
				splitRouter.AddDestination(networkRouter);
				LocalInputRouter localInputRouter = new LocalInputRouter(performCommandRouter);
				this.Entrypoint = splitRouter;
				this.LocalInputEntrypoint = localInputRouter;
				foreach (INetworkTransport networkTransport in allTransports)
				{
					networkTransport.Initialise();
				}
				networkRouter.StartServer(start_networked);
				this.Routers.Add(localInputRouter);
				this.Routers.Add(localViewRouter);
				this.Routers.Add(performCommandRouter);
				this.Routers.Add(networkRouter);
				this.Routers.Add(splitRouter);
				return;
			}
			Debug.LogWarning(string.Format("Trying to join {0}", target));
			MessagePackSerializer<List<INetworkData>> messagePackSerializer2 = new MessagePackSerializer<List<INetworkData>>();
			LocalViewRouter localViewRouter2 = new LocalViewRouter(base.AssetDirectory, base.EntityViewManager, base.UIContainer, this.ViewBoundsMaintainer, base.UIBounds);
			List<INetworkTransport> list = new List<INetworkTransport>();
			list.Add(NetworkServices.GetTransportForTarget(target));
			NetworkRouter networkRouter2 = new NetworkRouter(list, localViewRouter2, messagePackSerializer2);
			networkRouter2.OnRequestReconnection += delegate
			{
				Debug.LogWarning(string.Format("Automatically reconnecting to {0}", target));
				Session.JoinGame(target, true);
			};
			localViewRouter2.SetBroadcastTarget(networkRouter2);
			this.Entrypoint = localViewRouter2;
			LocalInputRouter localInputRouter2 = new LocalInputRouter(networkRouter2);
			this.LocalInputEntrypoint = localInputRouter2;
			foreach (INetworkTransport networkTransport2 in list)
			{
				networkTransport2.Initialise();
			}
			networkRouter2.JoinServer(target);
			this.Routers.Add(localInputRouter2);
			this.Routers.Add(localViewRouter2);
			this.Routers.Add(networkRouter2);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00042BE0 File Offset: 0x00040DE0
		private void InputSourceOnInputUpdate(object sender, InputUpdateEvent e)
		{
			IViewRouter localInputEntrypoint = this.LocalInputEntrypoint;
			if (localInputEntrypoint == null)
			{
				return;
			}
			localInputEntrypoint.BroadcastCommand<UserInputUpdate>(e);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00042BF8 File Offset: 0x00040DF8
		public bool HasActiveNetworkRouter()
		{
			foreach (IViewRouter viewRouter in this.Routers)
			{
				NetworkRouter networkRouter = viewRouter as NetworkRouter;
				if (networkRouter != null && networkRouter.HasTransports)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00042C5C File Offset: 0x00040E5C
		public void GetConnectedPlayers(ref List<NetworkTargetDescription> users)
		{
			foreach (IViewRouter viewRouter in this.Routers)
			{
				NetworkRouter networkRouter = viewRouter as NetworkRouter;
				if (networkRouter != null)
				{
					networkRouter.GetConnectedPlayers(ref users);
				}
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000D6E RID: 3438
		public List<IViewRouter> Routers = new List<IViewRouter>();

		// Token: 0x04000D6F RID: 3439
		public IViewRouter Entrypoint;

		// Token: 0x04000D70 RID: 3440
		public IViewRouter LocalInputEntrypoint;

		// Token: 0x04000D71 RID: 3441
		private IInputSource InputSource;

		// Token: 0x04000D72 RID: 3442
		private ViewBoundsMaintainer ViewBoundsMaintainer;

		// Token: 0x04000D73 RID: 3443
		private INetworkTarget CurrentNetworkTarget;
	}
}
