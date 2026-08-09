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
	// Token: 0x02000523 RID: 1315
	public class CustomersOnFireLosePatience : GameSystemBase
	{
		// Token: 0x06000EF9 RID: 3833 RVA: 0x0003FB14 File Offset: 0x0003DD14
		protected override void OnUpdate()
		{
			CustomersOnFireLosePatience.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CustomersOnFireLosePatience.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0003FBE0 File Offset: 0x0003DDE0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CustomersOnFireLosePatience.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0003FC30 File Offset: 0x0003DE30
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTablePlace>(),
				ComponentType.ReadOnly<CTableSetParts>(),
				ComponentType.ReadOnly<COccupiedByGroup>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0003FCB3 File Offset: 0x0003DEB3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000BED$BurstDirectCall()
		{
			CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Initialize();
		}

		// Token: 0x04000E3C RID: 3644
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E3D RID: 3645
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000525 RID: 1317
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000F00 RID: 3840 RVA: 0x0003FCD0 File Offset: 0x0003DED0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CTablePlace> places, in DynamicBuffer<CTableSetParts> parts, in COccupiedByGroup group)
			{
				if (!this._ComponentDataFromEntity_CPatience_0.HasComponent(group))
				{
					return;
				}
				if (this._ComponentDataFromEntity_CGroupGoingToTable_1.HasComponent(group))
				{
					return;
				}
				CPatience cpatience = this._ComponentDataFromEntity_CPatience_0[group];
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CTablePlace> dynamicBuffer = places;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = places;
					CTablePlace ctablePlace = dynamicBuffer[num];
					if (this._ComponentDataFromEntity_CIsOnFire_2.HasComponent(ctablePlace.Chair))
					{
						cpatience.RemainingTime -= this.dt * 0.25f;
					}
					num++;
				}
				int num3 = 0;
				for (;;)
				{
					int num4 = num3;
					DynamicBuffer<CTableSetParts> dynamicBuffer2 = parts;
					if (num4 >= dynamicBuffer2.Length)
					{
						break;
					}
					dynamicBuffer2 = parts;
					CTableSetParts ctableSetParts = dynamicBuffer2[num3];
					if (this._ComponentDataFromEntity_CIsOnFire_2.HasComponent(ctableSetParts))
					{
						cpatience.RemainingTime -= this.dt * 0.25f;
					}
					num3++;
				}
				this._ComponentDataFromEntity_CPatience_0[group] = cpatience;
			}

			// Token: 0x06000F01 RID: 3841 RVA: 0x0003FDF6 File Offset: 0x0003DFF6
			public void ReadFromDisplayClass(ref CustomersOnFireLosePatience.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
			}

			// Token: 0x06000F02 RID: 3842 RVA: 0x0003FE04 File Offset: 0x0003E004
			public void WriteToDisplayClass(ref CustomersOnFireLosePatience.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
			}

			// Token: 0x06000F03 RID: 3843 RVA: 0x0003FE14 File Offset: 0x0003E014
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000F04 RID: 3844 RVA: 0x0003FE58 File Offset: 0x0003E058
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CTablePlace> dynamicBuffer = runtimes.runtime_places.For(i);
					DynamicBuffer<CTableSetParts> dynamicBuffer2 = runtimes.runtime_parts.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in dynamicBuffer2, runtimes.runtime_group.For(i));
				}
			}

			// Token: 0x06000F05 RID: 3845 RVA: 0x0003FEEA File Offset: 0x0003E0EA
			public void ScheduleTimeInitialize(CustomersOnFireLosePatience componentSystem, ref CustomersOnFireLosePatience.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPatience_0 = componentSystem.GetComponentDataFromEntity<CPatience>(false);
				this._ComponentDataFromEntity_CGroupGoingToTable_1 = componentSystem.GetComponentDataFromEntity<CGroupGoingToTable>(true);
				this._ComponentDataFromEntity_CIsOnFire_2 = componentSystem.GetComponentDataFromEntity<CIsOnFire>(true);
			}

			// Token: 0x06000F06 RID: 3846 RVA: 0x0003FF29 File Offset: 0x0003E129
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000F07 RID: 3847 RVA: 0x0003FF34 File Offset: 0x0003E134
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E40 RID: 3648
			public float dt;

			// Token: 0x04000E41 RID: 3649
			[NoAlias]
			private ComponentDataFromEntity<CPatience> _ComponentDataFromEntity_CPatience_0;

			// Token: 0x04000E42 RID: 3650
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupGoingToTable> _ComponentDataFromEntity_CGroupGoingToTable_1;

			// Token: 0x04000E43 RID: 3651
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsOnFire> _ComponentDataFromEntity_CIsOnFire_2;

			// Token: 0x04000E44 RID: 3652
			private CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E45 RID: 3653
			[NativeDisableUnsafePtrRestriction]
			private unsafe CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E46 RID: 3654
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E47 RID: 3655
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000526 RID: 1318
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F08 RID: 3848 RVA: 0x0003FF55 File Offset: 0x0003E155
				public void ScheduleTimeInitialize(CustomersOnFireLosePatience componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_places.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_parts.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F09 RID: 3849 RVA: 0x0003FF8C File Offset: 0x0003E18C
				public CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_places = this.forParameter_places.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_parts = this.forParameter_parts.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E48 RID: 3656
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E49 RID: 3657
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTablePlace> forParameter_places;

				// Token: 0x04000E4A RID: 3658
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTableSetParts> forParameter_parts;

				// Token: 0x04000E4B RID: 3659
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<COccupiedByGroup> forParameter_group;

				// Token: 0x02000527 RID: 1319
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E4C RID: 3660
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E4D RID: 3661
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CTablePlace>.Runtime runtime_places;

					// Token: 0x04000E4E RID: 3662
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CTableSetParts>.Runtime runtime_parts;

					// Token: 0x04000E4F RID: 3663
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<COccupiedByGroup>.Runtime runtime_group;
				}
			}

			// Token: 0x02000528 RID: 1320
			// (Invoke) Token: 0x06000F0B RID: 3851
			public unsafe delegate void RunWithoutJobSystem_00000BED$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000529 RID: 1321
			internal static class RunWithoutJobSystem_00000BED$BurstDirectCall
			{
				// Token: 0x06000F0E RID: 3854 RVA: 0x0003FFFB File Offset: 0x0003E1FB
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Pointer == 0)
					{
						CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.DeferredCompilation, methodof(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Pointer;
				}

				// Token: 0x06000F0F RID: 3855 RVA: 0x00040028 File Offset: 0x0003E228
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000F10 RID: 3856 RVA: 0x00040040 File Offset: 0x0003E240
				public unsafe static void Constructor()
				{
					CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000F11 RID: 3857 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000F12 RID: 3858 RVA: 0x00040051 File Offset: 0x0003E251
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000BED$BurstDirectCall()
				{
					CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.Constructor();
				}

				// Token: 0x06000F13 RID: 3859 RVA: 0x00040058 File Offset: 0x0003E258
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BED$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CustomersOnFireLosePatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E50 RID: 3664
				private static IntPtr Pointer;

				// Token: 0x04000E51 RID: 3665
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
