using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000643 RID: 1603
	public class ResolveStatusChanges : GameSystemBase
	{
		// Token: 0x0600125F RID: 4703 RVA: 0x0004F55A File Offset: 0x0004D75A
		protected override void Initialise()
		{
			base.Initialise();
			this.ItemsInProcess = base.GetEntityQuery(new ComponentType[] { typeof(CItemUndergoingProcess) });
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0004F58C File Offset: 0x0004D78C
		protected override void OnUpdate()
		{
			ResolveStatusChanges.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ResolveStatusChanges.<>c__DisplayClass2_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			EntityArchetype defaultArchetype = this.DefaultArchetype;
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0004F678 File Offset: 0x0004D878
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResolveStatusChanges.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x0004F6B0 File Offset: 0x0004D8B0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemUndergoingProcess>(),
				ComponentType.ReadOnly<CItem>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001217 RID: 4631
		private EntityQuery ItemsInProcess;

		// Token: 0x04001218 RID: 4632
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001219 RID: 4633
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000645 RID: 1605
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001266 RID: 4710 RVA: 0x0004F738 File Offset: 0x0004D938
			internal void OriginalLambdaBody(Entity e, ref CItemUndergoingProcess status, in CItem item_info)
			{
				if (status.Progress >= 1f && !status.IsBeingSplit)
				{
					int num;
					if (this.data.ProcessesView.GetResultOfProcess(item_info, status.Process, out num, false) && num != 0)
					{
						this.ecb.AddComponent<CChangeItemType>(e, new CChangeItemType
						{
							NewID = num,
							ApplyProcessToComponents = status.Process
						});
						if (status.Appliance != default(Entity))
						{
							this.ecb.AddComponent<CCompletedProcess>(status.Appliance, new CCompletedProcess
							{
								Process = status.Process,
								IsBad = status.IsBad,
								Item = item_info.ID
							});
						}
						CSoundEvent.Create(this.ecb, status.IsSpecialFinish ? SoundEvent.ProcessCompleteSpecial : SoundEvent.ProcessComplete);
					}
					else
					{
						this.ecb.DestroyEntity(e);
					}
					this.ecb.RemoveComponent<CItemUndergoingProcess>(e);
				}
			}

			// Token: 0x06001267 RID: 4711 RVA: 0x0004F842 File Offset: 0x0004DA42
			public void ReadFromDisplayClass(ref ResolveStatusChanges.<>c__DisplayClass2_0 displayClass)
			{
				this.data = displayClass.data;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06001268 RID: 4712 RVA: 0x0004F85C File Offset: 0x0004DA5C
			public void WriteToDisplayClass(ref ResolveStatusChanges.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.data = this.data;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06001269 RID: 4713 RVA: 0x0004F878 File Offset: 0x0004DA78
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600126A RID: 4714 RVA: 0x0004F8BC File Offset: 0x0004DABC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_status.For(i), runtimes.runtime_item_info.For(i));
				}
			}

			// Token: 0x0600126B RID: 4715 RVA: 0x0004F92F File Offset: 0x0004DB2F
			public void ScheduleTimeInitialize(ResolveStatusChanges componentSystem, ref ResolveStatusChanges.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600126C RID: 4716 RVA: 0x0004F948 File Offset: 0x0004DB48
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400121C RID: 4636
			public GameData data;

			// Token: 0x0400121D RID: 4637
			public EntityCommandBuffer ecb;

			// Token: 0x0400121E RID: 4638
			private ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400121F RID: 4639
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001220 RID: 4640
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000646 RID: 1606
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600126D RID: 4717 RVA: 0x0004F969 File Offset: 0x0004DB69
				public void ScheduleTimeInitialize(ResolveStatusChanges componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_status.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_item_info.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600126E RID: 4718 RVA: 0x0004F994 File Offset: 0x0004DB94
				public ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResolveStatusChanges.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_status = this.forParameter_status.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item_info = this.forParameter_item_info.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001221 RID: 4641
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001222 RID: 4642
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_status;

				// Token: 0x04001223 RID: 4643
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_info;

				// Token: 0x02000647 RID: 1607
				public struct Runtimes
				{
					// Token: 0x04001224 RID: 4644
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001225 RID: 4645
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.Runtime runtime_status;

					// Token: 0x04001226 RID: 4646
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item_info;
				}
			}
		}
	}
}
