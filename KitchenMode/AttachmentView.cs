using System;
using System.Collections.Generic;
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
	// Token: 0x020002D1 RID: 721
	[Serializable]
	public class AttachmentView : UpdatableObjectView<AttachmentView.ViewData>
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x0002167C File Offset: 0x0001F87C
		protected override void UpdateData(AttachmentView.ViewData view_data)
		{
			foreach (AttachmentView.OrientedObject orientedObject in this.OrientedObjects)
			{
				orientedObject.Active.SetActive((orientedObject.Orientation & view_data.ActiveChairs) > Orientation.Null);
			}
			foreach (AttachmentView.EffectLookup effectLookup in this.EffectLookups)
			{
				bool flag = false;
				bool flag2 = false;
				for (int i = 0; i < view_data.Attachments.Length; i++)
				{
					if (view_data.Attachments[i] == effectLookup.Effect.ID)
					{
						flag2 = (float)view_data.Active[i] > 0.5f;
						flag = true;
					}
				}
				if (effectLookup.Active != null)
				{
					effectLookup.Active.SetActive(flag && flag2);
				}
				if (effectLookup.Inactive != null)
				{
					effectLookup.Inactive.SetActive(flag && !flag2);
				}
			}
		}

		// Token: 0x0400074D RID: 1869
		[Header("References")]
		[SerializeField]
		private List<AttachmentView.EffectLookup> EffectLookups = new List<AttachmentView.EffectLookup>();

		// Token: 0x0400074E RID: 1870
		[SerializeField]
		private List<AttachmentView.OrientedObject> OrientedObjects = new List<AttachmentView.OrientedObject>();

		// Token: 0x020002D2 RID: 722
		public class UpdateView : BurstIncrementalViewSystemBase<AttachmentView.ViewData>
		{
			// Token: 0x0600082D RID: 2093 RVA: 0x000217E0 File Offset: 0x0001F9E0
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<AttachmentView.ViewData>.BurstContext bctx)
			{
				AttachmentView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AttachmentView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600082F RID: 2095 RVA: 0x000218B8 File Offset: 0x0001FAB8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = AttachmentView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
			}

			// Token: 0x06000830 RID: 2096 RVA: 0x00021908 File Offset: 0x0001FB08
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAttachments>(),
					ComponentType.ReadOnly<CApplianceTable>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x0002198B File Offset: 0x0001FB8B
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000665$BurstDirectCall()
			{
				AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Initialize();
			}

			// Token: 0x0400074F RID: 1871
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000750 RID: 1872
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x020002D4 RID: 724
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000834 RID: 2100 RVA: 0x000219A8 File Offset: 0x0001FBA8
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in DynamicBuffer<CAttachments> attach, in CLinkedView linked_view, in CApplianceTable table)
				{
					FixedListInt64 fixedListInt = default(FixedListInt64);
					FixedListInt64 fixedListInt2 = default(FixedListInt64);
					int num = 0;
					for (;;)
					{
						int num2 = num;
						DynamicBuffer<CAttachments> dynamicBuffer = attach;
						if (num2 >= dynamicBuffer.Length)
						{
							break;
						}
						dynamicBuffer = attach;
						CAttachedEffect cattachedEffect;
						if (this.ctx.Require<CAttachedEffect>(dynamicBuffer[num], out cattachedEffect))
						{
							fixedListInt.Add(in cattachedEffect.Source);
							dynamicBuffer = attach;
							CAppliesEffect cappliesEffect;
							if (this.ctx.Require<CAppliesEffect>(dynamicBuffer[num], out cappliesEffect))
							{
								int num3 = (cappliesEffect.IsActive ? 1 : 0);
								fixedListInt2.Add(in num3);
							}
							else
							{
								int num3 = 1;
								fixedListInt2.Add(in num3);
							}
						}
						num++;
					}
					this.bctx.ProposeUpdate(linked_view, new AttachmentView.ViewData
					{
						Attachments = fixedListInt,
						Active = fixedListInt2,
						ActiveChairs = table.ActiveChairs
					}, 0);
				}

				// Token: 0x06000835 RID: 2101 RVA: 0x00021AA1 File Offset: 0x0001FCA1
				public void ReadFromDisplayClass(ref AttachmentView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.ctx = displayClass.ctx;
					this.bctx = displayClass.bctx;
				}

				// Token: 0x06000836 RID: 2102 RVA: 0x00021ABB File Offset: 0x0001FCBB
				public void WriteToDisplayClass(ref AttachmentView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.ctx = this.ctx;
					displayClass.bctx = this.bctx;
				}

				// Token: 0x06000837 RID: 2103 RVA: 0x00021AD8 File Offset: 0x0001FCD8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000838 RID: 2104 RVA: 0x00021B1C File Offset: 0x0001FD1C
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						DynamicBuffer<CAttachments> dynamicBuffer = runtimes.runtime_attach.For(i);
						this.OriginalLambdaBody(entity, num, in dynamicBuffer, runtimes.runtime_linked_view.For(i), runtimes.runtime_table.For(i));
					}
				}

				// Token: 0x06000839 RID: 2105 RVA: 0x00021BB5 File Offset: 0x0001FDB5
				public void ScheduleTimeInitialize(AttachmentView.UpdateView componentSystem, ref AttachmentView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600083A RID: 2106 RVA: 0x00021BCD File Offset: 0x0001FDCD
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600083B RID: 2107 RVA: 0x00021BD8 File Offset: 0x0001FDD8
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000753 RID: 1875
				public EntityContext ctx;

				// Token: 0x04000754 RID: 1876
				public BurstIncrementalViewSystemBase<AttachmentView.ViewData>.BurstContext bctx;

				// Token: 0x04000755 RID: 1877
				private AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000756 RID: 1878
				[NativeDisableUnsafePtrRestriction]
				private unsafe AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000757 RID: 1879
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000758 RID: 1880
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020002D5 RID: 725
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600083C RID: 2108 RVA: 0x00021BFC File Offset: 0x0001FDFC
					public void ScheduleTimeInitialize(AttachmentView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_attach.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600083D RID: 2109 RVA: 0x00021C4C File Offset: 0x0001FE4C
					public AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_attach = this.forParameter_attach.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000759 RID: 1881
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400075A RID: 1882
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400075B RID: 1883
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_DynamicBuffer<CAttachments> forParameter_attach;

					// Token: 0x0400075C RID: 1884
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400075D RID: 1885
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceTable> forParameter_table;

					// Token: 0x020002D6 RID: 726
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400075E RID: 1886
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400075F RID: 1887
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000760 RID: 1888
						[NoAlias]
						public LambdaParameterValueProvider_DynamicBuffer<CAttachments>.Runtime runtime_attach;

						// Token: 0x04000761 RID: 1889
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000762 RID: 1890
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CApplianceTable>.Runtime runtime_table;
					}
				}

				// Token: 0x020002D7 RID: 727
				// (Invoke) Token: 0x0600083F RID: 2111
				public unsafe delegate void RunWithoutJobSystem_00000665$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020002D8 RID: 728
				internal static class RunWithoutJobSystem_00000665$BurstDirectCall
				{
					// Token: 0x06000842 RID: 2114 RVA: 0x00021CD2 File Offset: 0x0001FED2
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Pointer == 0)
						{
							AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.DeferredCompilation, methodof(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Pointer;
					}

					// Token: 0x06000843 RID: 2115 RVA: 0x00021D00 File Offset: 0x0001FF00
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06000844 RID: 2116 RVA: 0x00021D18 File Offset: 0x0001FF18
					public unsafe static void Constructor()
					{
						AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06000845 RID: 2117 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06000846 RID: 2118 RVA: 0x00021D29 File Offset: 0x0001FF29
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000665$BurstDirectCall()
					{
						AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.Constructor();
					}

					// Token: 0x06000847 RID: 2119 RVA: 0x00021D30 File Offset: 0x0001FF30
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000665$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						AttachmentView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000763 RID: 1891
					private static IntPtr Pointer;

					// Token: 0x04000764 RID: 1892
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020002D9 RID: 729
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<AttachmentView.ViewData>
		{
			// Token: 0x06000848 RID: 2120 RVA: 0x00021D64 File Offset: 0x0001FF64
			public bool IsChangedFrom(AttachmentView.ViewData check)
			{
				if (this.ActiveChairs != check.ActiveChairs)
				{
					return true;
				}
				if (this.Attachments.Length != check.Attachments.Length)
				{
					return true;
				}
				for (int i = 0; i < this.Attachments.Length; i++)
				{
					if (this.Attachments[i] != check.Attachments[i])
					{
						return true;
					}
				}
				if (this.Active.Length != check.Active.Length)
				{
					return true;
				}
				for (int j = 0; j < this.Active.Length; j++)
				{
					if (this.Active[j] != check.Active[j])
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000849 RID: 2121 RVA: 0x00021E1E File Offset: 0x0002001E
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<AttachmentView>(false);
			}

			// Token: 0x04000765 RID: 1893
			[Key(0)]
			public FixedListInt64 Attachments;

			// Token: 0x04000766 RID: 1894
			[Key(1)]
			public FixedListInt64 Active;

			// Token: 0x04000767 RID: 1895
			[Key(2)]
			public Orientation ActiveChairs;
		}

		// Token: 0x020002DA RID: 730
		[Serializable]
		public struct EffectLookup
		{
			// Token: 0x04000768 RID: 1896
			public Effect Effect;

			// Token: 0x04000769 RID: 1897
			public GameObject Inactive;

			// Token: 0x0400076A RID: 1898
			public GameObject Active;
		}

		// Token: 0x020002DB RID: 731
		[Serializable]
		public struct OrientedObject
		{
			// Token: 0x0400076B RID: 1899
			public Orientation Orientation;

			// Token: 0x0400076C RID: 1900
			public GameObject Active;
		}
	}
}
