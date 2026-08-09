using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000204 RID: 516
	public class KeepOutsideEntitiesInView : GameSystemBase
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0001692C File Offset: 0x00014B2C
		protected override void OnUpdate()
		{
			KeepOutsideEntitiesInView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(KeepOutsideEntitiesInView.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.view_locked = base.HasSingleton<KeepOutsideEntitiesInView.SLockView>();
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.bounds = base.Bounds;
			CS$<>8__locals1.bounds.Expand(new Vector3(1f, 3f, 1f));
			ForEachLambdaJobDescription entities = base.Entities;
			KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00016A40 File Offset: 0x00014C40
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = KeepOutsideEntitiesInView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00016A90 File Offset: 0x00014C90
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CMaintainWhenOutOfBounds>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00016B03 File Offset: 0x00014D03
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000042A$BurstDirectCall()
		{
			KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Initialize();
		}

		// Token: 0x0400049B RID: 1179
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400049C RID: 1180
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000205 RID: 517
		public struct SLockView : IComponentData
		{
		}

		// Token: 0x02000207 RID: 519
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000569 RID: 1385 RVA: 0x00016B20 File Offset: 0x00014D20
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CMaintainWhenOutOfBounds maintain, in CPosition position)
			{
				bool flag = this.bounds.Contains(position);
				bool flag2 = position.Position.y > -100f;
				bool flag3 = !this.view_locked && !flag && flag2;
				if (this._ComponentDataFromEntity_CMaintainInView_0.HasComponent(e))
				{
					if (!flag3)
					{
						this.ecb.RemoveComponent<CMaintainInView>(e);
						return;
					}
				}
				else if (flag3)
				{
					this.ecb.AddComponent<CMaintainInView>(e, new CMaintainInView
					{
						Radius = maintain.Radius
					});
				}
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x00016BAD File Offset: 0x00014DAD
			public void ReadFromDisplayClass(ref KeepOutsideEntitiesInView.<>c__DisplayClass1_0 displayClass)
			{
				this.bounds = displayClass.bounds;
				this.view_locked = displayClass.view_locked;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600056B RID: 1387 RVA: 0x00016BD3 File Offset: 0x00014DD3
			public void WriteToDisplayClass(ref KeepOutsideEntitiesInView.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.bounds = this.bounds;
				displayClass.view_locked = this.view_locked;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600056C RID: 1388 RVA: 0x00016BFC File Offset: 0x00014DFC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x00016C40 File Offset: 0x00014E40
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_maintain.For(i), runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x0600056E RID: 1390 RVA: 0x00016CB3 File Offset: 0x00014EB3
			public void ScheduleTimeInitialize(KeepOutsideEntitiesInView componentSystem, ref KeepOutsideEntitiesInView.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CMaintainInView_0 = componentSystem.GetComponentDataFromEntity<CMaintainInView>(true);
			}

			// Token: 0x0600056F RID: 1391 RVA: 0x00016CD8 File Offset: 0x00014ED8
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000570 RID: 1392 RVA: 0x00016CE4 File Offset: 0x00014EE4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004A1 RID: 1185
			public Bounds bounds;

			// Token: 0x040004A2 RID: 1186
			public bool view_locked;

			// Token: 0x040004A3 RID: 1187
			public EntityCommandBuffer ecb;

			// Token: 0x040004A4 RID: 1188
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CMaintainInView> _ComponentDataFromEntity_CMaintainInView_0;

			// Token: 0x040004A5 RID: 1189
			private KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004A6 RID: 1190
			[NativeDisableUnsafePtrRestriction]
			private unsafe KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004A7 RID: 1191
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004A8 RID: 1192
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000208 RID: 520
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000571 RID: 1393 RVA: 0x00016D05 File Offset: 0x00014F05
				public void ScheduleTimeInitialize(KeepOutsideEntitiesInView componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_maintain.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000572 RID: 1394 RVA: 0x00016D30 File Offset: 0x00014F30
				public KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_maintain = this.forParameter_maintain.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004A9 RID: 1193
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004AA RID: 1194
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMaintainWhenOutOfBounds> forParameter_maintain;

				// Token: 0x040004AB RID: 1195
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x02000209 RID: 521
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004AC RID: 1196
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004AD RID: 1197
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CMaintainWhenOutOfBounds>.Runtime runtime_maintain;

					// Token: 0x040004AE RID: 1198
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}

			// Token: 0x0200020A RID: 522
			// (Invoke) Token: 0x06000574 RID: 1396
			public unsafe delegate void RunWithoutJobSystem_0000042A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200020B RID: 523
			internal static class RunWithoutJobSystem_0000042A$BurstDirectCall
			{
				// Token: 0x06000577 RID: 1399 RVA: 0x00016D8A File Offset: 0x00014F8A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Pointer == 0)
					{
						KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.DeferredCompilation, methodof(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Pointer;
				}

				// Token: 0x06000578 RID: 1400 RVA: 0x00016DB8 File Offset: 0x00014FB8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000579 RID: 1401 RVA: 0x00016DD0 File Offset: 0x00014FD0
				public unsafe static void Constructor()
				{
					KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600057A RID: 1402 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600057B RID: 1403 RVA: 0x00016DE1 File Offset: 0x00014FE1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000042A$BurstDirectCall()
				{
					KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.Constructor();
				}

				// Token: 0x0600057C RID: 1404 RVA: 0x00016DE8 File Offset: 0x00014FE8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000042A$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					KeepOutsideEntitiesInView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004AF RID: 1199
				private static IntPtr Pointer;

				// Token: 0x040004B0 RID: 1200
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
