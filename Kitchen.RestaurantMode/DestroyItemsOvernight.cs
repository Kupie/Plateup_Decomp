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
	// Token: 0x0200004C RID: 76
	[UpdateInGroup(typeof(DestructionGroup))]
	public class DestroyItemsOvernight : NightSystem
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00006840 File Offset: 0x00004A40
		protected override void OnUpdate()
		{
			DestroyItemsOvernight.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyItemsOvernight.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2 <>c__DisplayClass_OnUpdate_LambdaJob3 = default(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2);
			<>c__DisplayClass_OnUpdate_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>OnUpdate_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2>(ref <>c__DisplayClass_OnUpdate_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities4 = base.Entities;
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3 <>c__DisplayClass_OnUpdate_LambdaJob4 = default(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3);
			<>c__DisplayClass_OnUpdate_LambdaJob4.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery4 = this.<>OnUpdate_LambdaJob3_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate4 = (JobsUtility.JobCompilerEnabled ? DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst : DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob3_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3>(ref <>c__DisplayClass_OnUpdate_LambdaJob4, entityQuery4, jobChunkRunWithoutJobSystemDelegate4);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob3_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob4.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006B04 File Offset: 0x00004D04
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyItemsOvernight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = DestroyItemsOvernight.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this.<>OnUpdate_LambdaJob2_entityQuery = DestroyItemsOvernight.<>GetEntityQuery_ForOnUpdate_LambdaJob2_From(this);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob2");
			this.<>OnUpdate_LambdaJob3_entityQuery = DestroyItemsOvernight.<>GetEntityQuery_ForOnUpdate_LambdaJob3_From(this);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem);
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob3_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob3");
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006C08 File Offset: 0x00004E08
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemHolder>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreservesContentsOvernight>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006C90 File Offset: 0x00004E90
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemStored>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CPreservesContentsOvernight>(),
				ComponentType.ReadWrite<CPreservedOvernight>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006D28 File Offset: 0x00004F28
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPreservedOvernight>(),
				ComponentType.ReadOnly<CItemStorage>(),
				ComponentType.ReadWrite<CHeldBy>(),
				ComponentType.ReadWrite<CItemStored>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00006DBC File Offset: 0x00004FBC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob3_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPreservedOvernight>(),
				ComponentType.ReadWrite<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006E2F File Offset: 0x0000502F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000D5$BurstDirectCall()
		{
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Initialize();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006E36 File Offset: 0x00005036
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_000000DE$BurstDirectCall()
		{
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Initialize();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006E3D File Offset: 0x0000503D
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob2_RunWithoutJobSystem_000000E7$BurstDirectCall()
		{
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Initialize();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006E44 File Offset: 0x00005044
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob3_RunWithoutJobSystem_000000F0$BurstDirectCall()
		{
			DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Initialize();
		}

		// Token: 0x040000A3 RID: 163
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000A4 RID: 164
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040000A5 RID: 165
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040000A6 RID: 166
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x040000A7 RID: 167
		private EntityQuery <>OnUpdate_LambdaJob2_entityQuery;

		// Token: 0x040000A8 RID: 168
		private ProfilerMarker <>OnUpdate_LambdaJob2_profilerMarker;

		// Token: 0x040000A9 RID: 169
		private EntityQuery <>OnUpdate_LambdaJob3_entityQuery;

		// Token: 0x040000AA RID: 170
		private ProfilerMarker <>OnUpdate_LambdaJob3_profilerMarker;

		// Token: 0x0200004E RID: 78
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000EB RID: 235 RVA: 0x00006E88 File Offset: 0x00005088
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemHolder holder)
			{
				if (holder.HeldItem != default(Entity) && !this._ComponentDataFromEntity_CAppliance_0.HasComponent(holder.HeldItem) && !this._ComponentDataFromEntity_CCreateAppliance_1.HasComponent(holder.HeldItem) && !this._ComponentDataFromEntity_CPreservedOvernight_2.HasComponent(holder.HeldItem))
				{
					this.ecb.DestroyEntity(holder.HeldItem);
					holder.HeldItem = default(Entity);
				}
			}

			// Token: 0x060000EC RID: 236 RVA: 0x00006F04 File Offset: 0x00005104
			public void ReadFromDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000ED RID: 237 RVA: 0x00006F12 File Offset: 0x00005112
			public void WriteToDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00006F20 File Offset: 0x00005120
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00006F64 File Offset: 0x00005164
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x00006FC8 File Offset: 0x000051C8
			public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem, ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAppliance_0 = componentSystem.GetComponentDataFromEntity<CAppliance>(true);
				this._ComponentDataFromEntity_CCreateAppliance_1 = componentSystem.GetComponentDataFromEntity<CCreateAppliance>(true);
				this._ComponentDataFromEntity_CPreservedOvernight_2 = componentSystem.GetComponentDataFromEntity<CPreservedOvernight>(true);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00007007 File Offset: 0x00005207
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x00007010 File Offset: 0x00005210
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000AD RID: 173
			public EntityCommandBuffer ecb;

			// Token: 0x040000AE RID: 174
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAppliance> _ComponentDataFromEntity_CAppliance_0;

			// Token: 0x040000AF RID: 175
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CCreateAppliance> _ComponentDataFromEntity_CCreateAppliance_1;

			// Token: 0x040000B0 RID: 176
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPreservedOvernight> _ComponentDataFromEntity_CPreservedOvernight_2;

			// Token: 0x040000B1 RID: 177
			private DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000B2 RID: 178
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000B3 RID: 179
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000B4 RID: 180
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200004F RID: 79
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000F3 RID: 243 RVA: 0x00007031 File Offset: 0x00005231
				public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060000F4 RID: 244 RVA: 0x00007050 File Offset: 0x00005250
				public DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000B5 RID: 181
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000B6 RID: 182
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x02000050 RID: 80
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000B7 RID: 183
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000B8 RID: 184
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}

			// Token: 0x02000051 RID: 81
			// (Invoke) Token: 0x060000F6 RID: 246
			public unsafe delegate void RunWithoutJobSystem_000000D5$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000052 RID: 82
			internal static class RunWithoutJobSystem_000000D5$BurstDirectCall
			{
				// Token: 0x060000F9 RID: 249 RVA: 0x00007095 File Offset: 0x00005295
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Pointer == 0)
					{
						DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.DeferredCompilation, methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Pointer;
				}

				// Token: 0x060000FA RID: 250 RVA: 0x000070C4 File Offset: 0x000052C4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000FB RID: 251 RVA: 0x000070DC File Offset: 0x000052DC
				public unsafe static void Constructor()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000FC RID: 252 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060000FD RID: 253 RVA: 0x000070ED File Offset: 0x000052ED
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000D5$BurstDirectCall()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.Constructor();
				}

				// Token: 0x060000FE RID: 254 RVA: 0x000070F4 File Offset: 0x000052F4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D5$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000B9 RID: 185
				private static IntPtr Pointer;

				// Token: 0x040000BA RID: 186
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000053 RID: 83
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060000FF RID: 255 RVA: 0x00007128 File Offset: 0x00005328
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CItemStored> stored)
			{
				for (int i = 0; i < stored.Length; i++)
				{
					Entity storedItem = stored[i].StoredItem;
					if (storedItem != default(Entity) && !this._ComponentDataFromEntity_CAppliance_0.HasComponent(storedItem) && !this._ComponentDataFromEntity_CCreateAppliance_1.HasComponent(storedItem) && !this._ComponentDataFromEntity_CPreservedOvernight_2.HasComponent(storedItem))
					{
						this.ecb.DestroyEntity(storedItem);
						stored[i] = default(CItemStored);
					}
				}
			}

			// Token: 0x06000100 RID: 256 RVA: 0x000071AD File Offset: 0x000053AD
			public void ReadFromDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000101 RID: 257 RVA: 0x000071BB File Offset: 0x000053BB
			public void WriteToDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000102 RID: 258 RVA: 0x000071CC File Offset: 0x000053CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000103 RID: 259 RVA: 0x00007210 File Offset: 0x00005410
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x06000104 RID: 260 RVA: 0x0000727C File Offset: 0x0000547C
			public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem, ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CAppliance_0 = componentSystem.GetComponentDataFromEntity<CAppliance>(true);
				this._ComponentDataFromEntity_CCreateAppliance_1 = componentSystem.GetComponentDataFromEntity<CCreateAppliance>(true);
				this._ComponentDataFromEntity_CPreservedOvernight_2 = componentSystem.GetComponentDataFromEntity<CPreservedOvernight>(true);
			}

			// Token: 0x06000105 RID: 261 RVA: 0x000072BB File Offset: 0x000054BB
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000106 RID: 262 RVA: 0x000072C4 File Offset: 0x000054C4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000BB RID: 187
			public EntityCommandBuffer ecb;

			// Token: 0x040000BC RID: 188
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CAppliance> _ComponentDataFromEntity_CAppliance_0;

			// Token: 0x040000BD RID: 189
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CCreateAppliance> _ComponentDataFromEntity_CCreateAppliance_1;

			// Token: 0x040000BE RID: 190
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPreservedOvernight> _ComponentDataFromEntity_CPreservedOvernight_2;

			// Token: 0x040000BF RID: 191
			private DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000C0 RID: 192
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000C1 RID: 193
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000C2 RID: 194
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000054 RID: 84
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000107 RID: 263 RVA: 0x000072E5 File Offset: 0x000054E5
				public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stored.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000108 RID: 264 RVA: 0x00007304 File Offset: 0x00005504
				public DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stored = this.forParameter_stored.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000C3 RID: 195
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000C4 RID: 196
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored;

				// Token: 0x02000055 RID: 85
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000C5 RID: 197
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000C6 RID: 198
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored;
				}
			}

			// Token: 0x02000056 RID: 86
			// (Invoke) Token: 0x0600010A RID: 266
			public unsafe delegate void RunWithoutJobSystem_000000DE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000057 RID: 87
			internal static class RunWithoutJobSystem_000000DE$BurstDirectCall
			{
				// Token: 0x0600010D RID: 269 RVA: 0x00007349 File Offset: 0x00005549
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Pointer == 0)
					{
						DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.DeferredCompilation, methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Pointer;
				}

				// Token: 0x0600010E RID: 270 RVA: 0x00007378 File Offset: 0x00005578
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600010F RID: 271 RVA: 0x00007390 File Offset: 0x00005590
				public unsafe static void Constructor()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000110 RID: 272 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000111 RID: 273 RVA: 0x000073A1 File Offset: 0x000055A1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000DE$BurstDirectCall()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000112 RID: 274 RVA: 0x000073A8 File Offset: 0x000055A8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000DE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000C7 RID: 199
				private static IntPtr Pointer;

				// Token: 0x040000C8 RID: 200
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000058 RID: 88
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob2 : IJobChunk
		{
			// Token: 0x06000113 RID: 275 RVA: 0x000073DC File Offset: 0x000055DC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CHeldBy held_by, ref DynamicBuffer<CItemStored> stored_items)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(held_by.Holder))
				{
					return;
				}
				for (int i = 0; i < stored_items.Length; i++)
				{
					this.ecb.DestroyEntity(stored_items[i].StoredItem);
				}
				stored_items.ResizeUninitialized(0);
			}

			// Token: 0x06000114 RID: 276 RVA: 0x0000742D File Offset: 0x0000562D
			public void ReadFromDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000115 RID: 277 RVA: 0x0000743B File Offset: 0x0000563B
			public void WriteToDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000116 RID: 278 RVA: 0x0000744C File Offset: 0x0000564C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000117 RID: 279 RVA: 0x00007490 File Offset: 0x00005690
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CHeldBy ptr = ref runtimes.runtime_held_by.For(i);
					DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
					this.OriginalLambdaBody(entity, ref ptr, ref dynamicBuffer);
				}
			}

			// Token: 0x06000118 RID: 280 RVA: 0x0000750B File Offset: 0x0000570B
			public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem, ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x06000119 RID: 281 RVA: 0x00007530 File Offset: 0x00005730
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600011A RID: 282 RVA: 0x0000753C File Offset: 0x0000573C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2 ptr = ref UnsafeUtility.AsRef<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000C9 RID: 201
			public EntityCommandBuffer ecb;

			// Token: 0x040000CA RID: 202
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040000CB RID: 203
			private DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000CC RID: 204
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000CD RID: 205
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000CE RID: 206
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000059 RID: 89
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600011B RID: 283 RVA: 0x0000755D File Offset: 0x0000575D
				public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600011C RID: 284 RVA: 0x00007588 File Offset: 0x00005788
				public DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000CF RID: 207
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000D0 RID: 208
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x040000D1 RID: 209
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

				// Token: 0x0200005A RID: 90
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000D2 RID: 210
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000D3 RID: 211
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;

					// Token: 0x040000D4 RID: 212
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;
				}
			}

			// Token: 0x0200005B RID: 91
			// (Invoke) Token: 0x0600011E RID: 286
			public unsafe delegate void RunWithoutJobSystem_000000E7$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200005C RID: 92
			internal static class RunWithoutJobSystem_000000E7$BurstDirectCall
			{
				// Token: 0x06000121 RID: 289 RVA: 0x000075E2 File Offset: 0x000057E2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Pointer == 0)
					{
						DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.DeferredCompilation, methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Pointer;
				}

				// Token: 0x06000122 RID: 290 RVA: 0x00007610 File Offset: 0x00005810
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000123 RID: 291 RVA: 0x00007628 File Offset: 0x00005828
				public unsafe static void Constructor()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000124 RID: 292 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000125 RID: 293 RVA: 0x00007639 File Offset: 0x00005839
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000E7$BurstDirectCall()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.Constructor();
				}

				// Token: 0x06000126 RID: 294 RVA: 0x00007640 File Offset: 0x00005840
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000000E7$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000D5 RID: 213
				private static IntPtr Pointer;

				// Token: 0x040000D6 RID: 214
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200005D RID: 93
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob3 : IJobChunk
		{
			// Token: 0x06000127 RID: 295 RVA: 0x00007673 File Offset: 0x00005873
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CHeldBy held_by)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(held_by.Holder))
				{
					return;
				}
				held_by.Holder = default(Entity);
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x06000128 RID: 296 RVA: 0x000076A2 File Offset: 0x000058A2
			public void ReadFromDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000129 RID: 297 RVA: 0x000076B0 File Offset: 0x000058B0
			public void WriteToDisplayClass(ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600012A RID: 298 RVA: 0x000076C0 File Offset: 0x000058C0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600012B RID: 299 RVA: 0x00007704 File Offset: 0x00005904
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_held_by.For(i));
				}
			}

			// Token: 0x0600012C RID: 300 RVA: 0x00007768 File Offset: 0x00005968
			public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem, ref DestroyItemsOvernight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x0600012D RID: 301 RVA: 0x0000778D File Offset: 0x0000598D
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600012E RID: 302 RVA: 0x00007798 File Offset: 0x00005998
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3 ptr = ref UnsafeUtility.AsRef<DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000D7 RID: 215
			public EntityCommandBuffer ecb;

			// Token: 0x040000D8 RID: 216
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040000D9 RID: 217
			private DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000DA RID: 218
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000DB RID: 219
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000DC RID: 220
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200005E RID: 94
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600012F RID: 303 RVA: 0x000077B9 File Offset: 0x000059B9
				public void ScheduleTimeInitialize(DestroyItemsOvernight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000130 RID: 304 RVA: 0x000077D8 File Offset: 0x000059D8
				public DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000DD RID: 221
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000DE RID: 222
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x0200005F RID: 95
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000DF RID: 223
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000E0 RID: 224
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;
				}
			}

			// Token: 0x02000060 RID: 96
			// (Invoke) Token: 0x06000132 RID: 306
			public unsafe delegate void RunWithoutJobSystem_000000F0$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000061 RID: 97
			internal static class RunWithoutJobSystem_000000F0$BurstDirectCall
			{
				// Token: 0x06000135 RID: 309 RVA: 0x0000781D File Offset: 0x00005A1D
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Pointer == 0)
					{
						DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.DeferredCompilation, methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Pointer;
				}

				// Token: 0x06000136 RID: 310 RVA: 0x0000784C File Offset: 0x00005A4C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000137 RID: 311 RVA: 0x00007864 File Offset: 0x00005A64
				public unsafe static void Constructor()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000138 RID: 312 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000139 RID: 313 RVA: 0x00007875 File Offset: 0x00005A75
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000F0$BurstDirectCall()
				{
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.Constructor();
				}

				// Token: 0x0600013A RID: 314 RVA: 0x0000787C File Offset: 0x00005A7C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_000000F0$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyItemsOvernight.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000E1 RID: 225
				private static IntPtr Pointer;

				// Token: 0x040000E2 RID: 226
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
