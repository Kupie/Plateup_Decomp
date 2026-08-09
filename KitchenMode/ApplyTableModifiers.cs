using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000190 RID: 400
	[UpdateInGroup(typeof(ApplyEffectsGroup))]
	public class ApplyTableModifiers : GameSystemBase
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00011B64 File Offset: 0x0000FD64
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00011E60 File Offset: 0x00010060
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyTableModifiers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00011E98 File Offset: 0x00010098
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTableSet>(),
				ComponentType.ReadWrite<CTableSetModifier>(),
				ComponentType.ReadWrite<CTableAffectedBy>(),
				ComponentType.ReadOnly<CTableSetParts>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400038F RID: 911
		private readonly HashSet<int> Representations = new HashSet<int>();

		// Token: 0x04000390 RID: 912
		private readonly HashSet<Entity> AffectedBy = new HashSet<Entity>();

		// Token: 0x04000391 RID: 913
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000392 RID: 914
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000191 RID: 401
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000408 RID: 1032 RVA: 0x00011F2B File Offset: 0x0001012B
			public void OriginalLambdaBody(Entity player, ref CTableSetModifier modifier, ref DynamicBuffer<CTableAffectedBy> table_affected_by, [In] ref DynamicBuffer<CTableSetParts> parts)
			{
				this.hostInstance.<OnUpdate>b__2_0(player, ref modifier, ref table_affected_by, in parts);
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x00011F48 File Offset: 0x00010148
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600040A RID: 1034 RVA: 0x00011F8C File Offset: 0x0001018C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_player.For(i);
					ref CTableSetModifier ptr = ref runtimes.runtime_modifier.For(i);
					DynamicBuffer<CTableAffectedBy> dynamicBuffer = runtimes.runtime_table_affected_by.For(i);
					DynamicBuffer<CTableSetParts> dynamicBuffer2 = runtimes.runtime_parts.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref dynamicBuffer, ref dynamicBuffer2);
				}
			}

			// Token: 0x0600040B RID: 1035 RVA: 0x0001201E File Offset: 0x0001021E
			public void ScheduleTimeInitialize(ApplyTableModifiers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x00012038 File Offset: 0x00010238
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000393 RID: 915
			public ApplyTableModifiers hostInstance;

			// Token: 0x04000394 RID: 916
			private ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000395 RID: 917
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000396 RID: 918
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000192 RID: 402
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600040D RID: 1037 RVA: 0x00012059 File Offset: 0x00010259
				public void ScheduleTimeInitialize(ApplyTableModifiers componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_modifier.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_table_affected_by.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_parts.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600040E RID: 1038 RVA: 0x00012090 File Offset: 0x00010290
				public ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyTableModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_modifier = this.forParameter_modifier.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table_affected_by = this.forParameter_table_affected_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_parts = this.forParameter_parts.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000397 RID: 919
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000398 RID: 920
				private LambdaParameterValueProvider_IComponentData<CTableSetModifier> forParameter_modifier;

				// Token: 0x04000399 RID: 921
				private LambdaParameterValueProvider_DynamicBuffer<CTableAffectedBy> forParameter_table_affected_by;

				// Token: 0x0400039A RID: 922
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTableSetParts> forParameter_parts;

				// Token: 0x02000193 RID: 403
				public struct Runtimes
				{
					// Token: 0x0400039B RID: 923
					public LambdaParameterValueProvider_Entity.Runtime runtime_player;

					// Token: 0x0400039C RID: 924
					public LambdaParameterValueProvider_IComponentData<CTableSetModifier>.Runtime runtime_modifier;

					// Token: 0x0400039D RID: 925
					public LambdaParameterValueProvider_DynamicBuffer<CTableAffectedBy>.Runtime runtime_table_affected_by;

					// Token: 0x0400039E RID: 926
					public LambdaParameterValueProvider_DynamicBuffer<CTableSetParts>.Runtime runtime_parts;
				}
			}
		}
	}
}
