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
	// Token: 0x02000066 RID: 102
	[UpdateBefore(typeof(CycleStorageAppliance))]
	public class MaintainStorageAppliances : GenericSystemBase
	{
		// Token: 0x0600009F RID: 159 RVA: 0x000045F8 File Offset: 0x000027F8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004728 File Offset: 0x00002928
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MaintainStorageAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = MaintainStorageAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000047B4 File Offset: 0x000029B4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemStored>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004818 File Offset: 0x00002A18
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemStored>(),
				ComponentType.ReadOnly<CItemStorage>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000488B File Offset: 0x00002A8B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000AC$BurstDirectCall()
		{
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Initialize();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004892 File Offset: 0x00002A92
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_000000B3$BurstDirectCall()
		{
			MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Initialize();
		}

		// Token: 0x040000A2 RID: 162
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000A3 RID: 163
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040000A4 RID: 164
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040000A5 RID: 165
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000068 RID: 104
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000AA RID: 170 RVA: 0x000048C4 File Offset: 0x00002AC4
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, ref DynamicBuffer<CItemStored> stored_items)
			{
				for (int i = 0; i < stored_items.Length; i++)
				{
					if (!this._ComponentDataFromEntity_CStoredBy_0.HasComponent(stored_items[i]))
					{
						stored_items[i] = default(CItemStored);
					}
				}
			}

			// Token: 0x060000AB RID: 171 RVA: 0x0000490C File Offset: 0x00002B0C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004950 File Offset: 0x00002B50
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x060000AD RID: 173 RVA: 0x000049BC File Offset: 0x00002BBC
			public void ScheduleTimeInitialize(MaintainStorageAppliances componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CStoredBy_0 = componentSystem.GetComponentDataFromEntity<CStoredBy>(true);
			}

			// Token: 0x060000AE RID: 174 RVA: 0x000049DA File Offset: 0x00002BDA
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000AF RID: 175 RVA: 0x000049E4 File Offset: 0x00002BE4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000A8 RID: 168
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CStoredBy> _ComponentDataFromEntity_CStoredBy_0;

			// Token: 0x040000A9 RID: 169
			private MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000AA RID: 170
			[NativeDisableUnsafePtrRestriction]
			private unsafe MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000AB RID: 171
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000AC RID: 172
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000069 RID: 105
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000B0 RID: 176 RVA: 0x00004A05 File Offset: 0x00002C05
				public void ScheduleTimeInitialize(MaintainStorageAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060000B1 RID: 177 RVA: 0x00004A24 File Offset: 0x00002C24
				public MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000AD RID: 173
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000AE RID: 174
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

				// Token: 0x0200006A RID: 106
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000AF RID: 175
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000B0 RID: 176
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;
				}
			}

			// Token: 0x0200006B RID: 107
			// (Invoke) Token: 0x060000B3 RID: 179
			public unsafe delegate void RunWithoutJobSystem_000000AC$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200006C RID: 108
			internal static class RunWithoutJobSystem_000000AC$BurstDirectCall
			{
				// Token: 0x060000B6 RID: 182 RVA: 0x00004A69 File Offset: 0x00002C69
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Pointer == 0)
					{
						MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.DeferredCompilation, methodof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Pointer;
				}

				// Token: 0x060000B7 RID: 183 RVA: 0x00004A98 File Offset: 0x00002C98
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000B8 RID: 184 RVA: 0x00004AB0 File Offset: 0x00002CB0
				public unsafe static void Constructor()
				{
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000B9 RID: 185 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060000BA RID: 186 RVA: 0x00004AC1 File Offset: 0x00002CC1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000AC$BurstDirectCall()
				{
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.Constructor();
				}

				// Token: 0x060000BB RID: 187 RVA: 0x00004AC8 File Offset: 0x00002CC8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000AC$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000B1 RID: 177
				private static IntPtr Pointer;

				// Token: 0x040000B2 RID: 178
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200006D RID: 109
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060000BC RID: 188 RVA: 0x00004AFC File Offset: 0x00002CFC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CItemStored> stored_items, in CItemStorage storage)
			{
				if (!storage.IsStack)
				{
					return;
				}
				int num = 0;
				for (int i = stored_items.Length - 1; i >= 0; i--)
				{
					if (stored_items[i].StoredItem == default(Entity))
					{
						stored_items.RemoveAt(i);
					}
					else
					{
						num++;
					}
				}
				stored_items.ResizeUninitialized(num);
			}

			// Token: 0x060000BD RID: 189 RVA: 0x00004B58 File Offset: 0x00002D58
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000BE RID: 190 RVA: 0x00004B9C File Offset: 0x00002D9C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CItemStored> dynamicBuffer = runtimes.runtime_stored_items.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_storage.For(i));
				}
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00004C17 File Offset: 0x00002E17
			public void ScheduleTimeInitialize(MaintainStorageAppliances componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00004C28 File Offset: 0x00002E28
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x00004C34 File Offset: 0x00002E34
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000B3 RID: 179
			private MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000B4 RID: 180
			[NativeDisableUnsafePtrRestriction]
			private unsafe MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000B5 RID: 181
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000B6 RID: 182
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200006E RID: 110
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000C2 RID: 194 RVA: 0x00004C55 File Offset: 0x00002E55
				public void ScheduleTimeInitialize(MaintainStorageAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stored_items.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_storage.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000C3 RID: 195 RVA: 0x00004C80 File Offset: 0x00002E80
				public MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stored_items = this.forParameter_stored_items.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000B7 RID: 183
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000B8 RID: 184
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CItemStored> forParameter_stored_items;

				// Token: 0x040000B9 RID: 185
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

				// Token: 0x0200006F RID: 111
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000BA RID: 186
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000BB RID: 187
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CItemStored>.Runtime runtime_stored_items;

					// Token: 0x040000BC RID: 188
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;
				}
			}

			// Token: 0x02000070 RID: 112
			// (Invoke) Token: 0x060000C5 RID: 197
			public unsafe delegate void RunWithoutJobSystem_000000B3$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000071 RID: 113
			internal static class RunWithoutJobSystem_000000B3$BurstDirectCall
			{
				// Token: 0x060000C8 RID: 200 RVA: 0x00004CDA File Offset: 0x00002EDA
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Pointer == 0)
					{
						MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.DeferredCompilation, methodof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Pointer;
				}

				// Token: 0x060000C9 RID: 201 RVA: 0x00004D08 File Offset: 0x00002F08
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060000CA RID: 202 RVA: 0x00004D20 File Offset: 0x00002F20
				public unsafe static void Constructor()
				{
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060000CB RID: 203 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060000CC RID: 204 RVA: 0x00004D31 File Offset: 0x00002F31
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000B3$BurstDirectCall()
				{
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.Constructor();
				}

				// Token: 0x060000CD RID: 205 RVA: 0x00004D38 File Offset: 0x00002F38
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000000B3$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					MaintainStorageAppliances.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000BD RID: 189
				private static IntPtr Pointer;

				// Token: 0x040000BE RID: 190
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
