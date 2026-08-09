using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000042 RID: 66
	public class SendDishSubviewData : IncrementalViewSystemBase<PlantPotView.ViewData>
	{
		// Token: 0x0600009B RID: 155 RVA: 0x000064F0 File Offset: 0x000046F0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000065BF File Offset: 0x000047BF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SendDishSubviewData.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000065F4 File Offset: 0x000047F4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CNewsItem>(),
				ComponentType.ReadOnly<CPlant>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040000AE RID: 174
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000AF RID: 175
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000043 RID: 67
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000A0 RID: 160 RVA: 0x00006677 File Offset: 0x00004877
			public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView view, [In] ref CNewsItem news, [In] ref CPlant plant)
			{
				this.hostInstance.<OnUpdate>b__0_0(entity, in view, in news, in plant);
			}

			// Token: 0x060000A1 RID: 161 RVA: 0x00006694 File Offset: 0x00004894
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x000066D8 File Offset: 0x000048D8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view.For(i), runtimes.runtime_news.For(i), runtimes.runtime_plant.For(i));
				}
			}

			// Token: 0x060000A3 RID: 163 RVA: 0x0000675A File Offset: 0x0000495A
			public void ScheduleTimeInitialize(SendDishSubviewData componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x00006774 File Offset: 0x00004974
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000B0 RID: 176
			public SendDishSubviewData hostInstance;

			// Token: 0x040000B1 RID: 177
			private SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000B2 RID: 178
			[NativeDisableUnsafePtrRestriction]
			private unsafe SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000B3 RID: 179
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000044 RID: 68
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000A5 RID: 165 RVA: 0x00006795 File Offset: 0x00004995
				public void ScheduleTimeInitialize(SendDishSubviewData componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_news.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_plant.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000A6 RID: 166 RVA: 0x000067CC File Offset: 0x000049CC
				public SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SendDishSubviewData.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_news = this.forParameter_news.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_plant = this.forParameter_plant.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000B4 RID: 180
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x040000B5 RID: 181
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

				// Token: 0x040000B6 RID: 182
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CNewsItem> forParameter_news;

				// Token: 0x040000B7 RID: 183
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlant> forParameter_plant;

				// Token: 0x02000045 RID: 69
				public struct Runtimes
				{
					// Token: 0x040000B8 RID: 184
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x040000B9 RID: 185
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

					// Token: 0x040000BA RID: 186
					public LambdaParameterValueProvider_IComponentData<CNewsItem>.Runtime runtime_news;

					// Token: 0x040000BB RID: 187
					public LambdaParameterValueProvider_IComponentData<CPlant>.Runtime runtime_plant;
				}
			}
		}
	}
}
