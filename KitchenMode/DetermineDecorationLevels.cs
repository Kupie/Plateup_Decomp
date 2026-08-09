using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000F2 RID: 242
	public class DetermineDecorationLevels : GameSystemBase
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x0000B44C File Offset: 0x0000964C
		protected override void OnUpdate()
		{
			this.Scores.Clear();
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			DynamicBuffer<CDecorationScore> decorationValue = base.GetDecorationValue();
			decorationValue.Clear();
			foreach (KeyValuePair<DecorationType, int> keyValuePair in this.Scores)
			{
				decorationValue.Add(new CDecorationScore
				{
					Theme = keyValuePair.Key,
					Value = keyValuePair.Value
				});
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000B5EB File Offset: 0x000097EB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineDecorationLevels.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000B620 File Offset: 0x00009820
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CGivesDecoration>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHeldBy>(),
				ComponentType.ReadWrite<CDestroyApplianceAtDay>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040001FD RID: 509
		private Dictionary<DecorationType, int> Scores = new Dictionary<DecorationType, int>();

		// Token: 0x040001FE RID: 510
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001FF RID: 511
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000F3 RID: 243
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001DD RID: 477 RVA: 0x0000B6B6 File Offset: 0x000098B6
			public void OriginalLambdaBody(Entity ent, [In] ref CGivesDecoration decoration)
			{
				this.hostInstance.<OnUpdate>b__1_0(ent, in decoration);
			}

			// Token: 0x060001DE RID: 478 RVA: 0x0000B6CC File Offset: 0x000098CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001DF RID: 479 RVA: 0x0000B710 File Offset: 0x00009910
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_ent.For(i), runtimes.runtime_decoration.For(i));
				}
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000B774 File Offset: 0x00009974
			public void ScheduleTimeInitialize(DetermineDecorationLevels componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x0000B78C File Offset: 0x0000998C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000200 RID: 512
			public DetermineDecorationLevels hostInstance;

			// Token: 0x04000201 RID: 513
			private DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000202 RID: 514
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000203 RID: 515
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000F4 RID: 244
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001E2 RID: 482 RVA: 0x0000B7AD File Offset: 0x000099AD
				public void ScheduleTimeInitialize(DetermineDecorationLevels componentSystem)
				{
					this.forParameter_ent.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_decoration.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060001E3 RID: 483 RVA: 0x0000B7CC File Offset: 0x000099CC
				public DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineDecorationLevels.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_ent = this.forParameter_ent.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_decoration = this.forParameter_decoration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000204 RID: 516
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_ent;

				// Token: 0x04000205 RID: 517
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CGivesDecoration> forParameter_decoration;

				// Token: 0x020000F5 RID: 245
				public struct Runtimes
				{
					// Token: 0x04000206 RID: 518
					public LambdaParameterValueProvider_Entity.Runtime runtime_ent;

					// Token: 0x04000207 RID: 519
					public LambdaParameterValueProvider_IComponentData<CGivesDecoration>.Runtime runtime_decoration;
				}
			}
		}
	}
}
