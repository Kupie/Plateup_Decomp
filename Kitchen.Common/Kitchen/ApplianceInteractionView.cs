using System;
using System.Runtime.CompilerServices;
using MessagePack;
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
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class ApplianceInteractionView : UpdatableObjectView<ApplianceInteractionView.ViewData>
	{
		// Token: 0x06000104 RID: 260 RVA: 0x000055DB File Offset: 0x000037DB
		private void Start()
		{
			this.IsShowWhenInactiveNotNull = this.ShowWhenInactive != null;
			this.IsShowWhenActedNotNull = this.ShowWhenActed != null;
			this.IsShowWhenGrabbedNotNull = this.ShowWhenGrabbed != null;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005613 File Offset: 0x00003813
		protected override void UpdateData(ApplianceInteractionView.ViewData view_data)
		{
			this.Data = view_data;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000561C File Offset: 0x0000381C
		private void Update()
		{
			if (this.Data.IsBeingGrabbed)
			{
				this.GrabbedLinger = this.Linger;
			}
			if (this.Data.IsBeingActedOn)
			{
				this.ActedLinger = this.Linger;
			}
			float deltaTime = base.DeltaTime;
			if (this.IsShowWhenGrabbedNotNull)
			{
				this.ShowWhenGrabbed.SetActive(this.GrabbedLinger >= 0f);
			}
			if (this.IsShowWhenActedNotNull)
			{
				this.ShowWhenActed.SetActive(this.ActedLinger >= 0f);
			}
			if (this.IsShowWhenInactiveNotNull)
			{
				this.ShowWhenInactive.SetActive(this.GrabbedLinger < 0f && this.ActedLinger < 0f);
			}
			this.GrabbedLinger -= deltaTime;
			this.ActedLinger -= deltaTime;
		}

		// Token: 0x040000E0 RID: 224
		[SerializeField]
		[Header("Configuration")]
		private float Linger;

		// Token: 0x040000E1 RID: 225
		[Header("References")]
		[SerializeField]
		private GameObject ShowWhenGrabbed;

		// Token: 0x040000E2 RID: 226
		[SerializeField]
		private GameObject ShowWhenActed;

		// Token: 0x040000E3 RID: 227
		[SerializeField]
		private GameObject ShowWhenInactive;

		// Token: 0x040000E4 RID: 228
		[Header("State")]
		private ApplianceInteractionView.ViewData Data;

		// Token: 0x040000E5 RID: 229
		private float GrabbedLinger;

		// Token: 0x040000E6 RID: 230
		private float ActedLinger;

		// Token: 0x040000E7 RID: 231
		private bool IsShowWhenGrabbedNotNull;

		// Token: 0x040000E8 RID: 232
		private bool IsShowWhenActedNotNull;

		// Token: 0x040000E9 RID: 233
		private bool IsShowWhenInactiveNotNull;

		// Token: 0x02000081 RID: 129
		public class UpdateView : BurstIncrementalViewSystemBase<ApplianceInteractionView.ViewData>
		{
			// Token: 0x06000108 RID: 264 RVA: 0x000056FC File Offset: 0x000038FC
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ApplianceInteractionView.ViewData>.BurstContext bctx)
			{
				ApplianceInteractionView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ApplianceInteractionView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.bctx = bctx;
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x000057C8 File Offset: 0x000039C8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ApplianceInteractionView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00005818 File Offset: 0x00003A18
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CIsInteractive>(),
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CBeingActedOnBy>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x0000589B File Offset: 0x00003A9B
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_000000E4$BurstDirectCall()
			{
				ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Initialize();
			}

			// Token: 0x040000EA RID: 234
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040000EB RID: 235
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x02000083 RID: 131
			[DOTSCompilerGenerated]
			[NoAlias]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600010F RID: 271 RVA: 0x000058B8 File Offset: 0x00003AB8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in DynamicBuffer<CBeingActedOnBy> acted_on_bys)
				{
					bool flag = false;
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer = acted_on_bys;
					using (NativeArray<CBeingActedOnBy>.Enumerator enumerator = dynamicBuffer.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (!enumerator.Current.IsTransferOnly)
							{
								flag = true;
								break;
							}
						}
					}
					ApplianceInteractionView.ViewData viewData = new ApplianceInteractionView.ViewData
					{
						IsBeingActedOn = flag,
						IsBeingGrabbed = this._ComponentDataFromEntity_CBeingGrabbed_0.HasComponent(entity)
					};
					this.bctx.ProposeUpdate(linked_view, viewData, 0);
				}

				// Token: 0x06000110 RID: 272 RVA: 0x00005954 File Offset: 0x00003B54
				public void ReadFromDisplayClass(ref ApplianceInteractionView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000111 RID: 273 RVA: 0x00005962 File Offset: 0x00003B62
				public void WriteToDisplayClass(ref ApplianceInteractionView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000112 RID: 274 RVA: 0x00005970 File Offset: 0x00003B70
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000113 RID: 275 RVA: 0x000059B4 File Offset: 0x00003BB4
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CBeingActedOnBy> dynamicBuffer = runtimes.runtime_acted_on_bys.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in dynamicBuffer);
					}
				}

				// Token: 0x06000114 RID: 276 RVA: 0x00005A3E File Offset: 0x00003C3E
				public void ScheduleTimeInitialize(ApplianceInteractionView.UpdateView componentSystem, ref ApplianceInteractionView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CBeingGrabbed_0 = componentSystem.GetComponentDataFromEntity<CBeingGrabbed>(true);
				}

				// Token: 0x06000115 RID: 277 RVA: 0x00005A63 File Offset: 0x00003C63
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06000116 RID: 278 RVA: 0x00005A6C File Offset: 0x00003C6C
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040000EE RID: 238
				public BurstIncrementalViewSystemBase<ApplianceInteractionView.ViewData>.BurstContext bctx;

				// Token: 0x040000EF RID: 239
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CBeingGrabbed> _ComponentDataFromEntity_CBeingGrabbed_0;

				// Token: 0x040000F0 RID: 240
				private ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040000F1 RID: 241
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040000F2 RID: 242
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040000F3 RID: 243
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x02000084 RID: 132
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000117 RID: 279 RVA: 0x00005A8D File Offset: 0x00003C8D
					public void ScheduleTimeInitialize(ApplianceInteractionView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_acted_on_bys.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000118 RID: 280 RVA: 0x00005AC4 File Offset: 0x00003CC4
					public ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_acted_on_bys = this.forParameter_acted_on_bys.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040000F4 RID: 244
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040000F5 RID: 245
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040000F6 RID: 246
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040000F7 RID: 247
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy> forParameter_acted_on_bys;

					// Token: 0x02000085 RID: 133
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040000F8 RID: 248
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040000F9 RID: 249
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040000FA RID: 250
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040000FB RID: 251
						[NoAlias]
						public LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy>.Runtime runtime_acted_on_bys;
					}
				}

				// Token: 0x02000086 RID: 134
				// (Invoke) Token: 0x0600011A RID: 282
				public unsafe delegate void RunWithoutJobSystem_000000E4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x02000087 RID: 135
				internal static class RunWithoutJobSystem_000000E4$BurstDirectCall
				{
					// Token: 0x0600011D RID: 285 RVA: 0x00005B35 File Offset: 0x00003D35
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Pointer == 0)
						{
							ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.DeferredCompilation, methodof(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Pointer;
					}

					// Token: 0x0600011E RID: 286 RVA: 0x00005B64 File Offset: 0x00003D64
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x0600011F RID: 287 RVA: 0x00005B7C File Offset: 0x00003D7C
					public unsafe static void Constructor()
					{
						ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000120 RID: 288 RVA: 0x000034D0 File Offset: 0x000016D0
					public static void Initialize()
					{
					}

					// Token: 0x06000121 RID: 289 RVA: 0x00005B8D File Offset: 0x00003D8D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000000E4$BurstDirectCall()
					{
						ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.Constructor();
					}

					// Token: 0x06000122 RID: 290 RVA: 0x00005B94 File Offset: 0x00003D94
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000000E4$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceInteractionView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040000FC RID: 252
					private static IntPtr Pointer;

					// Token: 0x040000FD RID: 253
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x02000088 RID: 136
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceInteractionView.ViewData>
		{
			// Token: 0x06000123 RID: 291 RVA: 0x00005BC7 File Offset: 0x00003DC7
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ApplianceInteractionView>(false);
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00005BD0 File Offset: 0x00003DD0
			public bool IsChangedFrom(ApplianceInteractionView.ViewData check)
			{
				return this.IsBeingActedOn != check.IsBeingActedOn || this.IsBeingGrabbed != check.IsBeingGrabbed;
			}

			// Token: 0x040000FE RID: 254
			[Key(0)]
			public bool IsBeingActedOn;

			// Token: 0x040000FF RID: 255
			[Key(1)]
			public bool IsBeingGrabbed;
		}
	}
}
