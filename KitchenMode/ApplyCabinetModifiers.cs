using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200018C RID: 396
	[UpdateInGroup(typeof(ApplyEffectsGroup))]
	public class ApplyCabinetModifiers : GameSystemBase
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x000117E8 File Offset: 0x0000F9E8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000118FC File Offset: 0x0000FAFC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyCabinetModifiers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00011934 File Offset: 0x0000FB34
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CCabinetModifier>(),
				ComponentType.ReadOnly<CAffectedBy>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CAppliesEffect>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000383 RID: 899
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000384 RID: 900
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200018D RID: 397
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003FC RID: 1020 RVA: 0x000119CA File Offset: 0x0000FBCA
			public void OriginalLambdaBody(Entity ent, ref CCabinetModifier modifier, [In] ref DynamicBuffer<CAffectedBy> affected_by)
			{
				this.hostInstance.<OnUpdate>b__0_0(ent, ref modifier, in affected_by);
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x000119E4 File Offset: 0x0000FBE4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003FE RID: 1022 RVA: 0x00011A28 File Offset: 0x0000FC28
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_ent.For(i);
					ref CCabinetModifier ptr = ref runtimes.runtime_modifier.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref dynamicBuffer);
				}
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x00011AA3 File Offset: 0x0000FCA3
			public void ScheduleTimeInitialize(ApplyCabinetModifiers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000400 RID: 1024 RVA: 0x00011ABC File Offset: 0x0000FCBC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000385 RID: 901
			public ApplyCabinetModifiers hostInstance;

			// Token: 0x04000386 RID: 902
			private ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000387 RID: 903
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000388 RID: 904
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200018E RID: 398
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000401 RID: 1025 RVA: 0x00011ADD File Offset: 0x0000FCDD
				public void ScheduleTimeInitialize(ApplyCabinetModifiers componentSystem)
				{
					this.forParameter_ent.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_modifier.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000402 RID: 1026 RVA: 0x00011B08 File Offset: 0x0000FD08
				public ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyCabinetModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_ent = this.forParameter_ent.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_modifier = this.forParameter_modifier.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000389 RID: 905
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_ent;

				// Token: 0x0400038A RID: 906
				private LambdaParameterValueProvider_IComponentData<CCabinetModifier> forParameter_modifier;

				// Token: 0x0400038B RID: 907
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x0200018F RID: 399
				public struct Runtimes
				{
					// Token: 0x0400038C RID: 908
					public LambdaParameterValueProvider_Entity.Runtime runtime_ent;

					// Token: 0x0400038D RID: 909
					public LambdaParameterValueProvider_IComponentData<CCabinetModifier>.Runtime runtime_modifier;

					// Token: 0x0400038E RID: 910
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;
				}
			}
		}
	}
}
