using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000168 RID: 360
	[UpdateInGroup(typeof(HighPriorityInteractionGroup))]
	public class UpdateTakesDuration : GameSystemBase
	{
		// Token: 0x06000374 RID: 884 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		protected override void OnUpdate()
		{
			UpdateTakesDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateTakesDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00010120 File Offset: 0x0000E320
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateTakesDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = UpdateTakesDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001019C File Offset: 0x0000E39C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00010224 File Offset: 0x0000E424
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CInstantlyCompleteDuration>(),
				ComponentType.ReadWrite<CPreventUse>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000102BA File Offset: 0x0000E4BA
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002CE$BurstDirectCall()
		{
			UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Initialize();
		}

		// Token: 0x04000327 RID: 807
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000328 RID: 808
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000329 RID: 809
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x0400032A RID: 810
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x0200016A RID: 362
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600037D RID: 893 RVA: 0x000102EC File Offset: 0x0000E4EC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				if (duration.IsLocked || this._ComponentDataFromEntity_CIsInactive_0.HasComponent(e))
				{
					if (duration.Active)
					{
						duration.Active = false;
						return;
					}
				}
				else if (!duration.Active)
				{
					duration.Remaining = duration.Total;
					duration.Active = true;
				}
			}

			// Token: 0x0600037E RID: 894 RVA: 0x0000224F File Offset: 0x0000044F
			public void ReadFromDisplayClass(ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
			}

			// Token: 0x0600037F RID: 895 RVA: 0x0000224F File Offset: 0x0000044F
			public void WriteToDisplayClass(ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
			}

			// Token: 0x06000380 RID: 896 RVA: 0x0001033C File Offset: 0x0000E53C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000381 RID: 897 RVA: 0x00010380 File Offset: 0x0000E580
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x06000382 RID: 898 RVA: 0x000103E4 File Offset: 0x0000E5E4
			public void ScheduleTimeInitialize(UpdateTakesDuration componentSystem, ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CIsInactive_0 = componentSystem.GetComponentDataFromEntity<CIsInactive>(true);
			}

			// Token: 0x06000383 RID: 899 RVA: 0x00010409 File Offset: 0x0000E609
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000384 RID: 900 RVA: 0x00010414 File Offset: 0x0000E614
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400032D RID: 813
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsInactive> _ComponentDataFromEntity_CIsInactive_0;

			// Token: 0x0400032E RID: 814
			private UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400032F RID: 815
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000330 RID: 816
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000331 RID: 817
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200016B RID: 363
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000385 RID: 901 RVA: 0x00010435 File Offset: 0x0000E635
				public void ScheduleTimeInitialize(UpdateTakesDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000386 RID: 902 RVA: 0x00010454 File Offset: 0x0000E654
				public UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000332 RID: 818
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000333 RID: 819
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0200016C RID: 364
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000334 RID: 820
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000335 RID: 821
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}

			// Token: 0x0200016D RID: 365
			// (Invoke) Token: 0x06000388 RID: 904
			public unsafe delegate void RunWithoutJobSystem_000002CE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200016E RID: 366
			internal static class RunWithoutJobSystem_000002CE$BurstDirectCall
			{
				// Token: 0x0600038B RID: 907 RVA: 0x00010499 File Offset: 0x0000E699
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Pointer == 0)
					{
						UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.DeferredCompilation, methodof(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Pointer;
				}

				// Token: 0x0600038C RID: 908 RVA: 0x000104C8 File Offset: 0x0000E6C8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600038D RID: 909 RVA: 0x000104E0 File Offset: 0x0000E6E0
				public unsafe static void Constructor()
				{
					UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600038E RID: 910 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600038F RID: 911 RVA: 0x000104F1 File Offset: 0x0000E6F1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002CE$BurstDirectCall()
				{
					UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000390 RID: 912 RVA: 0x000104F8 File Offset: 0x0000E6F8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000336 RID: 822
				private static IntPtr Pointer;

				// Token: 0x04000337 RID: 823
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200016F RID: 367
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000391 RID: 913 RVA: 0x0001052C File Offset: 0x0000E72C
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				if (duration.Remaining <= 0f)
				{
					duration.Active = false;
				}
				float num = this.dt;
				duration.Remaining = math.clamp(duration.Remaining, 0f, duration.Total);
				if (!duration.Active)
				{
					duration.CurrentChange = 0f;
					return;
				}
				float num2 = 0f;
				if (duration.Manual)
				{
					Entity entity = e;
					CDurationInteractionProxy cdurationInteractionProxy;
					if (this.<>4__this.Require<CDurationInteractionProxy>(e, out cdurationInteractionProxy))
					{
						entity = cdurationInteractionProxy.Proxy;
					}
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer;
					if (this.<>4__this.RequireBuffer<CBeingActedOnBy>(entity, out dynamicBuffer))
					{
						for (int i = 0; i < dynamicBuffer.Length; i++)
						{
							CBeingActedOnBy cbeingActedOnBy = dynamicBuffer[i];
							CAttemptingInteraction cattemptingInteraction;
							if (!cbeingActedOnBy.IsTransferOnly && this.<>4__this.Require<CAttemptingInteraction>(cbeingActedOnBy.Interactor, out cattemptingInteraction) && cattemptingInteraction.Mode == duration.Mode && cattemptingInteraction.Result == InteractionResult.None)
							{
								CItemHolder citemHolder;
								if (this.<>4__this.Require<CItemHolder>(cbeingActedOnBy.Interactor, out citemHolder))
								{
									if (!(citemHolder.HeldItem == default(Entity)) && duration.ManualNeedsEmptyHands)
									{
										goto IL_0193;
									}
								}
								else if (duration.ManualNeedsEmptyHands)
								{
									goto IL_0193;
								}
								CToolUser ctoolUser;
								CDurationTool cdurationTool;
								if (this.<>4__this.Require<CToolUser>(cbeingActedOnBy.Interactor, out ctoolUser) && this.<>4__this.Require<CDurationTool>(ctoolUser.CurrentTool, out cdurationTool) && cdurationTool.Type == duration.RelevantTool)
								{
									num2 += cdurationTool.Factor - 1f;
								}
								num2 += 1f;
								if (!duration.RequiresRelease)
								{
									cattemptingInteraction.Result = InteractionResult.Performed;
									this._ComponentDataFromEntity_CAttemptingInteraction_0[cbeingActedOnBy.Interactor] = cattemptingInteraction;
								}
							}
							IL_0193:;
						}
					}
					if (this._ComponentDataFromEntity_CBeingLookedAt_1.HasComponent(e))
					{
						Entity interactor = this._ComponentDataFromEntity_CBeingLookedAt_1[e].Interactor;
						CAttemptingInteraction cattemptingInteraction2;
						if (this.<>4__this.Has<CPlayer>(interactor) && this.<>4__this.Require<CAttemptingInteraction>(interactor, out cattemptingInteraction2))
						{
							cattemptingInteraction2.Result = InteractionResult.Possible;
							this._ComponentDataFromEntity_CAttemptingInteraction_0[interactor] = cattemptingInteraction2;
						}
					}
					if (duration.RequiresRelease)
					{
						duration.RequiresRelease = num2 > 0f;
						num2 = 0f;
					}
				}
				else
				{
					num2 = 1f;
				}
				if (num2 > 0f)
				{
					duration.Remaining -= num * num2;
					duration.CurrentChange = num2;
					return;
				}
				if (!duration.PreserveProgress)
				{
					duration.Remaining += num;
					duration.CurrentChange = -1f;
					return;
				}
				duration.CurrentChange = 0f;
			}

			// Token: 0x06000392 RID: 914 RVA: 0x000107B8 File Offset: 0x0000E9B8
			public void ReadFromDisplayClass(ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000393 RID: 915 RVA: 0x000107D2 File Offset: 0x0000E9D2
			public void WriteToDisplayClass(ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000394 RID: 916 RVA: 0x000107EC File Offset: 0x0000E9EC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000395 RID: 917 RVA: 0x00010830 File Offset: 0x0000EA30
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x06000396 RID: 918 RVA: 0x00010894 File Offset: 0x0000EA94
			public void ScheduleTimeInitialize(UpdateTakesDuration componentSystem, ref UpdateTakesDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAttemptingInteraction_0 = componentSystem.GetComponentDataFromEntity<CAttemptingInteraction>(false);
				this._ComponentDataFromEntity_CBeingLookedAt_1 = componentSystem.GetComponentDataFromEntity<CBeingLookedAt>(true);
			}

			// Token: 0x06000397 RID: 919 RVA: 0x000108C8 File Offset: 0x0000EAC8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000338 RID: 824
			public float dt;

			// Token: 0x04000339 RID: 825
			public UpdateTakesDuration <>4__this;

			// Token: 0x0400033A RID: 826
			[NoAlias]
			private ComponentDataFromEntity<CAttemptingInteraction> _ComponentDataFromEntity_CAttemptingInteraction_0;

			// Token: 0x0400033B RID: 827
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CBeingLookedAt> _ComponentDataFromEntity_CBeingLookedAt_1;

			// Token: 0x0400033C RID: 828
			private UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400033D RID: 829
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400033E RID: 830
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000170 RID: 368
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000398 RID: 920 RVA: 0x000108E9 File Offset: 0x0000EAE9
				public void ScheduleTimeInitialize(UpdateTakesDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000399 RID: 921 RVA: 0x00010908 File Offset: 0x0000EB08
				public UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateTakesDuration.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400033F RID: 831
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000340 RID: 832
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000171 RID: 369
				public struct Runtimes
				{
					// Token: 0x04000341 RID: 833
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000342 RID: 834
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
