using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200040F RID: 1039
	[UpdateBefore(typeof(HandleBuffetUsers))]
	[UpdateInGroup(typeof(ItemTransferLatePrune))]
	public class MarkBuffetUsersAsUnconfirmed : GameSystemBase
	{
		// Token: 0x06000B66 RID: 2918 RVA: 0x0002F600 File Offset: 0x0002D800
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0002F680 File Offset: 0x0002D880
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MarkBuffetUsersAsUnconfirmed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0002F6B8 File Offset: 0x0002D8B8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CGoingToBuffet>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000AED RID: 2797
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000AEE RID: 2798
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000411 RID: 1041
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B6D RID: 2925 RVA: 0x0002F727 File Offset: 0x0002D927
			internal void OriginalLambdaBody(Entity e, ref CGoingToBuffet buffet)
			{
				buffet.IsConfirmed = false;
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x0002F730 File Offset: 0x0002D930
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x0002F774 File Offset: 0x0002D974
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_buffet.For(i));
				}
			}

			// Token: 0x06000B70 RID: 2928 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
			public void ScheduleTimeInitialize(MarkBuffetUsersAsUnconfirmed componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000B71 RID: 2929 RVA: 0x0002F7EC File Offset: 0x0002D9EC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000AF1 RID: 2801
			private MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AF2 RID: 2802
			[NativeDisableUnsafePtrRestriction]
			private unsafe MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000AF3 RID: 2803
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000412 RID: 1042
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B72 RID: 2930 RVA: 0x0002F80D File Offset: 0x0002DA0D
				public void ScheduleTimeInitialize(MarkBuffetUsersAsUnconfirmed componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_buffet.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000B73 RID: 2931 RVA: 0x0002F82C File Offset: 0x0002DA2C
				public MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MarkBuffetUsersAsUnconfirmed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_buffet = this.forParameter_buffet.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000AF4 RID: 2804
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000AF5 RID: 2805
				private LambdaParameterValueProvider_IComponentData<CGoingToBuffet> forParameter_buffet;

				// Token: 0x02000413 RID: 1043
				public struct Runtimes
				{
					// Token: 0x04000AF6 RID: 2806
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000AF7 RID: 2807
					public LambdaParameterValueProvider_IComponentData<CGoingToBuffet>.Runtime runtime_buffet;
				}
			}
		}
	}
}
