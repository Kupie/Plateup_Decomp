using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000228 RID: 552
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	[UpdateAfter(typeof(TileManager))]
	public class DestroyDoubleOccupations : GenericSystemBase
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x00018790 File Offset: 0x00016990
		protected override void OnUpdate()
		{
			DestroyDoubleOccupations.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyDoubleOccupations.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001884C File Offset: 0x00016A4C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyDoubleOccupations.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00018884 File Offset: 0x00016A84
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAllowPlacingOver>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDoesNotOccupy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000511 RID: 1297
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000512 RID: 1298
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200022A RID: 554
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005DB RID: 1499 RVA: 0x0001891A File Offset: 0x00016B1A
			internal void OriginalLambdaBody(Entity e, in CPosition pos)
			{
				if (this.<>4__this.TileManager.GetOccupant(pos.Position, OccupancyLayer.Default) != e)
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x060005DC RID: 1500 RVA: 0x0001894C File Offset: 0x00016B4C
			public void ReadFromDisplayClass(ref DestroyDoubleOccupations.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060005DD RID: 1501 RVA: 0x00018966 File Offset: 0x00016B66
			public void WriteToDisplayClass(ref DestroyDoubleOccupations.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060005DE RID: 1502 RVA: 0x00018980 File Offset: 0x00016B80
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005DF RID: 1503 RVA: 0x000189C4 File Offset: 0x00016BC4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x060005E0 RID: 1504 RVA: 0x00018A28 File Offset: 0x00016C28
			public void ScheduleTimeInitialize(DestroyDoubleOccupations componentSystem, ref DestroyDoubleOccupations.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060005E1 RID: 1505 RVA: 0x00018A40 File Offset: 0x00016C40
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000515 RID: 1301
			public DestroyDoubleOccupations <>4__this;

			// Token: 0x04000516 RID: 1302
			public EntityCommandBuffer ecb;

			// Token: 0x04000517 RID: 1303
			private DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000518 RID: 1304
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000519 RID: 1305
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200022B RID: 555
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005E2 RID: 1506 RVA: 0x00018A61 File Offset: 0x00016C61
				public void ScheduleTimeInitialize(DestroyDoubleOccupations componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005E3 RID: 1507 RVA: 0x00018A80 File Offset: 0x00016C80
				public DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyDoubleOccupations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400051A RID: 1306
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400051B RID: 1307
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200022C RID: 556
				public struct Runtimes
				{
					// Token: 0x0400051C RID: 1308
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400051D RID: 1309
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
