using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200023A RID: 570
	[UpdateBefore(typeof(ImproveBlueprintAfterDuration))]
	public class CompletingResearchStartsFire : DaySystem
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x00022020 File Offset: 0x00020220
		protected override void OnUpdate()
		{
			CompletingResearchStartsFire.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CompletingResearchStartsFire.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickResearchCausesFires))
			{
				return;
			}
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000220F0 File Offset: 0x000202F0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CompletingResearchStartsFire.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00022128 File Offset: 0x00020328
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CDeskTarget>(),
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CModifyBlueprintStoreAfterDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000572 RID: 1394
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000573 RID: 1395
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200023C RID: 572
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006E4 RID: 1764 RVA: 0x000221E4 File Offset: 0x000203E4
			internal void OriginalLambdaBody(Entity desk, ref CDeskTarget target, ref CTakesDuration duration, in CModifyBlueprintStoreAfterDuration improvement)
			{
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				CBlueprintStore cblueprintStore;
				if (!this.<>4__this.Require<CBlueprintStore>(target.Target, out cblueprintStore))
				{
					return;
				}
				if (!cblueprintStore.InUse)
				{
					return;
				}
				this.ecb.AddComponent<CIsOnFire>(target.Target);
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00022237 File Offset: 0x00020437
			public void ReadFromDisplayClass(ref CompletingResearchStartsFire.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x00022251 File Offset: 0x00020451
			public void WriteToDisplayClass(ref CompletingResearchStartsFire.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006E7 RID: 1767 RVA: 0x0002226C File Offset: 0x0002046C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006E8 RID: 1768 RVA: 0x000222B0 File Offset: 0x000204B0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_desk.For(i), runtimes.runtime_target.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_improvement.For(i));
				}
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x00022332 File Offset: 0x00020532
			public void ScheduleTimeInitialize(CompletingResearchStartsFire componentSystem, ref CompletingResearchStartsFire.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x0002234C File Offset: 0x0002054C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000576 RID: 1398
			public CompletingResearchStartsFire <>4__this;

			// Token: 0x04000577 RID: 1399
			public EntityCommandBuffer ecb;

			// Token: 0x04000578 RID: 1400
			private CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000579 RID: 1401
			[NativeDisableUnsafePtrRestriction]
			private unsafe CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400057A RID: 1402
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200023D RID: 573
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006EB RID: 1771 RVA: 0x0002236D File Offset: 0x0002056D
				public void ScheduleTimeInitialize(CompletingResearchStartsFire componentSystem)
				{
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_target.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_improvement.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006EC RID: 1772 RVA: 0x000223A4 File Offset: 0x000205A4
				public CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CompletingResearchStartsFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_improvement = this.forParameter_improvement.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400057B RID: 1403
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_desk;

				// Token: 0x0400057C RID: 1404
				private LambdaParameterValueProvider_IComponentData<CDeskTarget> forParameter_target;

				// Token: 0x0400057D RID: 1405
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400057E RID: 1406
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CModifyBlueprintStoreAfterDuration> forParameter_improvement;

				// Token: 0x0200023E RID: 574
				public struct Runtimes
				{
					// Token: 0x0400057F RID: 1407
					public LambdaParameterValueProvider_Entity.Runtime runtime_desk;

					// Token: 0x04000580 RID: 1408
					public LambdaParameterValueProvider_IComponentData<CDeskTarget>.Runtime runtime_target;

					// Token: 0x04000581 RID: 1409
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000582 RID: 1410
					public LambdaParameterValueProvider_IComponentData<CModifyBlueprintStoreAfterDuration>.Runtime runtime_improvement;
				}
			}
		}
	}
}
