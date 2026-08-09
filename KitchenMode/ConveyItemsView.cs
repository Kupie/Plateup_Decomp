using System;
using System.Runtime.CompilerServices;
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
	// Token: 0x020002F5 RID: 757
	[Serializable]
	public class ConveyItemsView : UpdatableObjectView<ConveyItemsView.ViewData>
	{
		// Token: 0x0600088F RID: 2191 RVA: 0x000232A4 File Offset: 0x000214A4
		protected override void UpdateData(ConveyItemsView.ViewData view_data)
		{
			ConveyItemsView.ViewData data = this.Data;
			this.Data = view_data;
			switch (view_data.State)
			{
			case CConveyPushItems.ConveyState.None:
				this.PushObject.transform.localPosition = Vector3.zero;
				break;
			case CConveyPushItems.ConveyState.Push:
				this.PushObject.transform.localPosition = this.Data.PushDirection.ToOffset() * this.Data.PushAmount;
				break;
			case CConveyPushItems.ConveyState.Grab:
				this.PushObject.transform.localPosition = Vector3.forward * (-1f + this.Data.PushAmount);
				break;
			}
			bool flag = view_data.State == CConveyPushItems.ConveyState.Grab;
			if (this.SmartActive != null)
			{
				this.SmartActive.SetActive(flag && view_data.SmartActive);
			}
			if (this.SmartInactive != null)
			{
				this.SmartInactive.SetActive(!view_data.SmartActive);
			}
			if (this.Animator != null)
			{
				this.Animator.SetInteger(ConveyItemsView.Direction, (int)view_data.PushDirection);
			}
			if (this.TypeContainer != null && (data.SmartFilter != view_data.SmartFilter || !data.SmartFilterComponents.IsEquivalent(view_data.SmartFilterComponents, false)))
			{
				this.SetPrefab(GameData.Main.GetPrefab(view_data.SmartFilter), view_data.SmartFilter, view_data.SmartFilterComponents);
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00023418 File Offset: 0x00021618
		public void SetPrefab(GameObject prefab, int item, ItemList components)
		{
			GameObject typeContainer = this.TypeContainer;
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab, typeContainer.transform.parent, true);
			gameObject.transform.position = typeContainer.transform.position;
			gameObject.transform.rotation = typeContainer.transform.rotation;
			gameObject.transform.localScale = typeContainer.transform.localScale;
			gameObject.SetActive(typeContainer.activeSelf);
			ItemGroupView itemGroupView;
			if (gameObject.TryGetComponent<ItemGroupView>(out itemGroupView))
			{
				itemGroupView.PerformUpdate(item, components, false);
			}
			PassthroughItemView passthroughItemView;
			if (gameObject.TryGetComponent<PassthroughItemView>(out passthroughItemView))
			{
				passthroughItemView.PerformUpdate(item, components, false);
			}
			this.TypeContainer = gameObject;
			global::UnityEngine.Object.Destroy(typeContainer);
		}

		// Token: 0x040007CA RID: 1994
		[SerializeField]
		[Header("References")]
		private GameObject PushObject;

		// Token: 0x040007CB RID: 1995
		[SerializeField]
		private GameObject SmartActive;

		// Token: 0x040007CC RID: 1996
		[SerializeField]
		private GameObject SmartInactive;

		// Token: 0x040007CD RID: 1997
		[SerializeField]
		private GameObject TypeContainer;

		// Token: 0x040007CE RID: 1998
		[SerializeField]
		private Animator Animator;

		// Token: 0x040007CF RID: 1999
		[Header("State")]
		private ConveyItemsView.ViewData Data;

		// Token: 0x040007D0 RID: 2000
		private static readonly int Direction = Animator.StringToHash("Direction");

		// Token: 0x020002F6 RID: 758
		public class UpdateView : BurstIncrementalViewSystemBase<ConveyItemsView.ViewData>
		{
			// Token: 0x06000893 RID: 2195 RVA: 0x000234DC File Offset: 0x000216DC
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ConveyItemsView.ViewData>.BurstContext bctx)
			{
				ConveyItemsView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ConveyItemsView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				ForEachLambdaJobDescription entities = base.Entities;
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				ForEachLambdaJobDescription entities2 = base.Entities;
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000895 RID: 2197 RVA: 0x00023638 File Offset: 0x00021838
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ConveyItemsView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = ConveyItemsView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			}

			// Token: 0x06000896 RID: 2198 RVA: 0x000236C4 File Offset: 0x000218C4
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CConveyPushItems>(),
					ComponentType.ReadOnly<CConveyPushRotatable>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000897 RID: 2199 RVA: 0x00023748 File Offset: 0x00021948
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CConveyPushItems>()
				};
				entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CConveyPushRotatable>() };
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000898 RID: 2200 RVA: 0x000237DE File Offset: 0x000219DE
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_000006C1$BurstDirectCall()
			{
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Initialize();
			}

			// Token: 0x06000899 RID: 2201 RVA: 0x000237E5 File Offset: 0x000219E5
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_000006CA$BurstDirectCall()
			{
				ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Initialize();
			}

			// Token: 0x040007D1 RID: 2001
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040007D2 RID: 2002
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x040007D3 RID: 2003
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x040007D4 RID: 2004
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x020002F8 RID: 760
			[NoAlias]
			[BurstCompile]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600089D RID: 2205 RVA: 0x00023814 File Offset: 0x00021A14
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CConveyPushItems push, in CLinkedView linked_view, in CConveyPushRotatable target)
				{
					Orientation target2 = target.Target;
					this.bctx.ProposeUpdate(linked_view, new ConveyItemsView.ViewData
					{
						PushAmount = push.Progress / push.Delay,
						State = push.State,
						SmartActive = (push.GrabSpecificType && push.SpecificType != 0),
						SmartFilter = push.SpecificType,
						SmartFilterComponents = push.SpecificComponents,
						PushDirection = target2
					}, 0);
				}

				// Token: 0x0600089E RID: 2206 RVA: 0x000238A8 File Offset: 0x00021AA8
				public void ReadFromDisplayClass(ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x0600089F RID: 2207 RVA: 0x000238B6 File Offset: 0x00021AB6
				public void WriteToDisplayClass(ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060008A0 RID: 2208 RVA: 0x000238C4 File Offset: 0x00021AC4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008A1 RID: 2209 RVA: 0x00023908 File Offset: 0x00021B08
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_push.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_target.For(i));
					}
				}

				// Token: 0x060008A2 RID: 2210 RVA: 0x00023999 File Offset: 0x00021B99
				public void ScheduleTimeInitialize(ConveyItemsView.UpdateView componentSystem, ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060008A3 RID: 2211 RVA: 0x000239B1 File Offset: 0x00021BB1
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060008A4 RID: 2212 RVA: 0x000239BC File Offset: 0x00021BBC
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040007D6 RID: 2006
				public BurstIncrementalViewSystemBase<ConveyItemsView.ViewData>.BurstContext bctx;

				// Token: 0x040007D7 RID: 2007
				private ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040007D8 RID: 2008
				[NativeDisableUnsafePtrRestriction]
				private unsafe ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040007D9 RID: 2009
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040007DA RID: 2010
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002F9 RID: 761
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008A5 RID: 2213 RVA: 0x000239E0 File Offset: 0x00021BE0
					public void ScheduleTimeInitialize(ConveyItemsView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_push.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_target.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008A6 RID: 2214 RVA: 0x00023A30 File Offset: 0x00021C30
					public ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_push = this.forParameter_push.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040007DB RID: 2011
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040007DC RID: 2012
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040007DD RID: 2013
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CConveyPushItems> forParameter_push;

					// Token: 0x040007DE RID: 2014
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040007DF RID: 2015
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CConveyPushRotatable> forParameter_target;

					// Token: 0x020002FA RID: 762
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040007E0 RID: 2016
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040007E1 RID: 2017
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040007E2 RID: 2018
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CConveyPushItems>.Runtime runtime_push;

						// Token: 0x040007E3 RID: 2019
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040007E4 RID: 2020
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CConveyPushRotatable>.Runtime runtime_target;
					}
				}

				// Token: 0x020002FB RID: 763
				// (Invoke) Token: 0x060008A8 RID: 2216
				public unsafe delegate void RunWithoutJobSystem_000006C1$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002FC RID: 764
				internal static class RunWithoutJobSystem_000006C1$BurstDirectCall
				{
					// Token: 0x060008AB RID: 2219 RVA: 0x00023AB6 File Offset: 0x00021CB6
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Pointer == 0)
						{
							ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.DeferredCompilation, methodof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Pointer;
					}

					// Token: 0x060008AC RID: 2220 RVA: 0x00023AE4 File Offset: 0x00021CE4
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060008AD RID: 2221 RVA: 0x00023AFC File Offset: 0x00021CFC
					public unsafe static void Constructor()
					{
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060008AE RID: 2222 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060008AF RID: 2223 RVA: 0x00023B0D File Offset: 0x00021D0D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000006C1$BurstDirectCall()
					{
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.Constructor();
					}

					// Token: 0x060008B0 RID: 2224 RVA: 0x00023B14 File Offset: 0x00021D14
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_000006C1$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040007E5 RID: 2021
					private static IntPtr Pointer;

					// Token: 0x040007E6 RID: 2022
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020002FD RID: 765
			[BurstCompile]
			[NoAlias]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x060008B1 RID: 2225 RVA: 0x00023B48 File Offset: 0x00021D48
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CConveyPushItems push, in CLinkedView linked_view)
				{
					Orientation orientation = Orientation.Up;
					this.bctx.ProposeUpdate(linked_view, new ConveyItemsView.ViewData
					{
						PushAmount = push.Progress / push.Delay,
						State = push.State,
						SmartActive = (push.GrabSpecificType && push.SpecificType != 0),
						SmartFilter = push.SpecificType,
						SmartFilterComponents = push.SpecificComponents,
						PushDirection = orientation
					}, 0);
				}

				// Token: 0x060008B2 RID: 2226 RVA: 0x00023BD6 File Offset: 0x00021DD6
				public void ReadFromDisplayClass(ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.bctx = displayClass.bctx;
				}

				// Token: 0x060008B3 RID: 2227 RVA: 0x00023BE4 File Offset: 0x00021DE4
				public void WriteToDisplayClass(ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.bctx = this.bctx;
				}

				// Token: 0x060008B4 RID: 2228 RVA: 0x00023BF4 File Offset: 0x00021DF4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060008B5 RID: 2229 RVA: 0x00023C38 File Offset: 0x00021E38
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_push.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060008B6 RID: 2230 RVA: 0x00023CBA File Offset: 0x00021EBA
				public void ScheduleTimeInitialize(ConveyItemsView.UpdateView componentSystem, ref ConveyItemsView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060008B7 RID: 2231 RVA: 0x00023CD2 File Offset: 0x00021ED2
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060008B8 RID: 2232 RVA: 0x00023CDC File Offset: 0x00021EDC
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040007E7 RID: 2023
				public BurstIncrementalViewSystemBase<ConveyItemsView.ViewData>.BurstContext bctx;

				// Token: 0x040007E8 RID: 2024
				private ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040007E9 RID: 2025
				[NativeDisableUnsafePtrRestriction]
				private unsafe ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040007EA RID: 2026
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040007EB RID: 2027
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002FE RID: 766
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060008B9 RID: 2233 RVA: 0x00023CFD File Offset: 0x00021EFD
					public void ScheduleTimeInitialize(ConveyItemsView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_push.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060008BA RID: 2234 RVA: 0x00023D34 File Offset: 0x00021F34
					public ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_push = this.forParameter_push.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040007EC RID: 2028
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040007ED RID: 2029
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040007EE RID: 2030
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CConveyPushItems> forParameter_push;

					// Token: 0x040007EF RID: 2031
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020002FF RID: 767
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040007F0 RID: 2032
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040007F1 RID: 2033
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040007F2 RID: 2034
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CConveyPushItems>.Runtime runtime_push;

						// Token: 0x040007F3 RID: 2035
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}

				// Token: 0x02000300 RID: 768
				// (Invoke) Token: 0x060008BC RID: 2236
				public unsafe delegate void RunWithoutJobSystem_000006CA$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x02000301 RID: 769
				internal static class RunWithoutJobSystem_000006CA$BurstDirectCall
				{
					// Token: 0x060008BF RID: 2239 RVA: 0x00023DA5 File Offset: 0x00021FA5
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Pointer == 0)
						{
							ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.DeferredCompilation, methodof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Pointer;
					}

					// Token: 0x060008C0 RID: 2240 RVA: 0x00023DD4 File Offset: 0x00021FD4
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060008C1 RID: 2241 RVA: 0x00023DEC File Offset: 0x00021FEC
					public unsafe static void Constructor()
					{
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060008C2 RID: 2242 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060008C3 RID: 2243 RVA: 0x00023DFD File Offset: 0x00021FFD
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_000006CA$BurstDirectCall()
					{
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.Constructor();
					}

					// Token: 0x060008C4 RID: 2244 RVA: 0x00023E04 File Offset: 0x00022004
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_000006CA$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ConveyItemsView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040007F4 RID: 2036
					private static IntPtr Pointer;

					// Token: 0x040007F5 RID: 2037
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x02000302 RID: 770
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ConveyItemsView.ViewData>
		{
			// Token: 0x060008C5 RID: 2245 RVA: 0x00023E38 File Offset: 0x00022038
			public bool IsChangedFrom(ConveyItemsView.ViewData check)
			{
				return this.PushDirection != check.PushDirection || Math.Abs(this.PushAmount - check.PushAmount) > 0.001f || this.State != check.State || this.SmartActive != check.SmartActive || this.SmartFilter != check.SmartFilter || !this.SmartFilterComponents.IsEquivalent(check.SmartFilterComponents, false);
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x00023EAD File Offset: 0x000220AD
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ConveyItemsView>(false);
			}

			// Token: 0x040007F6 RID: 2038
			[Key(0)]
			public float PushAmount;

			// Token: 0x040007F7 RID: 2039
			[Key(1)]
			public CConveyPushItems.ConveyState State;

			// Token: 0x040007F8 RID: 2040
			[Key(2)]
			public bool SmartActive;

			// Token: 0x040007F9 RID: 2041
			[Key(3)]
			public int SmartFilter;

			// Token: 0x040007FA RID: 2042
			[Key(4)]
			public ItemList SmartFilterComponents;

			// Token: 0x040007FB RID: 2043
			[Key(5)]
			public Orientation PushDirection;
		}
	}
}
