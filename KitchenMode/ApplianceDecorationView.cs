using System;
using System.Runtime.CompilerServices;
using Kitchen.Modules;
using KitchenData;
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
	// Token: 0x020000E5 RID: 229
	[Serializable]
	public class ApplianceDecorationView : UpdatableObjectView<ApplianceDecorationView.ViewData>
	{
		// Token: 0x060001AE RID: 430 RVA: 0x0000A9B3 File Offset: 0x00008BB3
		protected override void UpdateData(ApplianceDecorationView.ViewData view_data)
		{
			this.Data = view_data;
			base.gameObject.SetActive(view_data.IsNight);
			this.Modules.SetValues(view_data.Decorations);
		}

		// Token: 0x040001DA RID: 474
		[Header("References")]
		[SerializeField]
		private DecorationSetElement Modules;

		// Token: 0x040001DB RID: 475
		[Header("State")]
		private ApplianceDecorationView.ViewData Data;

		// Token: 0x020000E6 RID: 230
		public class UpdateView : BurstIncrementalViewSystemBase<ApplianceDecorationView.ViewData>
		{
			// Token: 0x060001B0 RID: 432 RVA: 0x0000A9E8 File Offset: 0x00008BE8
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ApplianceDecorationView.ViewData>.BurstContext bctx)
			{
				ApplianceDecorationView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ApplianceDecorationView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.is_night = base.HasSingleton<SIsNightTime>();
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060001B2 RID: 434 RVA: 0x0000AAB8 File Offset: 0x00008CB8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ApplianceDecorationView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x060001B3 RID: 435 RVA: 0x0000AB08 File Offset: 0x00008D08
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDecorationIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x0000AB7B File Offset: 0x00008D7B
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_000001A4$BurstDirectCall()
			{
				ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Initialize();
			}

			// Token: 0x040001DC RID: 476
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040001DD RID: 477
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020000E8 RID: 232
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001B7 RID: 439 RVA: 0x0000AB98 File Offset: 0x00008D98
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CDecorationIndicator indicator)
				{
					this.bctx.ProposeUpdate(linked_view, new ApplianceDecorationView.ViewData
					{
						Decorations = indicator.DecorationValues,
						IsNight = this.is_night
					}, 0);
				}

				// Token: 0x060001B8 RID: 440 RVA: 0x0000ABE0 File Offset: 0x00008DE0
				public void ReadFromDisplayClass(ref ApplianceDecorationView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.is_night = displayClass.is_night;
				}

				// Token: 0x060001B9 RID: 441 RVA: 0x0000ABFA File Offset: 0x00008DFA
				public void WriteToDisplayClass(ref ApplianceDecorationView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.is_night = this.is_night;
				}

				// Token: 0x060001BA RID: 442 RVA: 0x0000AC14 File Offset: 0x00008E14
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001BB RID: 443 RVA: 0x0000AC58 File Offset: 0x00008E58
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_indicator.For(i));
					}
				}

				// Token: 0x060001BC RID: 444 RVA: 0x0000ACDA File Offset: 0x00008EDA
				public void ScheduleTimeInitialize(ApplianceDecorationView.UpdateView componentSystem, ref ApplianceDecorationView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060001BD RID: 445 RVA: 0x0000ACF2 File Offset: 0x00008EF2
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060001BE RID: 446 RVA: 0x0000ACFC File Offset: 0x00008EFC
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001E0 RID: 480
				public BurstIncrementalViewSystemBase<ApplianceDecorationView.ViewData>.BurstContext bctx;

				// Token: 0x040001E1 RID: 481
				public bool is_night;

				// Token: 0x040001E2 RID: 482
				private ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001E3 RID: 483
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001E4 RID: 484
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040001E5 RID: 485
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020000E9 RID: 233
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060001BF RID: 447 RVA: 0x0000AD1D File Offset: 0x00008F1D
					public void ScheduleTimeInitialize(ApplianceDecorationView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060001C0 RID: 448 RVA: 0x0000AD54 File Offset: 0x00008F54
					public ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001E6 RID: 486
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001E7 RID: 487
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001E8 RID: 488
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040001E9 RID: 489
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDecorationIndicator> forParameter_indicator;

					// Token: 0x020000EA RID: 234
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040001EA RID: 490
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001EB RID: 491
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001EC RID: 492
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040001ED RID: 493
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CDecorationIndicator>.Runtime runtime_indicator;
					}
				}

				// Token: 0x020000EB RID: 235
				// (Invoke) Token: 0x060001C2 RID: 450
				public unsafe delegate void RunWithoutJobSystem_000001A4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020000EC RID: 236
				internal static class RunWithoutJobSystem_000001A4$BurstDirectCall
				{
					// Token: 0x060001C5 RID: 453 RVA: 0x0000ADC5 File Offset: 0x00008FC5
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Pointer == 0)
						{
							ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.DeferredCompilation, methodof(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Pointer;
					}

					// Token: 0x060001C6 RID: 454 RVA: 0x0000ADF4 File Offset: 0x00008FF4
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060001C7 RID: 455 RVA: 0x0000AE0C File Offset: 0x0000900C
					public unsafe static void Constructor()
					{
						ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060001C8 RID: 456 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060001C9 RID: 457 RVA: 0x0000AE1D File Offset: 0x0000901D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000001A4$BurstDirectCall()
					{
						ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.Constructor();
					}

					// Token: 0x060001CA RID: 458 RVA: 0x0000AE24 File Offset: 0x00009024
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000001A4$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceDecorationView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040001EE RID: 494
					private static IntPtr Pointer;

					// Token: 0x040001EF RID: 495
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020000ED RID: 237
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceDecorationView.ViewData>
		{
			// Token: 0x060001CB RID: 459 RVA: 0x0000AE57 File Offset: 0x00009057
			public bool IsChangedFrom(ApplianceDecorationView.ViewData check)
			{
				return this.IsNight != check.IsNight || this.Decorations.IsChangedFrom(check.Decorations);
			}

			// Token: 0x040001F0 RID: 496
			[Key(0)]
			public DecorationValues Decorations;

			// Token: 0x040001F1 RID: 497
			[Key(1)]
			public bool IsNight;
		}
	}
}
