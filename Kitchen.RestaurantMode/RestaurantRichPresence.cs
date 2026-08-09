using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000143 RID: 323
	[UpdateInGroup(typeof(RichPresenceGroup))]
	public class RestaurantRichPresence : RestaurantSystem
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x00013650 File Offset: 0x00011850
		protected override void OnUpdate()
		{
			RestaurantRichPresence.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RestaurantRichPresence.<>c__DisplayClass0_0);
			CS$<>8__locals1.day = base.GetOrDefault<SDay>().Day + (base.Has<SIsNightTime>() ? 1 : 0);
			ForEachLambdaJobDescription entities = base.Entities;
			RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001371C File Offset: 0x0001191C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RestaurantRichPresence.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00013754 File Offset: 0x00011954
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CRichPresenceData>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040002F0 RID: 752
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002F1 RID: 753
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000145 RID: 325
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000437 RID: 1079 RVA: 0x000137B7 File Offset: 0x000119B7
			internal void OriginalLambdaBody(Entity entity, ref CRichPresenceData data)
			{
				data.Day = this.day;
				data.IsInGame = true;
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x000137CC File Offset: 0x000119CC
			public void ReadFromDisplayClass(ref RestaurantRichPresence.<>c__DisplayClass0_0 displayClass)
			{
				this.day = displayClass.day;
			}

			// Token: 0x06000439 RID: 1081 RVA: 0x000137DA File Offset: 0x000119DA
			public void WriteToDisplayClass(ref RestaurantRichPresence.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.day = this.day;
			}

			// Token: 0x0600043A RID: 1082 RVA: 0x000137E8 File Offset: 0x000119E8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600043B RID: 1083 RVA: 0x0001382C File Offset: 0x00011A2C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_data.For(i));
				}
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x00013890 File Offset: 0x00011A90
			public void ScheduleTimeInitialize(RestaurantRichPresence componentSystem, ref RestaurantRichPresence.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x000138A8 File Offset: 0x00011AA8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002F3 RID: 755
			public int day;

			// Token: 0x040002F4 RID: 756
			private RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002F5 RID: 757
			[NativeDisableUnsafePtrRestriction]
			private unsafe RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002F6 RID: 758
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000146 RID: 326
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600043E RID: 1086 RVA: 0x000138C9 File Offset: 0x00011AC9
				public void ScheduleTimeInitialize(RestaurantRichPresence componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_data.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600043F RID: 1087 RVA: 0x000138E8 File Offset: 0x00011AE8
				public RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RestaurantRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_data = this.forParameter_data.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002F7 RID: 759
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x040002F8 RID: 760
				private LambdaParameterValueProvider_IComponentData<CRichPresenceData> forParameter_data;

				// Token: 0x02000147 RID: 327
				public struct Runtimes
				{
					// Token: 0x040002F9 RID: 761
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x040002FA RID: 762
					public LambdaParameterValueProvider_IComponentData<CRichPresenceData>.Runtime runtime_data;
				}
			}
		}
	}
}
