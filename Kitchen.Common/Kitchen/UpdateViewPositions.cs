using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000580 RID: 1408
	public class UpdateViewPositions : BurstIncrementalViewSystemBase<UpdateViewPositionData>
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x00046B47 File Offset: 0x00044D47
		protected override MessageType MessageType
		{
			get
			{
				return MessageType.ViewPositionUpdate;
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00046B4C File Offset: 0x00044D4C
		protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<UpdateViewPositionData>.BurstContext bctx)
		{
			UpdateViewPositions.<>c__DisplayClass2_0 CS$<>8__locals1 = default(UpdateViewPositions.<>c__DisplayClass2_0);
			CS$<>8__locals1.bctx = bctx;
			CS$<>8__locals1.time = base.Time.TotalTime;
			CS$<>8__locals1.view_manager = base.EntityViewManager;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 = default(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00046D54 File Offset: 0x00044F54
		private static CPosition CheckForPhysicsUpdate(CLinkedView linked_view, CPosition position_base, EntityViewManager view_manager)
		{
			IObjectView objectView;
			if (view_manager.EntityViews.TryGetValue(linked_view, out objectView) && objectView != null)
			{
				return objectView.GetPosition();
			}
			return position_base;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00046D84 File Offset: 0x00044F84
		private static CPosition ProposeUpdate(bool has_refresh, CLinkedView linked_view, CRequiresView require, CPosition position, float time, ref BurstIncrementalViewSystemBase<UpdateViewPositionData>.BurstContext bctx)
		{
			CPosition cposition = position;
			UpdateViewPositionData updateViewPositionData = new UpdateViewPositionData
			{
				Rotation = position.Rotation,
				Position = cposition,
				Force = (position.ForceSnap || has_refresh),
				Mode = require.ViewMode,
				GameTime = time
			};
			bctx.ProposeUpdate(linked_view, updateViewPositionData, 0);
			position.ForceSnap = false;
			return position;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00046E04 File Offset: 0x00045004
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = UpdateViewPositions.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = UpdateViewPositions.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery = UpdateViewPositions.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(this);
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem);
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob2");
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00046EBC File Offset: 0x000450BC
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CRequiresView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00046F40 File Offset: 0x00045140
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CRequiresView>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CRefreshView>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x00046FE8 File Offset: 0x000451E8
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CRefreshView>(),
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CRequiresView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0004707B File Offset: 0x0004527B
		public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000FC7$BurstDirectCall()
		{
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Initialize();
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x00047082 File Offset: 0x00045282
		public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2_RunWithoutJobSystem_00000FD0$BurstDirectCall()
		{
			UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Initialize();
		}

		// Token: 0x04000E27 RID: 3623
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

		// Token: 0x04000E28 RID: 3624
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

		// Token: 0x04000E29 RID: 3625
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

		// Token: 0x04000E2A RID: 3626
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

		// Token: 0x04000E2B RID: 3627
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob2_entityQuery;

		// Token: 0x04000E2C RID: 3628
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob2_profilerMarker;

		// Token: 0x02000582 RID: 1410
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
		{
			// Token: 0x060010E6 RID: 4326 RVA: 0x000470A0 File Offset: 0x000452A0
			internal void OriginalLambdaBody(Entity entity, ref CPosition position, in CRequiresView require, in CLinkedView linked_view)
			{
				if (!require.PhysicsDriven || position.ForceSnap)
				{
					return;
				}
				position = UpdateViewPositions.CheckForPhysicsUpdate(linked_view, position, this.view_manager);
				position = UpdateViewPositions.ProposeUpdate(false, linked_view, require, position, this.time, ref this.bctx);
			}

			// Token: 0x060010E7 RID: 4327 RVA: 0x00047107 File Offset: 0x00045307
			public void ReadFromDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this.view_manager = displayClass.view_manager;
				this.time = displayClass.time;
				this.bctx = displayClass.bctx;
			}

			// Token: 0x060010E8 RID: 4328 RVA: 0x0004712D File Offset: 0x0004532D
			public void WriteToDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.view_manager = this.view_manager;
				displayClass.time = this.time;
				displayClass.bctx = this.bctx;
			}

			// Token: 0x060010E9 RID: 4329 RVA: 0x00047154 File Offset: 0x00045354
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010EA RID: 4330 RVA: 0x00047198 File Offset: 0x00045398
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_position.For(i), runtimes.runtime_require.For(i), runtimes.runtime_linked_view.For(i));
				}
			}

			// Token: 0x060010EB RID: 4331 RVA: 0x0004721A File Offset: 0x0004541A
			public void ScheduleTimeInitialize(UpdateViewPositions componentSystem, ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060010EC RID: 4332 RVA: 0x00047234 File Offset: 0x00045434
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E30 RID: 3632
			public EntityViewManager view_manager;

			// Token: 0x04000E31 RID: 3633
			public float time;

			// Token: 0x04000E32 RID: 3634
			public BurstIncrementalViewSystemBase<UpdateViewPositionData>.BurstContext bctx;

			// Token: 0x04000E33 RID: 3635
			private UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E34 RID: 3636
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E35 RID: 3637
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000583 RID: 1411
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010ED RID: 4333 RVA: 0x00047255 File Offset: 0x00045455
				public void ScheduleTimeInitialize(UpdateViewPositions componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_require.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010EE RID: 4334 RVA: 0x0004728C File Offset: 0x0004548C
				public UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_require = this.forParameter_require.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E36 RID: 3638
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000E37 RID: 3639
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x04000E38 RID: 3640
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_require;

				// Token: 0x04000E39 RID: 3641
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x02000584 RID: 1412
				public struct Runtimes
				{
					// Token: 0x04000E3A RID: 3642
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000E3B RID: 3643
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x04000E3C RID: 3644
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_require;

					// Token: 0x04000E3D RID: 3645
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
				}
			}
		}

		// Token: 0x02000585 RID: 1413
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
		{
			// Token: 0x060010EF RID: 4335 RVA: 0x000472FB File Offset: 0x000454FB
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, ref CPosition position, in CRequiresView require, in CLinkedView linked_view)
			{
				if (require.PhysicsDriven && !position.ForceSnap)
				{
					return;
				}
				position = UpdateViewPositions.ProposeUpdate(false, linked_view, require, position, this.time, ref this.bctx);
			}

			// Token: 0x060010F0 RID: 4336 RVA: 0x00047339 File Offset: 0x00045539
			public void ReadFromDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this.time = displayClass.time;
				this.bctx = displayClass.bctx;
			}

			// Token: 0x060010F1 RID: 4337 RVA: 0x00047353 File Offset: 0x00045553
			public void WriteToDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.time = this.time;
				displayClass.bctx = this.bctx;
			}

			// Token: 0x060010F2 RID: 4338 RVA: 0x00047370 File Offset: 0x00045570
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010F3 RID: 4339 RVA: 0x000473B4 File Offset: 0x000455B4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_position.For(i), runtimes.runtime_require.For(i), runtimes.runtime_linked_view.For(i));
				}
			}

			// Token: 0x060010F4 RID: 4340 RVA: 0x00047436 File Offset: 0x00045636
			public void ScheduleTimeInitialize(UpdateViewPositions componentSystem, ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060010F5 RID: 4341 RVA: 0x0004744E File Offset: 0x0004564E
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060010F6 RID: 4342 RVA: 0x00047458 File Offset: 0x00045658
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E3E RID: 3646
			public float time;

			// Token: 0x04000E3F RID: 3647
			public BurstIncrementalViewSystemBase<UpdateViewPositionData>.BurstContext bctx;

			// Token: 0x04000E40 RID: 3648
			private UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E41 RID: 3649
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E42 RID: 3650
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E43 RID: 3651
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000586 RID: 1414
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010F7 RID: 4343 RVA: 0x00047479 File Offset: 0x00045679
				public void ScheduleTimeInitialize(UpdateViewPositions componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_require.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010F8 RID: 4344 RVA: 0x000474B0 File Offset: 0x000456B0
				public UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_require = this.forParameter_require.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E44 RID: 3652
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000E45 RID: 3653
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x04000E46 RID: 3654
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_require;

				// Token: 0x04000E47 RID: 3655
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x02000587 RID: 1415
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E48 RID: 3656
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000E49 RID: 3657
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x04000E4A RID: 3658
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_require;

					// Token: 0x04000E4B RID: 3659
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
				}
			}

			// Token: 0x02000588 RID: 1416
			// (Invoke) Token: 0x060010FA RID: 4346
			public unsafe delegate void RunWithoutJobSystem_00000FC7$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000589 RID: 1417
			internal static class RunWithoutJobSystem_00000FC7$BurstDirectCall
			{
				// Token: 0x060010FD RID: 4349 RVA: 0x0004751F File Offset: 0x0004571F
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Pointer == 0)
					{
						UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.DeferredCompilation, methodof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Pointer;
				}

				// Token: 0x060010FE RID: 4350 RVA: 0x0004754C File Offset: 0x0004574C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060010FF RID: 4351 RVA: 0x00047564 File Offset: 0x00045764
				public unsafe static void Constructor()
				{
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06001100 RID: 4352 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06001101 RID: 4353 RVA: 0x00047575 File Offset: 0x00045775
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000FC7$BurstDirectCall()
				{
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.Constructor();
				}

				// Token: 0x06001102 RID: 4354 RVA: 0x0004757C File Offset: 0x0004577C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000FC7$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E4C RID: 3660
				private static IntPtr Pointer;

				// Token: 0x04000E4D RID: 3661
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200058A RID: 1418
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 : IJobChunk
		{
			// Token: 0x06001103 RID: 4355 RVA: 0x000475AF File Offset: 0x000457AF
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, ref CPosition position, in CRequiresView require, in CLinkedView linked_view)
			{
				if (require.PhysicsDriven && !position.ForceSnap)
				{
					return;
				}
				position = UpdateViewPositions.ProposeUpdate(true, linked_view, require, position, this.time, ref this.bctx);
			}

			// Token: 0x06001104 RID: 4356 RVA: 0x000475ED File Offset: 0x000457ED
			public void ReadFromDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this.time = displayClass.time;
				this.bctx = displayClass.bctx;
			}

			// Token: 0x06001105 RID: 4357 RVA: 0x00047607 File Offset: 0x00045807
			public void WriteToDisplayClass(ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.time = this.time;
				displayClass.bctx = this.bctx;
			}

			// Token: 0x06001106 RID: 4358 RVA: 0x00047624 File Offset: 0x00045824
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001107 RID: 4359 RVA: 0x00047668 File Offset: 0x00045868
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_position.For(i), runtimes.runtime_require.For(i), runtimes.runtime_linked_view.For(i));
				}
			}

			// Token: 0x06001108 RID: 4360 RVA: 0x000476EA File Offset: 0x000458EA
			public void ScheduleTimeInitialize(UpdateViewPositions componentSystem, ref UpdateViewPositions.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001109 RID: 4361 RVA: 0x00047702 File Offset: 0x00045902
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600110A RID: 4362 RVA: 0x0004770C File Offset: 0x0004590C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 ptr = ref UnsafeUtility.AsRef<UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E4E RID: 3662
			public float time;

			// Token: 0x04000E4F RID: 3663
			public BurstIncrementalViewSystemBase<UpdateViewPositionData>.BurstContext bctx;

			// Token: 0x04000E50 RID: 3664
			private UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E51 RID: 3665
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E52 RID: 3666
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E53 RID: 3667
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200058B RID: 1419
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600110B RID: 4363 RVA: 0x0004772D File Offset: 0x0004592D
				public void ScheduleTimeInitialize(UpdateViewPositions componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_require.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600110C RID: 4364 RVA: 0x00047764 File Offset: 0x00045964
				public UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_require = this.forParameter_require.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E54 RID: 3668
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000E55 RID: 3669
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x04000E56 RID: 3670
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_require;

				// Token: 0x04000E57 RID: 3671
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x0200058C RID: 1420
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E58 RID: 3672
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000E59 RID: 3673
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x04000E5A RID: 3674
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_require;

					// Token: 0x04000E5B RID: 3675
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
				}
			}

			// Token: 0x0200058D RID: 1421
			// (Invoke) Token: 0x0600110E RID: 4366
			public unsafe delegate void RunWithoutJobSystem_00000FD0$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200058E RID: 1422
			internal static class RunWithoutJobSystem_00000FD0$BurstDirectCall
			{
				// Token: 0x06001111 RID: 4369 RVA: 0x000477D3 File Offset: 0x000459D3
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Pointer == 0)
					{
						UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.DeferredCompilation, methodof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Pointer;
				}

				// Token: 0x06001112 RID: 4370 RVA: 0x00047800 File Offset: 0x00045A00
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06001113 RID: 4371 RVA: 0x00047818 File Offset: 0x00045A18
				public unsafe static void Constructor()
				{
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06001114 RID: 4372 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06001115 RID: 4373 RVA: 0x00047829 File Offset: 0x00045A29
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000FD0$BurstDirectCall()
				{
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.Constructor();
				}

				// Token: 0x06001116 RID: 4374 RVA: 0x00047830 File Offset: 0x00045A30
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_00000FD0$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateViewPositions.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E5C RID: 3676
				private static IntPtr Pointer;

				// Token: 0x04000E5D RID: 3677
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
