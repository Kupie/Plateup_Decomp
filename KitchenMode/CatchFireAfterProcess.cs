using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000277 RID: 631
	[UpdateInGroup(typeof(ApplianceProcessReactionGroup))]
	public class CatchFireAfterProcess : GameSystemBase
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		protected override void OnUpdate()
		{
			CatchFireAfterProcess.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CatchFireAfterProcess.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001C8C8 File Offset: 0x0001AAC8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CatchFireAfterProcess.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001C900 File Offset: 0x0001AB00
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CCompletedProcess>(),
				ComponentType.ReadOnly<CCatchFireOnProcessComplete>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CIsOnFire>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000618 RID: 1560
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000619 RID: 1561
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000279 RID: 633
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006DE RID: 1758 RVA: 0x0001C9A6 File Offset: 0x0001ABA6
			internal void OriginalLambdaBody(Entity e, in CCompletedProcess process, in CCatchFireOnProcessComplete should_burn)
			{
				if (global::UnityEngine.Random.value < should_burn.Probability)
				{
					this.ecb.AddComponent<CIsOnFire>(e);
				}
			}

			// Token: 0x060006DF RID: 1759 RVA: 0x0001C9C1 File Offset: 0x0001ABC1
			public void ReadFromDisplayClass(ref CatchFireAfterProcess.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x0001C9CF File Offset: 0x0001ABCF
			public void WriteToDisplayClass(ref CatchFireAfterProcess.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x0001CA24 File Offset: 0x0001AC24
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_process.For(i), runtimes.runtime_should_burn.For(i));
				}
			}

			// Token: 0x060006E3 RID: 1763 RVA: 0x0001CA97 File Offset: 0x0001AC97
			public void ScheduleTimeInitialize(CatchFireAfterProcess componentSystem, ref CatchFireAfterProcess.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006E4 RID: 1764 RVA: 0x0001CAB0 File Offset: 0x0001ACB0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400061B RID: 1563
			public EntityCommandBuffer ecb;

			// Token: 0x0400061C RID: 1564
			private CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400061D RID: 1565
			[NativeDisableUnsafePtrRestriction]
			private unsafe CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400061E RID: 1566
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200027A RID: 634
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006E5 RID: 1765 RVA: 0x0001CAD1 File Offset: 0x0001ACD1
				public void ScheduleTimeInitialize(CatchFireAfterProcess componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_should_burn.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006E6 RID: 1766 RVA: 0x0001CAFC File Offset: 0x0001ACFC
				public CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CatchFireAfterProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_should_burn = this.forParameter_should_burn.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400061F RID: 1567
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000620 RID: 1568
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCompletedProcess> forParameter_process;

				// Token: 0x04000621 RID: 1569
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCatchFireOnProcessComplete> forParameter_should_burn;

				// Token: 0x0200027B RID: 635
				public struct Runtimes
				{
					// Token: 0x04000622 RID: 1570
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000623 RID: 1571
					public LambdaParameterValueProvider_IComponentData<CCompletedProcess>.Runtime runtime_process;

					// Token: 0x04000624 RID: 1572
					public LambdaParameterValueProvider_IComponentData<CCatchFireOnProcessComplete>.Runtime runtime_should_burn;
				}
			}
		}
	}
}
