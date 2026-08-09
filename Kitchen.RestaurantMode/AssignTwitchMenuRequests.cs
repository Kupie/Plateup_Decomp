using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002A2 RID: 674
	[UpdateBefore(typeof(AssignMenuRequests))]
	public class AssignTwitchMenuRequests : GameSystemBase
	{
		// Token: 0x06000815 RID: 2069 RVA: 0x000279FA File Offset: 0x00025BFA
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			this.TwitchNameList = base.World.GetExistingSystem<TwitchNameList>();
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00027A14 File Offset: 0x00025C14
		protected override void OnUpdate()
		{
			AssignTwitchMenuRequests.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AssignTwitchMenuRequests.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (this.TwitchNameList == null)
			{
				return;
			}
			if (base.Has<CSpeedrun>())
			{
				return;
			}
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00027B0C File Offset: 0x00025D0C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignTwitchMenuRequests.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00027B44 File Offset: 0x00025D44
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCustomer>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006B3 RID: 1715
		private TwitchNameList TwitchNameList;

		// Token: 0x040006B4 RID: 1716
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006B5 RID: 1717
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002A4 RID: 676
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600081C RID: 2076 RVA: 0x00027BBC File Offset: 0x00025DBC
			internal void OriginalLambdaBody(Entity e, in CCustomer customer)
			{
				CManualOrder cmanualOrder;
				if (this.<>4__this.TwitchNameList.GetOrder(e, out cmanualOrder))
				{
					if (this.<>4__this.Has<CManualOrder>(e))
					{
						this.ecb.SetComponent<CManualOrder>(e, cmanualOrder);
						return;
					}
					this.ecb.AddComponent<CManualOrder>(e, cmanualOrder);
				}
			}

			// Token: 0x0600081D RID: 2077 RVA: 0x00027C07 File Offset: 0x00025E07
			public void ReadFromDisplayClass(ref AssignTwitchMenuRequests.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600081E RID: 2078 RVA: 0x00027C21 File Offset: 0x00025E21
			public void WriteToDisplayClass(ref AssignTwitchMenuRequests.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600081F RID: 2079 RVA: 0x00027C3C File Offset: 0x00025E3C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000820 RID: 2080 RVA: 0x00027C80 File Offset: 0x00025E80
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_customer.For(i));
				}
			}

			// Token: 0x06000821 RID: 2081 RVA: 0x00027CE4 File Offset: 0x00025EE4
			public void ScheduleTimeInitialize(AssignTwitchMenuRequests componentSystem, ref AssignTwitchMenuRequests.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000822 RID: 2082 RVA: 0x00027CFC File Offset: 0x00025EFC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006B8 RID: 1720
			public AssignTwitchMenuRequests <>4__this;

			// Token: 0x040006B9 RID: 1721
			public EntityCommandBuffer ecb;

			// Token: 0x040006BA RID: 1722
			private AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006BB RID: 1723
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006BC RID: 1724
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002A5 RID: 677
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000823 RID: 2083 RVA: 0x00027D1D File Offset: 0x00025F1D
				public void ScheduleTimeInitialize(AssignTwitchMenuRequests componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_customer.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000824 RID: 2084 RVA: 0x00027D3C File Offset: 0x00025F3C
				public AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignTwitchMenuRequests.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006BD RID: 1725
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006BE RID: 1726
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomer> forParameter_customer;

				// Token: 0x020002A6 RID: 678
				public struct Runtimes
				{
					// Token: 0x040006BF RID: 1727
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006C0 RID: 1728
					public LambdaParameterValueProvider_IComponentData<CCustomer>.Runtime runtime_customer;
				}
			}
		}
	}
}
