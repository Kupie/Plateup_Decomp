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
	// Token: 0x02000089 RID: 137
	public class UpdateApplianceView : BurstIncrementalViewSystemBase<ApplianceView.ViewData>
	{
		// Token: 0x06000125 RID: 293 RVA: 0x00005BF4 File Offset: 0x00003DF4
		protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ApplianceView.ViewData>.BurstContext bctx)
		{
			UpdateApplianceView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateApplianceView.<>c__DisplayClass0_0);
			CS$<>8__locals1.bctx = bctx;
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3 = default(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2);
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
			}
			finally
			{
				this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005E14 File Offset: 0x00004014
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = UpdateApplianceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = UpdateApplianceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			this.<>PopulateNewViewUpdates_LambdaJob2_entityQuery = UpdateApplianceView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(this);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem);
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>PopulateNewViewUpdates_LambdaJob2_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob2");
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005EDC File Offset: 0x000040DC
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHeldAppliance>() };
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CBeingLookedAt>(),
				ComponentType.ReadWrite<CBeingActedOn>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005FA8 File Offset: 0x000041A8
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CBeingLookedAt>(),
				ComponentType.ReadWrite<CBeingActedOn>(),
				ComponentType.ReadWrite<CHeldAppliance>()
			};
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CDrawApplianceUsing>(),
				ComponentType.ReadWrite<CDestroyApplianceAtDay>(),
				ComponentType.ReadWrite<CPreventUse>(),
				ComponentType.ReadWrite<CIsOnFire>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000060B4 File Offset: 0x000042B4
		public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CDrawApplianceUsing>(),
				ComponentType.ReadWrite<CDestroyApplianceAtDay>(),
				ComponentType.ReadWrite<CPreventUse>(),
				ComponentType.ReadWrite<CIsOnFire>(),
				ComponentType.ReadWrite<CBeingLookedAt>(),
				ComponentType.ReadWrite<CBeingActedOn>(),
				ComponentType.ReadWrite<CHeldAppliance>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000061AA File Offset: 0x000043AA
		public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_000000F9$BurstDirectCall()
		{
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Initialize();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000061B1 File Offset: 0x000043B1
		public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000102$BurstDirectCall()
		{
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Initialize();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000061B8 File Offset: 0x000043B8
		public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2_RunWithoutJobSystem_0000010B$BurstDirectCall()
		{
			UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Initialize();
		}

		// Token: 0x04000100 RID: 256
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

		// Token: 0x04000101 RID: 257
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

		// Token: 0x04000102 RID: 258
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

		// Token: 0x04000103 RID: 259
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

		// Token: 0x04000104 RID: 260
		private EntityQuery <>PopulateNewViewUpdates_LambdaJob2_entityQuery;

		// Token: 0x04000105 RID: 261
		private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob2_profilerMarker;

		// Token: 0x0200008B RID: 139
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000132 RID: 306 RVA: 0x000061FC File Offset: 0x000043FC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CAppliance appliance)
			{
				bool flag = false;
				CBeingLookedAt cbeingLookedAt;
				if (this.ctx.Require<CBeingLookedAt>(entity, out cbeingLookedAt))
				{
					Entity interactor = cbeingLookedAt.Interactor;
					CAttemptingInteraction cattemptingInteraction;
					if (this.ctx.Has<CPlayer>(interactor) && this.ctx.Require<CAttemptingInteraction>(interactor, out cattemptingInteraction))
					{
						flag = cattemptingInteraction.Result > InteractionResult.None;
					}
				}
				DynamicBuffer<CBeingActedOnBy> dynamicBuffer;
				if (this.ctx.RequireBuffer<CBeingActedOnBy>(entity, out dynamicBuffer) && !dynamicBuffer.IsEmpty)
				{
					foreach (CBeingActedOnBy cbeingActedOnBy in dynamicBuffer)
					{
						CAttemptingInteraction cattemptingInteraction2;
						if (this.ctx.Has<CPlayer>(cbeingActedOnBy.Interactor) && this.ctx.Require<CAttemptingInteraction>(cbeingActedOnBy.Interactor, out cattemptingInteraction2))
						{
							flag |= cattemptingInteraction2.Result > InteractionResult.None;
							break;
						}
					}
				}
				int num = 0;
				CDrawApplianceUsing cdrawApplianceUsing;
				if (this.ctx.Require<CDrawApplianceUsing>(entity, out cdrawApplianceUsing))
				{
					num = cdrawApplianceUsing.DrawApplianceID;
				}
				CDestroyApplianceAtDay cdestroyApplianceAtDay;
				ApplianceView.ViewData viewData = new ApplianceView.ViewData
				{
					ApplianceID = appliance.ID,
					Broken = this.ctx.Has<CPreventUse>(entity),
					InteractTarget = flag,
					DrawUsing = num,
					MarkedForDeletion = (this.ctx.Require<CDestroyApplianceAtDay>(entity, out cdestroyApplianceAtDay) && !cdestroyApplianceAtDay.HideBin),
					IsOnFire = this.ctx.Has<CIsOnFire>(entity)
				};
				this.bctx.ProposeUpdate(linked_view.Identifier, viewData, 0);
			}

			// Token: 0x06000133 RID: 307 RVA: 0x00006380 File Offset: 0x00004580
			public void ReadFromDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
				this.bctx = displayClass.bctx;
			}

			// Token: 0x06000134 RID: 308 RVA: 0x0000639A File Offset: 0x0000459A
			public void WriteToDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
				displayClass.bctx = this.bctx;
			}

			// Token: 0x06000135 RID: 309 RVA: 0x000063B4 File Offset: 0x000045B4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000136 RID: 310 RVA: 0x000063F8 File Offset: 0x000045F8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i));
				}
			}

			// Token: 0x06000137 RID: 311 RVA: 0x0000647A File Offset: 0x0000467A
			public void ScheduleTimeInitialize(UpdateApplianceView componentSystem, ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000138 RID: 312 RVA: 0x00006492 File Offset: 0x00004692
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000139 RID: 313 RVA: 0x0000649C File Offset: 0x0000469C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000108 RID: 264
			public EntityContext ctx;

			// Token: 0x04000109 RID: 265
			public BurstIncrementalViewSystemBase<ApplianceView.ViewData>.BurstContext bctx;

			// Token: 0x0400010A RID: 266
			private UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400010B RID: 267
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400010C RID: 268
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400010D RID: 269
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200008C RID: 140
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600013A RID: 314 RVA: 0x000064BD File Offset: 0x000046BD
				public void ScheduleTimeInitialize(UpdateApplianceView componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600013B RID: 315 RVA: 0x000064F4 File Offset: 0x000046F4
				public UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400010E RID: 270
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x0400010F RID: 271
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x04000110 RID: 272
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000111 RID: 273
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x0200008D RID: 141
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000112 RID: 274
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000113 RID: 275
					[NoAlias]
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000114 RID: 276
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

					// Token: 0x04000115 RID: 277
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;
				}
			}

			// Token: 0x0200008E RID: 142
			// (Invoke) Token: 0x0600013D RID: 317
			public unsafe delegate void RunWithoutJobSystem_000000F9$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200008F RID: 143
			internal static class RunWithoutJobSystem_000000F9$BurstDirectCall
			{
				// Token: 0x06000140 RID: 320 RVA: 0x00006565 File Offset: 0x00004765
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Pointer == 0)
					{
						UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.DeferredCompilation, methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Pointer;
				}

				// Token: 0x06000141 RID: 321 RVA: 0x00006594 File Offset: 0x00004794
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000142 RID: 322 RVA: 0x000065AC File Offset: 0x000047AC
				public unsafe static void Constructor()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000143 RID: 323 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000144 RID: 324 RVA: 0x000065BD File Offset: 0x000047BD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000F9$BurstDirectCall()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.Constructor();
				}

				// Token: 0x06000145 RID: 325 RVA: 0x000065C4 File Offset: 0x000047C4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000F9$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000116 RID: 278
				private static IntPtr Pointer;

				// Token: 0x04000117 RID: 279
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000090 RID: 144
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000146 RID: 326 RVA: 0x000065F8 File Offset: 0x000047F8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CAppliance appliance)
			{
				int num = 0;
				CDrawApplianceUsing cdrawApplianceUsing;
				if (this.ctx.Require<CDrawApplianceUsing>(entity, out cdrawApplianceUsing))
				{
					num = cdrawApplianceUsing.DrawApplianceID;
				}
				CDestroyApplianceAtDay cdestroyApplianceAtDay;
				ApplianceView.ViewData viewData = new ApplianceView.ViewData
				{
					ApplianceID = appliance.ID,
					Broken = this.ctx.Has<CPreventUse>(entity),
					InteractTarget = false,
					DrawUsing = num,
					MarkedForDeletion = (this.ctx.Require<CDestroyApplianceAtDay>(entity, out cdestroyApplianceAtDay) && !cdestroyApplianceAtDay.HideBin),
					IsOnFire = this.ctx.Has<CIsOnFire>(entity)
				};
				this.bctx.ProposeUpdate(linked_view.Identifier, viewData, 0);
			}

			// Token: 0x06000147 RID: 327 RVA: 0x000066A3 File Offset: 0x000048A3
			public void ReadFromDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this.ctx = displayClass.ctx;
				this.bctx = displayClass.bctx;
			}

			// Token: 0x06000148 RID: 328 RVA: 0x000066BD File Offset: 0x000048BD
			public void WriteToDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ctx = this.ctx;
				displayClass.bctx = this.bctx;
			}

			// Token: 0x06000149 RID: 329 RVA: 0x000066D8 File Offset: 0x000048D8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600014A RID: 330 RVA: 0x0000671C File Offset: 0x0000491C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i));
				}
			}

			// Token: 0x0600014B RID: 331 RVA: 0x0000679E File Offset: 0x0000499E
			public void ScheduleTimeInitialize(UpdateApplianceView componentSystem, ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600014C RID: 332 RVA: 0x000067B6 File Offset: 0x000049B6
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x000067C0 File Offset: 0x000049C0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000118 RID: 280
			public EntityContext ctx;

			// Token: 0x04000119 RID: 281
			public BurstIncrementalViewSystemBase<ApplianceView.ViewData>.BurstContext bctx;

			// Token: 0x0400011A RID: 282
			private UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400011B RID: 283
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400011C RID: 284
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400011D RID: 285
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000091 RID: 145
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600014E RID: 334 RVA: 0x000067E1 File Offset: 0x000049E1
				public void ScheduleTimeInitialize(UpdateApplianceView componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600014F RID: 335 RVA: 0x00006818 File Offset: 0x00004A18
				public UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400011E RID: 286
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x0400011F RID: 287
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x04000120 RID: 288
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000121 RID: 289
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x02000092 RID: 146
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000122 RID: 290
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000123 RID: 291
					[NoAlias]
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000124 RID: 292
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

					// Token: 0x04000125 RID: 293
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;
				}
			}

			// Token: 0x02000093 RID: 147
			// (Invoke) Token: 0x06000151 RID: 337
			public unsafe delegate void RunWithoutJobSystem_00000102$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000094 RID: 148
			internal static class RunWithoutJobSystem_00000102$BurstDirectCall
			{
				// Token: 0x06000154 RID: 340 RVA: 0x00006889 File Offset: 0x00004A89
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer == 0)
					{
						UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.DeferredCompilation, methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Pointer;
				}

				// Token: 0x06000155 RID: 341 RVA: 0x000068B8 File Offset: 0x00004AB8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000156 RID: 342 RVA: 0x000068D0 File Offset: 0x00004AD0
				public unsafe static void Constructor()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000157 RID: 343 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000158 RID: 344 RVA: 0x000068E1 File Offset: 0x00004AE1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000102$BurstDirectCall()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.Constructor();
				}

				// Token: 0x06000159 RID: 345 RVA: 0x000068E8 File Offset: 0x00004AE8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000102$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000126 RID: 294
				private static IntPtr Pointer;

				// Token: 0x04000127 RID: 295
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000095 RID: 149
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 : IJobChunk
		{
			// Token: 0x0600015A RID: 346 RVA: 0x0000691C File Offset: 0x00004B1C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CAppliance appliance)
			{
				ApplianceView.ViewData viewData = new ApplianceView.ViewData
				{
					ApplianceID = appliance.ID,
					Broken = false,
					InteractTarget = false,
					DrawUsing = 0,
					MarkedForDeletion = false,
					IsOnFire = false
				};
				this.bctx.ProposeUpdate(linked_view.Identifier, viewData, 0);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x0000697C File Offset: 0x00004B7C
			public void ReadFromDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this.bctx = displayClass.bctx;
			}

			// Token: 0x0600015C RID: 348 RVA: 0x0000698A File Offset: 0x00004B8A
			public void WriteToDisplayClass(ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.bctx = this.bctx;
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00006998 File Offset: 0x00004B98
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x000069DC File Offset: 0x00004BDC
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i));
				}
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00006A5E File Offset: 0x00004C5E
			public void ScheduleTimeInitialize(UpdateApplianceView componentSystem, ref UpdateApplianceView.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000160 RID: 352 RVA: 0x00006A76 File Offset: 0x00004C76
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x00006A80 File Offset: 0x00004C80
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 ptr = ref UnsafeUtility.AsRef<UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000128 RID: 296
			public BurstIncrementalViewSystemBase<ApplianceView.ViewData>.BurstContext bctx;

			// Token: 0x04000129 RID: 297
			private UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400012A RID: 298
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400012B RID: 299
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400012C RID: 300
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000096 RID: 150
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000162 RID: 354 RVA: 0x00006AA1 File Offset: 0x00004CA1
				public void ScheduleTimeInitialize(UpdateApplianceView componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000163 RID: 355 RVA: 0x00006AD8 File Offset: 0x00004CD8
				public UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400012D RID: 301
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x0400012E RID: 302
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x0400012F RID: 303
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000130 RID: 304
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x02000097 RID: 151
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000131 RID: 305
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000132 RID: 306
					[NoAlias]
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000133 RID: 307
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

					// Token: 0x04000134 RID: 308
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;
				}
			}

			// Token: 0x02000098 RID: 152
			// (Invoke) Token: 0x06000165 RID: 357
			public unsafe delegate void RunWithoutJobSystem_0000010B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000099 RID: 153
			internal static class RunWithoutJobSystem_0000010B$BurstDirectCall
			{
				// Token: 0x06000168 RID: 360 RVA: 0x00006B49 File Offset: 0x00004D49
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Pointer == 0)
					{
						UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.DeferredCompilation, methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Pointer;
				}

				// Token: 0x06000169 RID: 361 RVA: 0x00006B78 File Offset: 0x00004D78
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600016A RID: 362 RVA: 0x00006B90 File Offset: 0x00004D90
				public unsafe static void Constructor()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600016B RID: 363 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x0600016C RID: 364 RVA: 0x00006BA1 File Offset: 0x00004DA1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000010B$BurstDirectCall()
				{
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.Constructor();
				}

				// Token: 0x0600016D RID: 365 RVA: 0x00006BA8 File Offset: 0x00004DA8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem_0000010B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateApplianceView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000135 RID: 309
				private static IntPtr Pointer;

				// Token: 0x04000136 RID: 310
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
