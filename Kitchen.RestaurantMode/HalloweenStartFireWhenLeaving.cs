using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002B3 RID: 691
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class HalloweenStartFireWhenLeaving : GameSystemBase
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x00028B04 File Offset: 0x00026D04
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CGroupStartLeaving),
				typeof(CHalloweenOrder)
			}));
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00028B58 File Offset: 0x00026D58
		protected override void OnUpdate()
		{
			HalloweenStartFireWhenLeaving.<>c__DisplayClass1_0 CS$<>8__locals1 = default(HalloweenStartFireWhenLeaving.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			ForEachLambdaJobDescription entities = base.Entities;
			HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00028C34 File Offset: 0x00026E34
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HalloweenStartFireWhenLeaving.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00028C6C File Offset: 0x00026E6C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupStartLeaving>(),
				ComponentType.ReadOnly<CHalloweenOrder>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006E8 RID: 1768
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006E9 RID: 1769
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002B5 RID: 693
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000852 RID: 2130 RVA: 0x00028D24 File Offset: 0x00026F24
			internal void OriginalLambdaBody(Entity e, in CHalloweenOrder halloween, in CCustomerSettings settings, in CAssignedTable table, in CPosition pos)
			{
				if (halloween.State != TrickTreatStates.TrickStartFire)
				{
					return;
				}
				DynamicBuffer<CTableSetParts> dynamicBuffer;
				if (!this.<>4__this.RequireBuffer<CTableSetParts>(table.Table, out dynamicBuffer))
				{
					return;
				}
				CEventIndicator.Request(this.ctx, pos, EventType.HalloweenTrick);
				foreach (CTableSetParts ctableSetParts in dynamicBuffer)
				{
					if (this.<>4__this.Has<CAppliance>(ctableSetParts))
					{
						this.ecb.AddComponent<CIsOnFire>(ctableSetParts);
					}
				}
			}

			// Token: 0x06000853 RID: 2131 RVA: 0x00028DCC File Offset: 0x00026FCC
			public void ReadFromDisplayClass(ref HalloweenStartFireWhenLeaving.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000854 RID: 2132 RVA: 0x00028DF2 File Offset: 0x00026FF2
			public void WriteToDisplayClass(ref HalloweenStartFireWhenLeaving.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000855 RID: 2133 RVA: 0x00028E18 File Offset: 0x00027018
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000856 RID: 2134 RVA: 0x00028E5C File Offset: 0x0002705C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_halloween.For(i), runtimes.runtime_settings.For(i), runtimes.runtime_table.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000857 RID: 2135 RVA: 0x00028EED File Offset: 0x000270ED
			public void ScheduleTimeInitialize(HalloweenStartFireWhenLeaving componentSystem, ref HalloweenStartFireWhenLeaving.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x00028F08 File Offset: 0x00027108
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006ED RID: 1773
			public HalloweenStartFireWhenLeaving <>4__this;

			// Token: 0x040006EE RID: 1774
			public EntityContext ctx;

			// Token: 0x040006EF RID: 1775
			public EntityCommandBuffer ecb;

			// Token: 0x040006F0 RID: 1776
			private HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006F1 RID: 1777
			[NativeDisableUnsafePtrRestriction]
			private unsafe HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006F2 RID: 1778
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002B6 RID: 694
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000859 RID: 2137 RVA: 0x00028F2C File Offset: 0x0002712C
				public void ScheduleTimeInitialize(HalloweenStartFireWhenLeaving componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_halloween.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600085A RID: 2138 RVA: 0x00028F7C File Offset: 0x0002717C
				public HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HalloweenStartFireWhenLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_halloween = this.forParameter_halloween.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006F3 RID: 1779
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006F4 RID: 1780
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHalloweenOrder> forParameter_halloween;

				// Token: 0x040006F5 RID: 1781
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x040006F6 RID: 1782
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x040006F7 RID: 1783
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020002B7 RID: 695
				public struct Runtimes
				{
					// Token: 0x040006F8 RID: 1784
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006F9 RID: 1785
					public LambdaParameterValueProvider_IComponentData<CHalloweenOrder>.Runtime runtime_halloween;

					// Token: 0x040006FA RID: 1786
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x040006FB RID: 1787
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;

					// Token: 0x040006FC RID: 1788
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
