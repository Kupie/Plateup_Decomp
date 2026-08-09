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
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x020002C8 RID: 712
	[Serializable]
	public class ApplianceSpeedModifierView : UpdatableObjectView<ApplianceSpeedModifierView.ViewData>
	{
		// Token: 0x0600080B RID: 2059 RVA: 0x00021154 File Offset: 0x0001F354
		protected override void UpdateData(ApplianceSpeedModifierView.ViewData view_data)
		{
			if (this.VFX == null)
			{
				return;
			}
			this.VFX.SetFloat("Strength", (view_data.Speed > 1f) ? 0.75f : 0.3f);
			this.VFX.SetFloat("Colour", (float)((view_data.Speed > 1f) ? 0 : 1));
		}

		// Token: 0x04000739 RID: 1849
		[Header("References")]
		[SerializeField]
		private VisualEffect VFX;

		// Token: 0x020002C9 RID: 713
		public class UpdateView : BurstIncrementalViewSystemBase<ApplianceSpeedModifierView.ViewData>
		{
			// Token: 0x1700002C RID: 44
			// (get) Token: 0x0600080D RID: 2061 RVA: 0x0001F055 File Offset: 0x0001D255
			protected override MessageType MessageType
			{
				get
				{
					return MessageType.SpecificViewUpdate;
				}
			}

			// Token: 0x0600080E RID: 2062 RVA: 0x000211C4 File Offset: 0x0001F3C4
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ApplianceSpeedModifierView.ViewData>.BurstContext bctx)
			{
				ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x00021288 File Offset: 0x0001F488
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ApplianceSpeedModifierView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x06000811 RID: 2065 RVA: 0x000212D8 File Offset: 0x0001F4D8
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CApplianceSpeedModifier>()
				};
				entityQueryDesc.None = new ComponentType[]
				{
					ComponentType.ReadWrite<CTakesDuration>(),
					ComponentType.ReadWrite<CIsInactive>(),
					ComponentType.ReadWrite<CApplianceGhost>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000812 RID: 2066 RVA: 0x0002139E File Offset: 0x0001F59E
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000652$BurstDirectCall()
			{
				ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Initialize();
			}

			// Token: 0x0400073A RID: 1850
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x0400073B RID: 1851
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020002CB RID: 715
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000815 RID: 2069 RVA: 0x000213BC File Offset: 0x0001F5BC
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CApplianceSpeedModifier speed)
				{
					this.bctx.ProposeUpdate(linked_view, new ApplianceSpeedModifierView.ViewData
					{
						Speed = speed.Speed
					}, 0);
				}

				// Token: 0x06000816 RID: 2070 RVA: 0x000213F7 File Offset: 0x0001F5F7
				public void ReadFromDisplayClass(ref ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000817 RID: 2071 RVA: 0x00021405 File Offset: 0x0001F605
				public void WriteToDisplayClass(ref ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000818 RID: 2072 RVA: 0x00021414 File Offset: 0x0001F614
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000819 RID: 2073 RVA: 0x00021458 File Offset: 0x0001F658
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_speed.For(i));
					}
				}

				// Token: 0x0600081A RID: 2074 RVA: 0x000214DA File Offset: 0x0001F6DA
				public void ScheduleTimeInitialize(ApplianceSpeedModifierView.UpdateView componentSystem, ref ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600081B RID: 2075 RVA: 0x000214F2 File Offset: 0x0001F6F2
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600081C RID: 2076 RVA: 0x000214FC File Offset: 0x0001F6FC
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400073D RID: 1853
				public BurstIncrementalViewSystemBase<ApplianceSpeedModifierView.ViewData>.BurstContext bctx;

				// Token: 0x0400073E RID: 1854
				private ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400073F RID: 1855
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000740 RID: 1856
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000741 RID: 1857
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002CC RID: 716
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600081D RID: 2077 RVA: 0x0002151D File Offset: 0x0001F71D
					public void ScheduleTimeInitialize(ApplianceSpeedModifierView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_speed.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600081E RID: 2078 RVA: 0x00021554 File Offset: 0x0001F754
					public ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_speed = this.forParameter_speed.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000742 RID: 1858
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000743 RID: 1859
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000744 RID: 1860
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000745 RID: 1861
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifier> forParameter_speed;

					// Token: 0x020002CD RID: 717
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000746 RID: 1862
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000747 RID: 1863
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000748 RID: 1864
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000749 RID: 1865
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CApplianceSpeedModifier>.Runtime runtime_speed;
					}
				}

				// Token: 0x020002CE RID: 718
				// (Invoke) Token: 0x06000820 RID: 2080
				public unsafe delegate void RunWithoutJobSystem_00000652$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002CF RID: 719
				internal static class RunWithoutJobSystem_00000652$BurstDirectCall
				{
					// Token: 0x06000823 RID: 2083 RVA: 0x000215C5 File Offset: 0x0001F7C5
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Pointer == 0)
						{
							ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.DeferredCompilation, methodof(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Pointer;
					}

					// Token: 0x06000824 RID: 2084 RVA: 0x000215F4 File Offset: 0x0001F7F4
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000825 RID: 2085 RVA: 0x0002160C File Offset: 0x0001F80C
					public unsafe static void Constructor()
					{
						ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000826 RID: 2086 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06000827 RID: 2087 RVA: 0x0002161D File Offset: 0x0001F81D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000652$BurstDirectCall()
					{
						ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.Constructor();
					}

					// Token: 0x06000828 RID: 2088 RVA: 0x00021624 File Offset: 0x0001F824
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000652$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ApplianceSpeedModifierView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x0400074A RID: 1866
					private static IntPtr Pointer;

					// Token: 0x0400074B RID: 1867
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020002D0 RID: 720
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceSpeedModifierView.ViewData>
		{
			// Token: 0x06000829 RID: 2089 RVA: 0x00021657 File Offset: 0x0001F857
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ApplianceSpeedModifierView>(false);
			}

			// Token: 0x0600082A RID: 2090 RVA: 0x00021660 File Offset: 0x0001F860
			public bool IsChangedFrom(ApplianceSpeedModifierView.ViewData check)
			{
				return Math.Abs(this.Speed - check.Speed) > 0.0001f;
			}

			// Token: 0x0400074C RID: 1868
			[Key(0)]
			public float Speed;
		}
	}
}
