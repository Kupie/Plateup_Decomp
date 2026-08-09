using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000502 RID: 1282
	public class CatchFireDuringProcess : GameSystemBase
	{
		// Token: 0x06000E7C RID: 3708 RVA: 0x0003E3CC File Offset: 0x0003C5CC
		protected override void OnUpdate()
		{
			CatchFireDuringProcess.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CatchFireDuringProcess.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0003E4C0 File Offset: 0x0003C6C0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CatchFireDuringProcess.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CCatchFireDuringProcess>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CPreventUse>(),
				ComponentType.ReadWrite<CIsOnFire>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000DE1 RID: 3553
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000DE2 RID: 3554
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000504 RID: 1284
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000E82 RID: 3714 RVA: 0x0003E5C4 File Offset: 0x0003C7C4
			internal void OriginalLambdaBody(Entity e, in CItemHolder holder, in CCatchFireDuringProcess should_burn)
			{
				CItemUndergoingProcess citemUndergoingProcess;
				if (!this.<>4__this.EntityManager.RequireComponent(holder.HeldItem, out citemUndergoingProcess))
				{
					return;
				}
				if (citemUndergoingProcess.Process != should_burn.Process && should_burn.Process != 0)
				{
					return;
				}
				if (global::UnityEngine.Random.value < this.dt * (citemUndergoingProcess.IsBad ? should_burn.BadProbability : should_burn.Probability))
				{
					this.ecb.AddComponent<CIsOnFire>(e);
				}
			}

			// Token: 0x06000E83 RID: 3715 RVA: 0x0003E633 File Offset: 0x0003C833
			public void ReadFromDisplayClass(ref CatchFireDuringProcess.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000E84 RID: 3716 RVA: 0x0003E659 File Offset: 0x0003C859
			public void WriteToDisplayClass(ref CatchFireDuringProcess.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000E85 RID: 3717 RVA: 0x0003E680 File Offset: 0x0003C880
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000E86 RID: 3718 RVA: 0x0003E6C4 File Offset: 0x0003C8C4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i), runtimes.runtime_should_burn.For(i));
				}
			}

			// Token: 0x06000E87 RID: 3719 RVA: 0x0003E737 File Offset: 0x0003C937
			public void ScheduleTimeInitialize(CatchFireDuringProcess componentSystem, ref CatchFireDuringProcess.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000E88 RID: 3720 RVA: 0x0003E750 File Offset: 0x0003C950
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DE6 RID: 3558
			public CatchFireDuringProcess <>4__this;

			// Token: 0x04000DE7 RID: 3559
			public float dt;

			// Token: 0x04000DE8 RID: 3560
			public EntityCommandBuffer ecb;

			// Token: 0x04000DE9 RID: 3561
			private CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DEA RID: 3562
			[NativeDisableUnsafePtrRestriction]
			private unsafe CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DEB RID: 3563
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000505 RID: 1285
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000E89 RID: 3721 RVA: 0x0003E771 File Offset: 0x0003C971
				public void ScheduleTimeInitialize(CatchFireDuringProcess componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_should_burn.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000E8A RID: 3722 RVA: 0x0003E79C File Offset: 0x0003C99C
				public CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CatchFireDuringProcess.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_should_burn = this.forParameter_should_burn.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DEC RID: 3564
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000DED RID: 3565
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000DEE RID: 3566
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCatchFireDuringProcess> forParameter_should_burn;

				// Token: 0x02000506 RID: 1286
				public struct Runtimes
				{
					// Token: 0x04000DEF RID: 3567
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000DF0 RID: 3568
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x04000DF1 RID: 3569
					public LambdaParameterValueProvider_IComponentData<CCatchFireDuringProcess>.Runtime runtime_should_burn;
				}
			}
		}
	}
}
