using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000029 RID: 41
	public class SetCraneStatus : GameSystemBase
	{
		// Token: 0x06000068 RID: 104 RVA: 0x000047E8 File Offset: 0x000029E8
		protected override void OnUpdate()
		{
			SetCraneStatus.<>c__DisplayClass1_0 CS$<>8__locals1 = default(SetCraneStatus.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.remove_all_cranes = base.Has<SIsDayTime>() || !base.Has<SIsNightTime>() || !base.Has<SKitchenMarker>();
			this.PlayersToRefresh.Clear();
			ForEachLambdaJobDescription entities = base.Entities;
			SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			foreach (Entity entity in this.PlayersToRefresh)
			{
				if (CS$<>8__locals1.remove_all_cranes)
				{
					base.Unset<CIsCraneMode>(entity);
				}
				base.Set<CRemoveView>(entity);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004967 File Offset: 0x00002B67
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetCraneStatus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000499C File Offset: 0x00002B9C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CIsInteractor>(),
				ComponentType.ReadWrite<CRequiresView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400004E RID: 78
		private HashSet<Entity> PlayersToRefresh = new HashSet<Entity>();

		// Token: 0x0400004F RID: 79
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000050 RID: 80
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200002B RID: 43
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600006E RID: 110 RVA: 0x00004A34 File Offset: 0x00002C34
			internal void OriginalLambdaBody(Entity e, ref CIsInteractor interactor, ref CRequiresView view)
			{
				object obj = !this.remove_all_cranes && this.<>4__this.Has<CIsCraneMode>(e);
				ViewType type = view.Type;
				object obj2 = obj;
				if (obj2 != (type == ViewType.PlayerCrane))
				{
					this.<>4__this.PlayersToRefresh.Add(e);
				}
				if (obj2 != null)
				{
					interactor.InteractionOffset = 0f;
					view.Type = ViewType.PlayerCrane;
					return;
				}
				interactor.InteractionOffset = 0.7f;
				view.Type = ViewType.Player;
			}

			// Token: 0x0600006F RID: 111 RVA: 0x00004AA1 File Offset: 0x00002CA1
			public void ReadFromDisplayClass(ref SetCraneStatus.<>c__DisplayClass1_0 displayClass)
			{
				this.remove_all_cranes = displayClass.remove_all_cranes;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00004ABB File Offset: 0x00002CBB
			public void WriteToDisplayClass(ref SetCraneStatus.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.remove_all_cranes = this.remove_all_cranes;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00004AD8 File Offset: 0x00002CD8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00004B1C File Offset: 0x00002D1C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interactor.For(i), runtimes.runtime_view.For(i));
				}
			}

			// Token: 0x06000073 RID: 115 RVA: 0x00004B8F File Offset: 0x00002D8F
			public void ScheduleTimeInitialize(SetCraneStatus componentSystem, ref SetCraneStatus.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00004BA8 File Offset: 0x00002DA8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000053 RID: 83
			public bool remove_all_cranes;

			// Token: 0x04000054 RID: 84
			public SetCraneStatus <>4__this;

			// Token: 0x04000055 RID: 85
			private SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000056 RID: 86
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000057 RID: 87
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200002C RID: 44
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000075 RID: 117 RVA: 0x00004BC9 File Offset: 0x00002DC9
				public void ScheduleTimeInitialize(SetCraneStatus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interactor.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_view.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000076 RID: 118 RVA: 0x00004BF4 File Offset: 0x00002DF4
				public SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetCraneStatus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interactor = this.forParameter_interactor.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000058 RID: 88
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000059 RID: 89
				private LambdaParameterValueProvider_IComponentData<CIsInteractor> forParameter_interactor;

				// Token: 0x0400005A RID: 90
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_view;

				// Token: 0x0200002D RID: 45
				public struct Runtimes
				{
					// Token: 0x0400005B RID: 91
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400005C RID: 92
					public LambdaParameterValueProvider_IComponentData<CIsInteractor>.Runtime runtime_interactor;

					// Token: 0x0400005D RID: 93
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_view;
				}
			}
		}
	}
}
