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
	// Token: 0x0200003E RID: 62
	public class ManagePlayerCanPickUp : RestaurantSystem
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00005C0C File Offset: 0x00003E0C
		protected override void OnUpdate()
		{
			ManagePlayerCanPickUp.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ManagePlayerCanPickUp.<>c__DisplayClass0_0);
			CS$<>8__locals1.mode = InteractionMode.Items;
			if (base.HasSingleton<SIsDayTime>())
			{
				CS$<>8__locals1.mode = InteractionMode.Items;
			}
			if (base.HasSingleton<SIsNightTime>())
			{
				CS$<>8__locals1.mode = InteractionMode.Appliances;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005CFC File Offset: 0x00003EFC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManagePlayerCanPickUp.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005D4C File Offset: 0x00003F4C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CIsInteractor>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005DAF File Offset: 0x00003FAF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000A4$BurstDirectCall()
		{
			ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Initialize();
		}

		// Token: 0x04000087 RID: 135
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000088 RID: 136
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000040 RID: 64
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000AB RID: 171 RVA: 0x00005DBD File Offset: 0x00003FBD
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CIsInteractor interactor)
			{
				interactor.Mode = this.mode;
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00005DCB File Offset: 0x00003FCB
			public void ReadFromDisplayClass(ref ManagePlayerCanPickUp.<>c__DisplayClass0_0 displayClass)
			{
				this.mode = displayClass.mode;
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00005DD9 File Offset: 0x00003FD9
			public void WriteToDisplayClass(ref ManagePlayerCanPickUp.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.mode = this.mode;
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00005DE8 File Offset: 0x00003FE8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00005E2C File Offset: 0x0000402C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interactor.For(i));
				}
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00005E90 File Offset: 0x00004090
			public void ScheduleTimeInitialize(ManagePlayerCanPickUp componentSystem, ref ManagePlayerCanPickUp.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x00005EA8 File Offset: 0x000040A8
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00005EB4 File Offset: 0x000040B4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400008A RID: 138
			public InteractionMode mode;

			// Token: 0x0400008B RID: 139
			private ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400008C RID: 140
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400008D RID: 141
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400008E RID: 142
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000041 RID: 65
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000B3 RID: 179 RVA: 0x00005ED5 File Offset: 0x000040D5
				public void ScheduleTimeInitialize(ManagePlayerCanPickUp componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interactor.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060000B4 RID: 180 RVA: 0x00005EF4 File Offset: 0x000040F4
				public ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interactor = this.forParameter_interactor.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400008F RID: 143
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000090 RID: 144
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CIsInteractor> forParameter_interactor;

				// Token: 0x02000042 RID: 66
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000091 RID: 145
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000092 RID: 146
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CIsInteractor>.Runtime runtime_interactor;
				}
			}

			// Token: 0x02000043 RID: 67
			// (Invoke) Token: 0x060000B6 RID: 182
			public unsafe delegate void RunWithoutJobSystem_000000A4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000044 RID: 68
			internal static class RunWithoutJobSystem_000000A4$BurstDirectCall
			{
				// Token: 0x060000B9 RID: 185 RVA: 0x00005F39 File Offset: 0x00004139
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Pointer == 0)
					{
						ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.DeferredCompilation, methodof(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Pointer;
				}

				// Token: 0x060000BA RID: 186 RVA: 0x00005F68 File Offset: 0x00004168
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000BB RID: 187 RVA: 0x00005F80 File Offset: 0x00004180
				public unsafe static void Constructor()
				{
					ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000BC RID: 188 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060000BD RID: 189 RVA: 0x00005F91 File Offset: 0x00004191
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000A4$BurstDirectCall()
				{
					ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.Constructor();
				}

				// Token: 0x060000BE RID: 190 RVA: 0x00005F98 File Offset: 0x00004198
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000A4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ManagePlayerCanPickUp.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000093 RID: 147
				private static IntPtr Pointer;

				// Token: 0x04000094 RID: 148
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
