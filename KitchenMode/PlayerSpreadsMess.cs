using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200052F RID: 1327
	public class PlayerSpreadsMess : GenericSystemBase
	{
		// Token: 0x06000F24 RID: 3876 RVA: 0x0004065C File Offset: 0x0003E85C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0004080D File Offset: 0x0003EA0D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PlayerSpreadsMess.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00040834 File Offset: 0x0003EA34
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPlayer>(),
				ComponentType.ReadWrite<CPlayerDirtyShoes>(),
				ComponentType.ReadOnly<CPlayerCosmetics>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000E6A RID: 3690
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E6B RID: 3691
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000530 RID: 1328
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000F29 RID: 3881 RVA: 0x000408C7 File Offset: 0x0003EAC7
			public void OriginalLambdaBody(Entity e, ref CPlayer player, ref CPlayerDirtyShoes dirty, [In] ref CPlayerCosmetics shoes, [In] ref CPosition pos)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref player, ref dirty, in shoes, in pos);
			}

			// Token: 0x06000F2B RID: 3883 RVA: 0x000408FC File Offset: 0x0003EAFC
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CPlayer cplayer2;
				CPlayer cplayer = ptr.runtime_player.For(entity, out cplayer2);
				CPlayerDirtyShoes cplayerDirtyShoes2;
				CPlayerDirtyShoes cplayerDirtyShoes = ptr.runtime_dirty.For(entity, out cplayerDirtyShoes2);
				CPlayerCosmetics cplayerCosmetics2;
				CPlayerCosmetics cplayerCosmetics = ptr.runtime_shoes.For(entity, out cplayerCosmetics2);
				CPosition cposition2;
				CPosition cposition = ptr.runtime_pos.For(entity, out cposition2);
				UnsafeUtility.AsRef<PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cplayer, ref cplayerDirtyShoes, ref cplayerCosmetics, ref cposition);
				ptr.runtime_player.WriteBack(entity, ref cplayer, ref cplayer2);
				ptr.runtime_dirty.WriteBack(entity, ref cplayerDirtyShoes, ref cplayerDirtyShoes2);
			}

			// Token: 0x06000F2C RID: 3884 RVA: 0x000409D8 File Offset: 0x0003EBD8
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000F2D RID: 3885 RVA: 0x00040A21 File Offset: 0x0003EC21
			public void ScheduleTimeInitialize(PlayerSpreadsMess componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000E6C RID: 3692
			public PlayerSpreadsMess hostInstance;

			// Token: 0x04000E6D RID: 3693
			private PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E6E RID: 3694
			[NativeDisableUnsafePtrRestriction]
			private unsafe PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E6F RID: 3695
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000531 RID: 1329
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F2E RID: 3886 RVA: 0x00040A2C File Offset: 0x0003EC2C
				public void ScheduleTimeInitialize(PlayerSpreadsMess componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_dirty.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_shoes.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F2F RID: 3887 RVA: 0x00040A7C File Offset: 0x0003EC7C
				public PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(PlayerSpreadsMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_player = this.forParameter_player.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_dirty = this.forParameter_dirty.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_shoes = this.forParameter_shoes.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_pos = this.forParameter_pos.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000E70 RID: 3696
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E71 RID: 3697
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x04000E72 RID: 3698
				private LambdaParameterValueProvider_IComponentData<CPlayerDirtyShoes> forParameter_dirty;

				// Token: 0x04000E73 RID: 3699
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_shoes;

				// Token: 0x04000E74 RID: 3700
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000532 RID: 1330
				public struct Runtimes
				{
					// Token: 0x04000E75 RID: 3701
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000E76 RID: 3702
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000E77 RID: 3703
					public LambdaParameterValueProvider_IComponentData<CPlayer>.StructuralChangeRuntime runtime_player;

					// Token: 0x04000E78 RID: 3704
					public LambdaParameterValueProvider_IComponentData<CPlayerDirtyShoes>.StructuralChangeRuntime runtime_dirty;

					// Token: 0x04000E79 RID: 3705
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.StructuralChangeRuntime runtime_shoes;

					// Token: 0x04000E7A RID: 3706
					public LambdaParameterValueProvider_IComponentData<CPosition>.StructuralChangeRuntime runtime_pos;
				}
			}
		}
	}
}
