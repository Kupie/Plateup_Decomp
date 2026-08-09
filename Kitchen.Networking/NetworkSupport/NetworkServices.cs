using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Platforms;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000027 RID: 39
	public static class NetworkServices
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003044 File Offset: 0x00001244
		public static HasAvailableNetworkState HasAvailableNetwork
		{
			get
			{
				if (NetworkServices.Available == null)
				{
					return HasAvailableNetworkState.NoNetworkServicesAvailable;
				}
				HasAvailableNetworkState hasAvailableNetworkState = HasAvailableNetworkState.NoNetworkServicesAvailable;
				foreach (INetworkService networkService in NetworkServices.Available)
				{
					if (networkService != null)
					{
						if (networkService.State == PlatformState.Ready)
						{
							return HasAvailableNetworkState.Success;
						}
						if (networkService.State == PlatformState.Starting || networkService.State == PlatformState.Ready || networkService.ShouldConnect)
						{
							hasAvailableNetworkState = HasAvailableNetworkState.NoNetworksReady;
						}
					}
				}
				return hasAvailableNetworkState;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000030CC File Offset: 0x000012CC
		public static T Get<T>() where T : INetworkService
		{
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				if (networkService is T)
				{
					return (T)((object)networkService);
				}
			}
			return default(T);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003138 File Offset: 0x00001338
		public static bool HasAvailableJoinCodePlatform()
		{
			using (List<INetworkService>.Enumerator enumerator = NetworkServices.Available.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.CanAcceptJoinCode)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003190 File Offset: 0x00001390
		public static List<INetworkTransport> GetAllTransports()
		{
			JoinCode joinCode = JoinCodeHelpers.Generate();
			List<INetworkTransport> list = new List<INetworkTransport>();
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				list.Add(networkService.GetNewTransport(joinCode));
			}
			return list;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000031F8 File Offset: 0x000013F8
		public static async Task<INetworkTarget> GetTargetForInvite(NetworkInviteData invite_data)
		{
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				Result<INetworkTarget> result = await networkService.CanHandleInvite(invite_data);
				if (result.Success)
				{
					return result.Value;
				}
			}
			List<INetworkService>.Enumerator enumerator = default(List<INetworkService>.Enumerator);
			return null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003240 File Offset: 0x00001440
		public static INetworkTransport GetTransportForTarget(INetworkTarget target)
		{
			JoinCode joinCode = JoinCodeHelpers.Generate();
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				if (networkService.CanHandleTarget(target))
				{
					return networkService.GetNewTransport(joinCode);
				}
			}
			return null;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000032A8 File Offset: 0x000014A8
		public static async Task<INetworkTarget> CreateTargetFromJoinCode(JoinCode join_code)
		{
			PlatformType remote_platform = join_code.SourcePlatform;
			bool needs_crossplay = PlatformSettings.RemotePlatformConnectionRequiresCrossplay(remote_platform);
			foreach (INetworkService networkService in NetworkServices.Available)
			{
				if (needs_crossplay == networkService.IsCrossplay)
				{
					Result<INetworkTarget> result = await networkService.GetTargetFromJoinCode(join_code);
					if (result.Success)
					{
						return result.Value;
					}
				}
			}
			List<INetworkService>.Enumerator enumerator = default(List<INetworkService>.Enumerator);
			if (!needs_crossplay)
			{
				foreach (INetworkService networkService2 in NetworkServices.Available)
				{
					if (networkService2.IsCrossplay)
					{
						Result<INetworkTarget> result2 = await networkService2.GetTargetFromJoinCode(join_code);
						if (result2.Success)
						{
							return result2.Value;
						}
					}
				}
				enumerator = default(List<INetworkService>.Enumerator);
			}
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.UnableToFindService, string.Format("{0} (Platform: {1}, Crossplay: {2}), checked {3} services", new object[]
			{
				join_code,
				remote_platform,
				needs_crossplay,
				NetworkServices.Available.Count
			}));
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000032ED File Offset: 0x000014ED
		public static int GetMaxJoinCodeLength()
		{
			return JoinCodeHelpers.FullLength;
		}

		// Token: 0x04000072 RID: 114
		public static List<INetworkService> Available = new List<INetworkService>();

		// Token: 0x04000073 RID: 115
		public static bool HasCrossplayEnabled;
	}
}
