using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002AE RID: 686
	[UpdateInGroup(typeof(ApplyStateChangeEffectsGroup))]
	public class HalloweenIndicateMessCustomer : GameSystemBase
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x0002877C File Offset: 0x0002697C
		protected override void OnUpdate()
		{
			HalloweenIndicateMessCustomer.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HalloweenIndicateMessCustomer.<>c__DisplayClass0_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00028840 File Offset: 0x00026A40
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HalloweenIndicateMessCustomer.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00028878 File Offset: 0x00026A78
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupEating>(),
				ComponentType.ReadOnly<CGroupStateChanged>(),
				ComponentType.ReadOnly<CHalloweenOrder>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006DB RID: 1755
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006DC RID: 1756
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002B0 RID: 688
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000842 RID: 2114 RVA: 0x00028920 File Offset: 0x00026B20
			internal void OriginalLambdaBody(Entity e, in CHalloweenOrder halloween_order, in CPosition pos)
			{
				TrickTreatStates state = halloween_order.State;
				if (state == TrickTreatStates.TrickExtraMess || state == TrickTreatStates.TrickExtraRubbish)
				{
					CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTrick);
					return;
				}
				if (state != TrickTreatStates.TreatBuffFloors)
				{
					return;
				}
				CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTreat);
			}

			// Token: 0x06000843 RID: 2115 RVA: 0x00028970 File Offset: 0x00026B70
			public void ReadFromDisplayClass(ref HalloweenIndicateMessCustomer.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x0002897E File Offset: 0x00026B7E
			public void WriteToDisplayClass(ref HalloweenIndicateMessCustomer.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000845 RID: 2117 RVA: 0x0002898C File Offset: 0x00026B8C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x000289D0 File Offset: 0x00026BD0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_halloween_order.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000847 RID: 2119 RVA: 0x00028A43 File Offset: 0x00026C43
			public void ScheduleTimeInitialize(HalloweenIndicateMessCustomer componentSystem, ref HalloweenIndicateMessCustomer.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000848 RID: 2120 RVA: 0x00028A5C File Offset: 0x00026C5C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006DE RID: 1758
			public EntityContext ctx;

			// Token: 0x040006DF RID: 1759
			private HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006E0 RID: 1760
			[NativeDisableUnsafePtrRestriction]
			private unsafe HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006E1 RID: 1761
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002B1 RID: 689
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000849 RID: 2121 RVA: 0x00028A7D File Offset: 0x00026C7D
				public void ScheduleTimeInitialize(HalloweenIndicateMessCustomer componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_halloween_order.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600084A RID: 2122 RVA: 0x00028AA8 File Offset: 0x00026CA8
				public HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HalloweenIndicateMessCustomer.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_halloween_order = this.forParameter_halloween_order.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006E2 RID: 1762
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006E3 RID: 1763
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHalloweenOrder> forParameter_halloween_order;

				// Token: 0x040006E4 RID: 1764
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020002B2 RID: 690
				public struct Runtimes
				{
					// Token: 0x040006E5 RID: 1765
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006E6 RID: 1766
					public LambdaParameterValueProvider_IComponentData<CHalloweenOrder>.Runtime runtime_halloween_order;

					// Token: 0x040006E7 RID: 1767
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
