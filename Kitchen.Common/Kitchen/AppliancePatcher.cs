using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000052 RID: 82
	public class AppliancePatcher : GenericSystemBase
	{
		// Token: 0x06000060 RID: 96 RVA: 0x0000339C File Offset: 0x0000159C
		public override void AfterLoading(SaveSystemType system_type)
		{
			AppliancePatcher.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AppliancePatcher.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			using (EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.Temp))
			{
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, entityCommandBuffer);
				ForEachLambdaJobDescription entities = base.Entities;
				AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0 <>c__DisplayClass_AfterLoading_LambdaJob = default(AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0);
				<>c__DisplayClass_AfterLoading_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>AfterLoading_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>AfterLoading_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0>(ref <>c__DisplayClass_AfterLoading_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>AfterLoading_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_AfterLoading_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ctx.Playback();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003498 File Offset: 0x00001698
		protected void Update<T>(Entity e, T value, EntityContext ctx) where T : struct, IApplianceProperty
		{
			if (ctx.Has<T>(e))
			{
				return;
			}
			ctx.Set<T>(e, value);
			Debug.LogWarning(string.Format("Patching {0} to have a copy of {1}", e, value.GetType()));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000034D2 File Offset: 0x000016D2
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>AfterLoading_LambdaJob0_entityQuery = AppliancePatcher.<>GetEntityQuery_ForAfterLoading_LambdaJob0_From(this);
			AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.RunWithoutJobSystem);
			this.<>AfterLoading_LambdaJob0_profilerMarker = new ProfilerMarker("AfterLoading_LambdaJob0");
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003508 File Offset: 0x00001708
		public static EntityQuery <>GetEntityQuery_ForAfterLoading_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CAppliance>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000065 RID: 101
		private EntityQuery <>AfterLoading_LambdaJob0_entityQuery;

		// Token: 0x04000066 RID: 102
		private ProfilerMarker <>AfterLoading_LambdaJob0_profilerMarker;

		// Token: 0x02000054 RID: 84
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_AfterLoading_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000068 RID: 104 RVA: 0x00003580 File Offset: 0x00001780
			internal void OriginalLambdaBody(Entity e, in CAppliance app)
			{
				Appliance appliance;
				if (!GameData.Main.TryGet<Appliance>(app, out appliance, false))
				{
					return;
				}
				foreach (IApplianceProperty applianceProperty in appliance.Properties)
				{
					if (applianceProperty is CApplianceSinkBin)
					{
						CApplianceSinkBin capplianceSinkBin = (CApplianceSinkBin)applianceProperty;
						this.<>4__this.Update<CApplianceSinkBin>(e, capplianceSinkBin, this.ctx);
					}
				}
			}

			// Token: 0x06000069 RID: 105 RVA: 0x0000360C File Offset: 0x0000180C
			public void ReadFromDisplayClass(ref AppliancePatcher.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00003626 File Offset: 0x00001826
			public void WriteToDisplayClass(ref AppliancePatcher.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00003640 File Offset: 0x00001840
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00003684 File Offset: 0x00001884
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_app.For(i));
				}
			}

			// Token: 0x0600006D RID: 109 RVA: 0x000036E8 File Offset: 0x000018E8
			public void ScheduleTimeInitialize(AppliancePatcher componentSystem, ref AppliancePatcher.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600006E RID: 110 RVA: 0x00003700 File Offset: 0x00001900
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000069 RID: 105
			public AppliancePatcher <>4__this;

			// Token: 0x0400006A RID: 106
			public EntityContext ctx;

			// Token: 0x0400006B RID: 107
			private AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400006C RID: 108
			[NativeDisableUnsafePtrRestriction]
			private unsafe AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400006D RID: 109
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000055 RID: 85
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600006F RID: 111 RVA: 0x00003721 File Offset: 0x00001921
				public void ScheduleTimeInitialize(AppliancePatcher componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000070 RID: 112 RVA: 0x00003740 File Offset: 0x00001940
				public AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AppliancePatcher.<>c__DisplayClass_AfterLoading_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400006E RID: 110
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400006F RID: 111
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

				// Token: 0x02000056 RID: 86
				public struct Runtimes
				{
					// Token: 0x04000070 RID: 112
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000071 RID: 113
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;
				}
			}
		}
	}
}
