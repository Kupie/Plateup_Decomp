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
	// Token: 0x020004DB RID: 1243
	public class UpdateDrinkRequest : GameSystemBase
	{
		// Token: 0x06000E0A RID: 3594 RVA: 0x0002D448 File Offset: 0x0002B648
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CWantsDrink) }));
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003C830 File Offset: 0x0003AA30
		protected override void OnUpdate()
		{
			UpdateDrinkRequest.<>c__DisplayClass1_0 CS$<>8__locals1 = default(UpdateDrinkRequest.<>c__DisplayClass1_0);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateDrinkRequest.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003C940 File Offset: 0x0003AB40
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CWantsDrink>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0003C9B3 File Offset: 0x0003ABB3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000B47$BurstDirectCall()
		{
			UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Initialize();
		}

		// Token: 0x04000D75 RID: 3445
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D76 RID: 3446
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004DD RID: 1245
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000E12 RID: 3602 RVA: 0x0003C9D0 File Offset: 0x0003ABD0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CWantsDrink drink, in DynamicBuffer<CGroupMember> group)
			{
				if (drink.TimeToNextDrink > 0f)
				{
					float timeToNextDrink = drink.TimeToNextDrink;
					float num = this.dt;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					drink.TimeToNextDrink = timeToNextDrink - num * (float)dynamicBuffer.Length;
				}
			}

			// Token: 0x06000E13 RID: 3603 RVA: 0x0003CA0A File Offset: 0x0003AC0A
			public void ReadFromDisplayClass(ref UpdateDrinkRequest.<>c__DisplayClass1_0 displayClass)
			{
				this.dt = displayClass.dt;
			}

			// Token: 0x06000E14 RID: 3604 RVA: 0x0003CA18 File Offset: 0x0003AC18
			public void WriteToDisplayClass(ref UpdateDrinkRequest.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.dt = this.dt;
			}

			// Token: 0x06000E15 RID: 3605 RVA: 0x0003CA28 File Offset: 0x0003AC28
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000E16 RID: 3606 RVA: 0x0003CA6C File Offset: 0x0003AC6C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CWantsDrink ptr = ref runtimes.runtime_drink.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in dynamicBuffer);
				}
			}

			// Token: 0x06000E17 RID: 3607 RVA: 0x0003CAE7 File Offset: 0x0003ACE7
			public void ScheduleTimeInitialize(UpdateDrinkRequest componentSystem, ref UpdateDrinkRequest.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000E18 RID: 3608 RVA: 0x0003CAFF File Offset: 0x0003ACFF
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000E19 RID: 3609 RVA: 0x0003CB08 File Offset: 0x0003AD08
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D78 RID: 3448
			public float dt;

			// Token: 0x04000D79 RID: 3449
			private UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D7A RID: 3450
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D7B RID: 3451
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000D7C RID: 3452
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004DE RID: 1246
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000E1A RID: 3610 RVA: 0x0003CB29 File Offset: 0x0003AD29
				public void ScheduleTimeInitialize(UpdateDrinkRequest componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_drink.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000E1B RID: 3611 RVA: 0x0003CB54 File Offset: 0x0003AD54
				public UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_drink = this.forParameter_drink.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D7D RID: 3453
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D7E RID: 3454
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CWantsDrink> forParameter_drink;

				// Token: 0x04000D7F RID: 3455
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x020004DF RID: 1247
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000D80 RID: 3456
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D81 RID: 3457
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CWantsDrink>.Runtime runtime_drink;

					// Token: 0x04000D82 RID: 3458
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}

			// Token: 0x020004E0 RID: 1248
			// (Invoke) Token: 0x06000E1D RID: 3613
			public unsafe delegate void RunWithoutJobSystem_00000B47$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004E1 RID: 1249
			internal static class RunWithoutJobSystem_00000B47$BurstDirectCall
			{
				// Token: 0x06000E20 RID: 3616 RVA: 0x0003CBAE File Offset: 0x0003ADAE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Pointer == 0)
					{
						UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.DeferredCompilation, methodof(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Pointer;
				}

				// Token: 0x06000E21 RID: 3617 RVA: 0x0003CBDC File Offset: 0x0003ADDC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000E22 RID: 3618 RVA: 0x0003CBF4 File Offset: 0x0003ADF4
				public unsafe static void Constructor()
				{
					UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000E23 RID: 3619 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000E24 RID: 3620 RVA: 0x0003CC05 File Offset: 0x0003AE05
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000B47$BurstDirectCall()
				{
					UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.Constructor();
				}

				// Token: 0x06000E25 RID: 3621 RVA: 0x0003CC0C File Offset: 0x0003AE0C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000B47$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateDrinkRequest.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000D83 RID: 3459
				private static IntPtr Pointer;

				// Token: 0x04000D84 RID: 3460
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
