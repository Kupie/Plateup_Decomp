using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200010B RID: 267
	public class BreakOnBadDuration : GameSystemBase
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		protected override void OnUpdate()
		{
			BreakOnBadDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(BreakOnBadDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = BreakOnBadDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C818 File Offset: 0x0000AA18
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CBreakIfBadDuration>(),
				ComponentType.ReadOnly<CTakesDuration>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CPreventUse>(),
				ComponentType.ReadWrite<CIsOnFire>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400023B RID: 571
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400023C RID: 572
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200010D RID: 269
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000237 RID: 567 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
			internal void OriginalLambdaBody(Entity e, in CItemHolder holder, in CBreakIfBadDuration break_condition, in CTakesDuration duration)
			{
				if (!duration.Active)
				{
					return;
				}
				bool flag = false;
				CItemUndergoingProcess citemUndergoingProcess;
				if (this.<>4__this.EntityManager.RequireComponent(holder.HeldItem, out citemUndergoingProcess))
				{
					if (citemUndergoingProcess.IsBad && break_condition.TriggeredByBadProcess)
					{
						flag = true;
					}
				}
				else if (break_condition.TriggeredByNoProcess)
				{
					flag = true;
				}
				if (flag && global::UnityEngine.Random.value < this.dt * 0.5f)
				{
					this.ecb.AddComponent<CIsOnFire>(e);
					this.ecb.AddComponent<CIsInactive>(e);
				}
			}

			// Token: 0x06000238 RID: 568 RVA: 0x0000C973 File Offset: 0x0000AB73
			public void ReadFromDisplayClass(ref BreakOnBadDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000239 RID: 569 RVA: 0x0000C999 File Offset: 0x0000AB99
			public void WriteToDisplayClass(ref BreakOnBadDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600023A RID: 570 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600023B RID: 571 RVA: 0x0000CA04 File Offset: 0x0000AC04
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i), runtimes.runtime_break_condition.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x0600023C RID: 572 RVA: 0x0000CA86 File Offset: 0x0000AC86
			public void ScheduleTimeInitialize(BreakOnBadDuration componentSystem, ref BreakOnBadDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0000CAA0 File Offset: 0x0000ACA0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000240 RID: 576
			public BreakOnBadDuration <>4__this;

			// Token: 0x04000241 RID: 577
			public float dt;

			// Token: 0x04000242 RID: 578
			public EntityCommandBuffer ecb;

			// Token: 0x04000243 RID: 579
			private BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000244 RID: 580
			[NativeDisableUnsafePtrRestriction]
			private unsafe BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000245 RID: 581
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200010E RID: 270
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600023E RID: 574 RVA: 0x0000CAC1 File Offset: 0x0000ACC1
				public void ScheduleTimeInitialize(BreakOnBadDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_break_condition.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600023F RID: 575 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
				public BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new BreakOnBadDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_break_condition = this.forParameter_break_condition.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000246 RID: 582
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000247 RID: 583
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x04000248 RID: 584
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CBreakIfBadDuration> forParameter_break_condition;

				// Token: 0x04000249 RID: 585
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0200010F RID: 271
				public struct Runtimes
				{
					// Token: 0x0400024A RID: 586
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400024B RID: 587
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;

					// Token: 0x0400024C RID: 588
					public LambdaParameterValueProvider_IComponentData<CBreakIfBadDuration>.Runtime runtime_break_condition;

					// Token: 0x0400024D RID: 589
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
