using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000223 RID: 547
	public class MoveProvidersIntoHolders : GameSystemBase
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x00018404 File Offset: 0x00016604
		protected override void OnUpdate()
		{
			MoveProvidersIntoHolders.<>c__DisplayClass0_0 CS$<>8__locals1 = default(MoveProvidersIntoHolders.<>c__DisplayClass0_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000184C8 File Offset: 0x000166C8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoveProvidersIntoHolders.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00018500 File Offset: 0x00016700
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemHolder>(),
				ComponentType.ReadWrite<CItemProvider>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000504 RID: 1284
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000505 RID: 1285
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000225 RID: 549
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005CC RID: 1484 RVA: 0x00018588 File Offset: 0x00016788
			internal void OriginalLambdaBody(Entity e, ref CItemHolder holder, ref CItemProvider provider)
			{
				if (!provider.AutoPlaceOnHolder)
				{
					return;
				}
				if (holder.HeldItem != default(Entity))
				{
					return;
				}
				if (provider.Maximum > 0 && provider.Available == 0)
				{
					return;
				}
				Entity entity = this.ctx.CreateItem(provider.ProvidedItem);
				this.ctx.UpdateHolder(entity, e);
				if (provider.Maximum > 0)
				{
					provider.Available--;
				}
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x000185FA File Offset: 0x000167FA
			public void ReadFromDisplayClass(ref MoveProvidersIntoHolders.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x00018608 File Offset: 0x00016808
			public void WriteToDisplayClass(ref MoveProvidersIntoHolders.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x00018618 File Offset: 0x00016818
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005D0 RID: 1488 RVA: 0x0001865C File Offset: 0x0001685C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i), runtimes.runtime_provider.For(i));
				}
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x000186CF File Offset: 0x000168CF
			public void ScheduleTimeInitialize(MoveProvidersIntoHolders componentSystem, ref MoveProvidersIntoHolders.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060005D2 RID: 1490 RVA: 0x000186E8 File Offset: 0x000168E8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000507 RID: 1287
			public EntityContext ctx;

			// Token: 0x04000508 RID: 1288
			private MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000509 RID: 1289
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400050A RID: 1290
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000226 RID: 550
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005D3 RID: 1491 RVA: 0x00018709 File Offset: 0x00016909
				public void ScheduleTimeInitialize(MoveProvidersIntoHolders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060005D4 RID: 1492 RVA: 0x00018734 File Offset: 0x00016934
				public MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveProvidersIntoHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400050B RID: 1291
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400050C RID: 1292
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x0400050D RID: 1293
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x02000227 RID: 551
				public struct Runtimes
				{
					// Token: 0x0400050E RID: 1294
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400050F RID: 1295
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000510 RID: 1296
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
				}
			}
		}
	}
}
