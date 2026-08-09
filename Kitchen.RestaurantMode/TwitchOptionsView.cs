using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002B8 RID: 696
	[Serializable]
	public class TwitchOptionsView : UpdatableObjectView<TwitchOptionsView.ViewData>
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00029000 File Offset: 0x00027200
		protected override void UpdateData(TwitchOptionsView.ViewData view_data)
		{
			Vector3 localPosition = this.Container.transform.localPosition;
			localPosition.y = this.Height * (float)view_data.Index;
			this.Container.transform.localPosition = localPosition;
			if (this.Renderer == null)
			{
				return;
			}
			this.Text.text = string.Format("!order {0}", view_data.Index);
			this.Renderer.gameObject.SetActive(true);
			base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(TwitchOptionsView.Image, PrefabSnapshot.GetFoodSnapshot(this.ItemPrefab, new ItemView.ViewData
			{
				ItemID = view_data.ItemID,
				Components = view_data.ItemComponents
			}));
		}

		// Token: 0x040006FD RID: 1789
		[SerializeField]
		[Header("Configuration")]
		private float Height;

		// Token: 0x040006FE RID: 1790
		[Header("References")]
		[SerializeField]
		private GameObject Container;

		// Token: 0x040006FF RID: 1791
		[SerializeField]
		private Renderer Renderer;

		// Token: 0x04000700 RID: 1792
		[SerializeField]
		private TextMeshPro Text;

		// Token: 0x04000701 RID: 1793
		[SerializeField]
		private GameObject ItemPrefab;

		// Token: 0x04000702 RID: 1794
		[Header("State")]
		private TwitchOptionsView.ViewData Data;

		// Token: 0x04000703 RID: 1795
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x020002B9 RID: 697
		public class TwitchOptionsUpdateSystem : IncrementalViewSystemBase<TwitchOptionsView.ViewData>
		{
			// Token: 0x0600085E RID: 2142 RVA: 0x000290E8 File Offset: 0x000272E8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000861 RID: 2145 RVA: 0x000291BF File Offset: 0x000273BF
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = TwitchOptionsView.TwitchOptionsUpdateSystem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000862 RID: 2146 RVA: 0x000291F4 File Offset: 0x000273F4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CTwitchOrderOption>(),
					ComponentType.ReadOnly<CItem>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000704 RID: 1796
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000705 RID: 1797
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002BA RID: 698
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000863 RID: 2147 RVA: 0x00029277 File Offset: 0x00027477
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CTwitchOrderOption option, [In] ref CItem item)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in option, in item);
				}

				// Token: 0x06000864 RID: 2148 RVA: 0x00029298 File Offset: 0x00027498
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000865 RID: 2149 RVA: 0x000292DC File Offset: 0x000274DC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_option.For(i), runtimes.runtime_item.For(i));
					}
				}

				// Token: 0x06000866 RID: 2150 RVA: 0x0002936D File Offset: 0x0002756D
				public void ScheduleTimeInitialize(TwitchOptionsView.TwitchOptionsUpdateSystem componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000867 RID: 2151 RVA: 0x00029388 File Offset: 0x00027588
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000706 RID: 1798
				public TwitchOptionsView.TwitchOptionsUpdateSystem hostInstance;

				// Token: 0x04000707 RID: 1799
				private TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000708 RID: 1800
				[NativeDisableUnsafePtrRestriction]
				private unsafe TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000709 RID: 1801
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002BB RID: 699
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000868 RID: 2152 RVA: 0x000293AC File Offset: 0x000275AC
					public void ScheduleTimeInitialize(TwitchOptionsView.TwitchOptionsUpdateSystem componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_option.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000869 RID: 2153 RVA: 0x000293FC File Offset: 0x000275FC
					public TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TwitchOptionsView.TwitchOptionsUpdateSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400070A RID: 1802
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400070B RID: 1803
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400070C RID: 1804
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400070D RID: 1805
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CTwitchOrderOption> forParameter_option;

					// Token: 0x0400070E RID: 1806
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

					// Token: 0x020002BC RID: 700
					public struct Runtimes
					{
						// Token: 0x0400070F RID: 1807
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000710 RID: 1808
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000711 RID: 1809
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000712 RID: 1810
						public LambdaParameterValueProvider_IComponentData<CTwitchOrderOption>.Runtime runtime_option;

						// Token: 0x04000713 RID: 1811
						public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item;
					}
				}
			}
		}

		// Token: 0x020002BD RID: 701
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<TwitchOptionsView.ViewData>
		{
			// Token: 0x0600086A RID: 2154 RVA: 0x00029482 File Offset: 0x00027682
			public bool IsChangedFrom(TwitchOptionsView.ViewData check)
			{
				return this.ItemID != check.ItemID || !this.ItemComponents.IsEquivalent(check.ItemComponents, false) || this.Index != check.Index;
			}

			// Token: 0x04000714 RID: 1812
			[Key(0)]
			public int ItemID;

			// Token: 0x04000715 RID: 1813
			[Key(1)]
			public ItemList ItemComponents;

			// Token: 0x04000716 RID: 1814
			[Key(2)]
			public int Index;
		}
	}
}
