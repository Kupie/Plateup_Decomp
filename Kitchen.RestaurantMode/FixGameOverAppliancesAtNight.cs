using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000E4 RID: 228
	public class FixGameOverAppliancesAtNight : NightSystem
	{
		// Token: 0x06000305 RID: 773 RVA: 0x0000D908 File Offset: 0x0000BB08
		protected override void OnUpdate()
		{
			FixGameOverAppliancesAtNight.<>c__DisplayClass0_0 CS$<>8__locals1 = default(FixGameOverAppliancesAtNight.<>c__DisplayClass0_0);
			SDay sday;
			if (!base.Require<SDay>(out sday))
			{
				return;
			}
			if (!base.HasStatus(RestaurantStatus.ExtraLivesRegenerate) && sday.Day > 3)
			{
				return;
			}
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000DA04 File Offset: 0x0000BC04
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FixGameOverAppliancesAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000DA54 File Offset: 0x0000BC54
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPreventGameOverConsumed>(),
				ComponentType.ReadOnly<CIsBroken>(),
				ComponentType.ReadOnly<CPermanentlyBroken>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000DAD7 File Offset: 0x0000BCD7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000239$BurstDirectCall()
		{
			FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Initialize();
		}

		// Token: 0x04000200 RID: 512
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000201 RID: 513
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000E6 RID: 230
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600030C RID: 780 RVA: 0x0000DADE File Offset: 0x0000BCDE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPreventGameOverConsumed consumed, in CIsBroken broken, in CPermanentlyBroken pb)
			{
				this.ecb.AddComponent<CPreventGameOver>(e);
				this.ecb.RemoveComponent<CPreventGameOverConsumed>(e);
				this.ecb.RemoveComponent<CIsBroken>(e);
				this.ecb.RemoveComponent<CPermanentlyBroken>(e);
			}

			// Token: 0x0600030D RID: 781 RVA: 0x0000DB10 File Offset: 0x0000BD10
			public void ReadFromDisplayClass(ref FixGameOverAppliancesAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600030E RID: 782 RVA: 0x0000DB1E File Offset: 0x0000BD1E
			public void WriteToDisplayClass(ref FixGameOverAppliancesAtNight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600030F RID: 783 RVA: 0x0000DB2C File Offset: 0x0000BD2C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000310 RID: 784 RVA: 0x0000DB70 File Offset: 0x0000BD70
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CPreventGameOverConsumed cpreventGameOverConsumed = runtimes.runtime_consumed.For(i);
					CIsBroken cisBroken = runtimes.runtime_broken.For(i);
					CPermanentlyBroken cpermanentlyBroken = runtimes.runtime_pb.For(i);
					this.OriginalLambdaBody(entity, in cpreventGameOverConsumed, in cisBroken, in cpermanentlyBroken);
				}
			}

			// Token: 0x06000311 RID: 785 RVA: 0x0000DC0A File Offset: 0x0000BE0A
			public void ScheduleTimeInitialize(FixGameOverAppliancesAtNight componentSystem, ref FixGameOverAppliancesAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000312 RID: 786 RVA: 0x0000DC22 File Offset: 0x0000BE22
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000313 RID: 787 RVA: 0x0000DC2C File Offset: 0x0000BE2C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000203 RID: 515
			public EntityCommandBuffer ecb;

			// Token: 0x04000204 RID: 516
			private FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000205 RID: 517
			[NativeDisableUnsafePtrRestriction]
			private unsafe FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000206 RID: 518
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000207 RID: 519
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000E7 RID: 231
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000314 RID: 788 RVA: 0x0000DC4D File Offset: 0x0000BE4D
				public void ScheduleTimeInitialize(FixGameOverAppliancesAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_consumed.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_broken.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pb.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000315 RID: 789 RVA: 0x0000DC84 File Offset: 0x0000BE84
				public FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_consumed = this.forParameter_consumed.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_broken = this.forParameter_broken.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pb = this.forParameter_pb.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000208 RID: 520
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000209 RID: 521
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOverConsumed> forParameter_consumed;

				// Token: 0x0400020A RID: 522
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CIsBroken> forParameter_broken;

				// Token: 0x0400020B RID: 523
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CPermanentlyBroken> forParameter_pb;

				// Token: 0x020000E8 RID: 232
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400020C RID: 524
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400020D RID: 525
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOverConsumed>.Runtime runtime_consumed;

					// Token: 0x0400020E RID: 526
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CIsBroken>.Runtime runtime_broken;

					// Token: 0x0400020F RID: 527
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CPermanentlyBroken>.Runtime runtime_pb;
				}
			}

			// Token: 0x020000E9 RID: 233
			// (Invoke) Token: 0x06000317 RID: 791
			public unsafe delegate void RunWithoutJobSystem_00000239$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000EA RID: 234
			internal static class RunWithoutJobSystem_00000239$BurstDirectCall
			{
				// Token: 0x0600031A RID: 794 RVA: 0x0000DCF3 File Offset: 0x0000BEF3
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Pointer == 0)
					{
						FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.DeferredCompilation, methodof(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Pointer;
				}

				// Token: 0x0600031B RID: 795 RVA: 0x0000DD20 File Offset: 0x0000BF20
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600031C RID: 796 RVA: 0x0000DD38 File Offset: 0x0000BF38
				public unsafe static void Constructor()
				{
					FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600031D RID: 797 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x0600031E RID: 798 RVA: 0x0000DD49 File Offset: 0x0000BF49
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000239$BurstDirectCall()
				{
					FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.Constructor();
				}

				// Token: 0x0600031F RID: 799 RVA: 0x0000DD50 File Offset: 0x0000BF50
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000239$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FixGameOverAppliancesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000210 RID: 528
				private static IntPtr Pointer;

				// Token: 0x04000211 RID: 529
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
