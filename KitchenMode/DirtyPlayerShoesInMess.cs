using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200052A RID: 1322
	public class DirtyPlayerShoesInMess : GenericSystemBase
	{
		// Token: 0x06000F14 RID: 3860 RVA: 0x0004008C File Offset: 0x0003E28C
		protected override void Initialise()
		{
			base.Initialise();
			this.Mess = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CAppliance),
				typeof(CSlowPlayer)
			});
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000400F4 File Offset: 0x0003E2F4
		protected override void OnUpdate()
		{
			DirtyPlayerShoesInMess.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DirtyPlayerShoesInMess.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.Has<SLayout>())
			{
				return;
			}
			CS$<>8__locals1.messes = this.Mess.ToEntityArray(Allocator.TempJob);
			CS$<>8__locals1.time = base.Time.TotalTime;
			EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, entityCommandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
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
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ctx.Playback();
			CS$<>8__locals1.ctx.Dispose();
			CS$<>8__locals1.messes.Dispose();
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00040228 File Offset: 0x0003E428
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DirtyPlayerShoesInMess.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0004024C File Offset: 0x0003E44C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPlayer>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000E52 RID: 3666
		private EntityQuery Mess;

		// Token: 0x04000E53 RID: 3667
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E54 RID: 3668
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200052C RID: 1324
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000F1B RID: 3867 RVA: 0x000402D4 File Offset: 0x0003E4D4
			internal void OriginalLambdaBody(Entity e, ref CPlayer player, in CPosition position)
			{
				CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(position);
				bool flag = false;
				int num = 0;
				foreach (Entity entity in this.messes)
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[entity];
					CSlowPlayer cslowPlayer = this._ComponentDataFromEntity_CSlowPlayer_1[entity];
					CAppliance cappliance = this._ComponentDataFromEntity_CAppliance_2[entity];
					if (cslowPlayer.Factor < 1.15f && (cposition.Position - position).sqrMagnitude < cslowPlayer.Radius * cslowPlayer.Radius && this.<>4__this.TileManager.GetRoom(cposition) == tile.RoomID)
					{
						flag = true;
						num = cappliance.ID;
						break;
					}
				}
				if (flag)
				{
					this.ctx.Set<CPlayerDirtyShoes>(e, new CPlayerDirtyShoes
					{
						TimeUntil = this.time + 3f,
						MessID = num
					});
					return;
				}
				CPlayerDirtyShoes cplayerDirtyShoes;
				if (this.<>4__this.Require<CPlayerDirtyShoes>(e, out cplayerDirtyShoes) && cplayerDirtyShoes.TimeUntil < this.time)
				{
					this.ctx.Remove<CPlayerDirtyShoes>(e);
				}
			}

			// Token: 0x06000F1C RID: 3868 RVA: 0x00040444 File Offset: 0x0003E644
			public void ReadFromDisplayClass(ref DirtyPlayerShoesInMess.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.messes = displayClass.messes;
				this.ctx = displayClass.ctx;
				this.time = displayClass.time;
			}

			// Token: 0x06000F1D RID: 3869 RVA: 0x00040476 File Offset: 0x0003E676
			public void WriteToDisplayClass(ref DirtyPlayerShoesInMess.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.messes = this.messes;
				displayClass.ctx = this.ctx;
				displayClass.time = this.time;
			}

			// Token: 0x06000F1F RID: 3871 RVA: 0x000404BC File Offset: 0x0003E6BC
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CPlayer cplayer2;
				CPlayer cplayer = ptr.runtime_player.For(entity, out cplayer2);
				CPosition cposition2;
				CPosition cposition = ptr.runtime_position.For(entity, out cposition2);
				UnsafeUtility.AsRef<DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cplayer, in cposition);
				ptr.runtime_player.WriteBack(entity, ref cplayer, ref cplayer2);
			}

			// Token: 0x06000F20 RID: 3872 RVA: 0x00040548 File Offset: 0x0003E748
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000F21 RID: 3873 RVA: 0x00040591 File Offset: 0x0003E791
			public void ScheduleTimeInitialize(DirtyPlayerShoesInMess componentSystem, ref DirtyPlayerShoesInMess.<>c__DisplayClass2_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CSlowPlayer_1 = componentSystem.GetComponentDataFromEntity<CSlowPlayer>(true);
				this._ComponentDataFromEntity_CAppliance_2 = componentSystem.GetComponentDataFromEntity<CAppliance>(true);
			}

			// Token: 0x04000E59 RID: 3673
			public DirtyPlayerShoesInMess <>4__this;

			// Token: 0x04000E5A RID: 3674
			public NativeArray<Entity> messes;

			// Token: 0x04000E5B RID: 3675
			public EntityContext ctx;

			// Token: 0x04000E5C RID: 3676
			public float time;

			// Token: 0x04000E5D RID: 3677
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x04000E5E RID: 3678
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CSlowPlayer> _ComponentDataFromEntity_CSlowPlayer_1;

			// Token: 0x04000E5F RID: 3679
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAppliance> _ComponentDataFromEntity_CAppliance_2;

			// Token: 0x04000E60 RID: 3680
			private DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E61 RID: 3681
			[NativeDisableUnsafePtrRestriction]
			private unsafe DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E62 RID: 3682
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200052D RID: 1325
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F22 RID: 3874 RVA: 0x000405C1 File Offset: 0x0003E7C1
				public void ScheduleTimeInitialize(DirtyPlayerShoesInMess componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F23 RID: 3875 RVA: 0x000405EC File Offset: 0x0003E7EC
				public DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(DirtyPlayerShoesInMess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_player = this.forParameter_player.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_position = this.forParameter_position.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000E63 RID: 3683
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E64 RID: 3684
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x04000E65 RID: 3685
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x0200052E RID: 1326
				public struct Runtimes
				{
					// Token: 0x04000E66 RID: 3686
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000E67 RID: 3687
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000E68 RID: 3688
					public LambdaParameterValueProvider_IComponentData<CPlayer>.StructuralChangeRuntime runtime_player;

					// Token: 0x04000E69 RID: 3689
					public LambdaParameterValueProvider_IComponentData<CPosition>.StructuralChangeRuntime runtime_position;
				}
			}
		}
	}
}
