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
	// Token: 0x020001DF RID: 479
	public class RandomiseSpeedModifiers : GameSystemBase
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00014914 File Offset: 0x00012B14
		protected override void OnUpdate()
		{
			RandomiseSpeedModifiers.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RandomiseSpeedModifiers.<>c__DisplayClass0_0);
			CS$<>8__locals1.t = base.Time.TotalTime;
			ForEachLambdaJobDescription entities = base.Entities;
			RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000149D4 File Offset: 0x00012BD4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RandomiseSpeedModifiers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00014A24 File Offset: 0x00012C24
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceSpeedModifier>(),
				ComponentType.ReadOnly<CApplianceSpeedModifierRandomiser>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00014A97 File Offset: 0x00012C97
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000003BA$BurstDirectCall()
		{
			RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Initialize();
		}

		// Token: 0x04000442 RID: 1090
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000443 RID: 1091
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001E1 RID: 481
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060004C9 RID: 1225 RVA: 0x00014AB4 File Offset: 0x00012CB4
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceSpeedModifier mod, in CApplianceSpeedModifierRandomiser random)
			{
				if (math.floor(this.t / random.SwitchPeriod) % 2f == 0f)
				{
					mod.Speed = random.MaximumSpeed;
					mod.BadSpeed = random.MaximumSpeed;
					return;
				}
				mod.Speed = random.MinimumSpeed;
				mod.BadSpeed = random.MinimumSpeed;
			}

			// Token: 0x060004CA RID: 1226 RVA: 0x00014B11 File Offset: 0x00012D11
			public void ReadFromDisplayClass(ref RandomiseSpeedModifiers.<>c__DisplayClass0_0 displayClass)
			{
				this.t = displayClass.t;
			}

			// Token: 0x060004CB RID: 1227 RVA: 0x00014B1F File Offset: 0x00012D1F
			public void WriteToDisplayClass(ref RandomiseSpeedModifiers.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.t = this.t;
			}

			// Token: 0x060004CC RID: 1228 RVA: 0x00014B30 File Offset: 0x00012D30
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004CD RID: 1229 RVA: 0x00014B74 File Offset: 0x00012D74
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_mod.For(i), runtimes.runtime_random.For(i));
				}
			}

			// Token: 0x060004CE RID: 1230 RVA: 0x00014BE7 File Offset: 0x00012DE7
			public void ScheduleTimeInitialize(RandomiseSpeedModifiers componentSystem, ref RandomiseSpeedModifiers.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060004CF RID: 1231 RVA: 0x00014BFF File Offset: 0x00012DFF
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x00014C08 File Offset: 0x00012E08
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000445 RID: 1093
			public float t;

			// Token: 0x04000446 RID: 1094
			private RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000447 RID: 1095
			[NativeDisableUnsafePtrRestriction]
			private unsafe RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000448 RID: 1096
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000449 RID: 1097
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001E2 RID: 482
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004D1 RID: 1233 RVA: 0x00014C29 File Offset: 0x00012E29
				public void ScheduleTimeInitialize(RandomiseSpeedModifiers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_mod.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_random.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060004D2 RID: 1234 RVA: 0x00014C54 File Offset: 0x00012E54
				public RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_mod = this.forParameter_mod.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_random = this.forParameter_random.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400044A RID: 1098
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400044B RID: 1099
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifier> forParameter_mod;

				// Token: 0x0400044C RID: 1100
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifierRandomiser> forParameter_random;

				// Token: 0x020001E3 RID: 483
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400044D RID: 1101
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400044E RID: 1102
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifier>.Runtime runtime_mod;

					// Token: 0x0400044F RID: 1103
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifierRandomiser>.Runtime runtime_random;
				}
			}

			// Token: 0x020001E4 RID: 484
			// (Invoke) Token: 0x060004D4 RID: 1236
			public unsafe delegate void RunWithoutJobSystem_000003BA$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001E5 RID: 485
			internal static class RunWithoutJobSystem_000003BA$BurstDirectCall
			{
				// Token: 0x060004D7 RID: 1239 RVA: 0x00014CAE File Offset: 0x00012EAE
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Pointer == 0)
					{
						RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.DeferredCompilation, methodof(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Pointer;
				}

				// Token: 0x060004D8 RID: 1240 RVA: 0x00014CDC File Offset: 0x00012EDC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060004D9 RID: 1241 RVA: 0x00014CF4 File Offset: 0x00012EF4
				public unsafe static void Constructor()
				{
					RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060004DA RID: 1242 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060004DB RID: 1243 RVA: 0x00014D05 File Offset: 0x00012F05
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003BA$BurstDirectCall()
				{
					RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.Constructor();
				}

				// Token: 0x060004DC RID: 1244 RVA: 0x00014D0C File Offset: 0x00012F0C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003BA$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RandomiseSpeedModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000450 RID: 1104
				private static IntPtr Pointer;

				// Token: 0x04000451 RID: 1105
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
