using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003EC RID: 1004
	public class PlayerPauseManager : GenericSystemBase
	{
		// Token: 0x06000B28 RID: 2856 RVA: 0x000319AA File Offset: 0x0002FBAA
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x000319DA File Offset: 0x0002FBDA
		public void RequestPause(int source_identifier)
		{
			this.RequestPauseSet.Add(source_identifier);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000319E9 File Offset: 0x0002FBE9
		public void RequestUnpause(int source_identifier)
		{
			this.RequestPauseSet.Remove(source_identifier);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000319F8 File Offset: 0x0002FBF8
		private void SetPausedState(bool paused)
		{
			Entity singletonEntity = this._SingletonEntityQuery_SPlayerPauseRequest_7.GetSingletonEntity();
			if (base.HasComponent<CGamePauseRequest>(singletonEntity))
			{
				if (!paused)
				{
					base.EntityManager.RemoveComponent<CGamePauseRequest>(singletonEntity);
					return;
				}
			}
			else if (paused)
			{
				this.PauseTime = base.Time.TotalTime;
				base.EntityManager.AddComponent<CGamePauseRequest>(singletonEntity);
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00031A8C File Offset: 0x0002FC8C
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<PlayerPauseManager.SPlayerPauseRequest>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(PlayerPauseManager.SPlayerPauseRequest) });
			}
			this.PrunePausePlayers();
			this.SetPausedState(this.RequestPauseSet.Count != 0);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00031AE8 File Offset: 0x0002FCE8
		private void PrunePausePlayers()
		{
			NativeArray<CPlayer> nativeArray = this.Players.ToComponentDataArray<CPlayer>(Allocator.Temp);
			this.TempSet.Clear();
			foreach (CPlayer cplayer in nativeArray)
			{
				if (this.RequestPauseSet.Contains(cplayer.InputSource))
				{
					this.TempSet.Add(cplayer.InputSource);
				}
			}
			HashSet<int> tempSet = this.TempSet;
			HashSet<int> requestPauseSet = this.RequestPauseSet;
			this.RequestPauseSet = tempSet;
			this.TempSet = requestPauseSet;
			nativeArray.Dispose();
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00031BB2 File Offset: 0x0002FDB2
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPlayerPauseRequest_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<PlayerPauseManager.SPlayerPauseRequest>() });
		}

		// Token: 0x04000A2B RID: 2603
		private const float AnyoneCanUnpauseTimeout = 10f;

		// Token: 0x04000A2C RID: 2604
		private HashSet<int> RequestPauseSet = new HashSet<int>();

		// Token: 0x04000A2D RID: 2605
		private HashSet<int> TempSet = new HashSet<int>();

		// Token: 0x04000A2E RID: 2606
		private float PauseTime;

		// Token: 0x04000A2F RID: 2607
		private EntityQuery Players;

		// Token: 0x04000A30 RID: 2608
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPlayerPauseRequest_7;

		// Token: 0x020003ED RID: 1005
		private struct SPlayerPauseRequest : IComponentData
		{
		}
	}
}
