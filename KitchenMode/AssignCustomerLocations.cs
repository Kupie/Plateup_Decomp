using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003AC RID: 940
	public class AssignCustomerLocations : GameSystemBase
	{
		// Token: 0x06000A1D RID: 2589 RVA: 0x00028AE0 File Offset: 0x00026CE0
		protected override void OnUpdate()
		{
			AssignCustomerLocations.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AssignCustomerLocations.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00028B9C File Offset: 0x00026D9C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignCustomerLocations.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00028BD4 File Offset: 0x00026DD4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAtTable>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000999 RID: 2457
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400099A RID: 2458
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003AE RID: 942
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000A23 RID: 2595 RVA: 0x00028C6C File Offset: 0x00026E6C
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group, in CAssignedTable table)
			{
				DynamicBuffer<CTablePlace> dynamicBuffer = this._BufferFromEntity_CTablePlace_0[table];
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer2 = group;
					if (num2 >= dynamicBuffer2.Length)
					{
						break;
					}
					CTablePlace ctablePlace = dynamicBuffer[num];
					dynamicBuffer2 = group;
					CGroupMember cgroupMember = dynamicBuffer2[num];
					if (!this._ComponentDataFromEntity_CCustomerTablePlacement_1.HasComponent(cgroupMember))
					{
						this.ecb.AddComponent<CCustomerTablePlacement>(cgroupMember);
					}
					this.ecb.SetComponent<CCustomerTablePlacement>(cgroupMember, new CCustomerTablePlacement
					{
						SeatPosition = ctablePlace.SeatPosition,
						TablePosition = ctablePlace.TablePosition
					});
					num++;
				}
			}

			// Token: 0x06000A24 RID: 2596 RVA: 0x00028D2A File Offset: 0x00026F2A
			public void ReadFromDisplayClass(ref AssignCustomerLocations.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000A25 RID: 2597 RVA: 0x00028D38 File Offset: 0x00026F38
			public void WriteToDisplayClass(ref AssignCustomerLocations.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000A26 RID: 2598 RVA: 0x00028D48 File Offset: 0x00026F48
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000A27 RID: 2599 RVA: 0x00028D8C File Offset: 0x00026F8C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_table.For(i));
				}
			}

			// Token: 0x06000A28 RID: 2600 RVA: 0x00028E07 File Offset: 0x00027007
			public void ScheduleTimeInitialize(AssignCustomerLocations componentSystem, ref AssignCustomerLocations.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._BufferFromEntity_CTablePlace_0 = componentSystem.GetBufferFromEntity<CTablePlace>(false);
				this._ComponentDataFromEntity_CCustomerTablePlacement_1 = componentSystem.GetComponentDataFromEntity<CCustomerTablePlacement>(true);
			}

			// Token: 0x06000A29 RID: 2601 RVA: 0x00028E3C File Offset: 0x0002703C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400099D RID: 2461
			public EntityCommandBuffer ecb;

			// Token: 0x0400099E RID: 2462
			[NoAlias]
			private BufferFromEntity<CTablePlace> _BufferFromEntity_CTablePlace_0;

			// Token: 0x0400099F RID: 2463
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CCustomerTablePlacement> _ComponentDataFromEntity_CCustomerTablePlacement_1;

			// Token: 0x040009A0 RID: 2464
			private AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009A1 RID: 2465
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009A2 RID: 2466
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003AF RID: 943
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A2A RID: 2602 RVA: 0x00028E5D File Offset: 0x0002705D
				public void ScheduleTimeInitialize(AssignCustomerLocations componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A2B RID: 2603 RVA: 0x00028E88 File Offset: 0x00027088
				public AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignCustomerLocations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009A3 RID: 2467
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009A4 RID: 2468
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x040009A5 RID: 2469
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x020003B0 RID: 944
				public struct Runtimes
				{
					// Token: 0x040009A6 RID: 2470
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009A7 RID: 2471
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x040009A8 RID: 2472
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;
				}
			}
		}
	}
}
