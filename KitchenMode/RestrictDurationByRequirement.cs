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
	// Token: 0x02000153 RID: 339
	[UpdateInGroup(typeof(DurationLocks))]
	public class RestrictDurationByRequirement : GameSystemBase
	{
		// Token: 0x06000322 RID: 802 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CScheduledCustomer) });
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTakesDuration),
				typeof(CDurationRequirement)
			}));
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000F34C File Offset: 0x0000D54C
		protected override void OnUpdate()
		{
			RestrictDurationByRequirement.<>c__DisplayClass2_0 CS$<>8__locals1 = default(RestrictDurationByRequirement.<>c__DisplayClass2_0);
			CS$<>8__locals1.time = base.GetOrCreate<STime>();
			CS$<>8__locals1.no_scheduled_customers = this.ScheduledCustomers.IsEmpty;
			ForEachLambdaJobDescription entities = base.Entities;
			RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000F420 File Offset: 0x0000D620
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RestrictDurationByRequirement.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000F470 File Offset: 0x0000D670
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CDurationRequirement>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000F4E3 File Offset: 0x0000D6E3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000029F$BurstDirectCall()
		{
			RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Initialize();
		}

		// Token: 0x040002F4 RID: 756
		private EntityQuery ScheduledCustomers;

		// Token: 0x040002F5 RID: 757
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002F6 RID: 758
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000155 RID: 341
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600032A RID: 810 RVA: 0x0000F500 File Offset: 0x0000D700
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CDurationRequirement requirement)
			{
				if (requirement.NeedsBeforeClosing)
				{
					duration.IsLocked |= this.time.TimeOfDay >= 0.99f;
				}
				if (requirement.NeedsScheduledCustomers)
				{
					duration.IsLocked |= this.no_scheduled_customers;
				}
			}

			// Token: 0x0600032B RID: 811 RVA: 0x0000F54C File Offset: 0x0000D74C
			public void ReadFromDisplayClass(ref RestrictDurationByRequirement.<>c__DisplayClass2_0 displayClass)
			{
				this.time = displayClass.time;
				this.no_scheduled_customers = displayClass.no_scheduled_customers;
			}

			// Token: 0x0600032C RID: 812 RVA: 0x0000F566 File Offset: 0x0000D766
			public void WriteToDisplayClass(ref RestrictDurationByRequirement.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.time = this.time;
				displayClass.no_scheduled_customers = this.no_scheduled_customers;
			}

			// Token: 0x0600032D RID: 813 RVA: 0x0000F580 File Offset: 0x0000D780
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600032E RID: 814 RVA: 0x0000F5C4 File Offset: 0x0000D7C4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_requirement.For(i));
				}
			}

			// Token: 0x0600032F RID: 815 RVA: 0x0000F637 File Offset: 0x0000D837
			public void ScheduleTimeInitialize(RestrictDurationByRequirement componentSystem, ref RestrictDurationByRequirement.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000330 RID: 816 RVA: 0x0000F64F File Offset: 0x0000D84F
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000331 RID: 817 RVA: 0x0000F658 File Offset: 0x0000D858
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002F9 RID: 761
			public STime time;

			// Token: 0x040002FA RID: 762
			public bool no_scheduled_customers;

			// Token: 0x040002FB RID: 763
			private RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002FC RID: 764
			[NativeDisableUnsafePtrRestriction]
			private unsafe RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002FD RID: 765
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002FE RID: 766
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000156 RID: 342
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000332 RID: 818 RVA: 0x0000F679 File Offset: 0x0000D879
				public void ScheduleTimeInitialize(RestrictDurationByRequirement componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_requirement.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000333 RID: 819 RVA: 0x0000F6A4 File Offset: 0x0000D8A4
				public RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_requirement = this.forParameter_requirement.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002FF RID: 767
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000300 RID: 768
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000301 RID: 769
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CDurationRequirement> forParameter_requirement;

				// Token: 0x02000157 RID: 343
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000302 RID: 770
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000303 RID: 771
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000304 RID: 772
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CDurationRequirement>.Runtime runtime_requirement;
				}
			}

			// Token: 0x02000158 RID: 344
			// (Invoke) Token: 0x06000335 RID: 821
			public unsafe delegate void RunWithoutJobSystem_0000029F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000159 RID: 345
			internal static class RunWithoutJobSystem_0000029F$BurstDirectCall
			{
				// Token: 0x06000338 RID: 824 RVA: 0x0000F6FE File Offset: 0x0000D8FE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Pointer == 0)
					{
						RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.DeferredCompilation, methodof(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000339 RID: 825 RVA: 0x0000F72C File Offset: 0x0000D92C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600033A RID: 826 RVA: 0x0000F744 File Offset: 0x0000D944
				public unsafe static void Constructor()
				{
					RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600033B RID: 827 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600033C RID: 828 RVA: 0x0000F755 File Offset: 0x0000D955
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000029F$BurstDirectCall()
				{
					RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.Constructor();
				}

				// Token: 0x0600033D RID: 829 RVA: 0x0000F75C File Offset: 0x0000D95C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000029F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RestrictDurationByRequirement.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000305 RID: 773
				private static IntPtr Pointer;

				// Token: 0x04000306 RID: 774
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
