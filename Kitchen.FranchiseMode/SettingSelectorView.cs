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
	// Token: 0x020000E4 RID: 228
	[Serializable]
	public class SettingSelectorView : UpdatableObjectView<SettingSelectorView.ViewData>
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		protected override void UpdateData(SettingSelectorView.ViewData data)
		{
			SettingSelectorView.ViewData data2 = this.Data;
			this.Data = data;
			RestaurantSetting restaurantSetting;
			if (!GameData.Main.TryGet<RestaurantSetting>(data.SettingID, out restaurantSetting, false))
			{
				return;
			}
			if (this.Label != null)
			{
				this.Label.text = restaurantSetting.Name;
			}
			if (this.CardContainer != null)
			{
				this.CardContainer.SetActive(data.BeingLookedAt && restaurantSetting.StartingUnlock != null);
			}
			if (this.MiniCardContainer != null)
			{
				this.MiniCardContainer.SetActive(!data.BeingLookedAt && restaurantSetting.StartingUnlock != null);
			}
			if (this.Card != null && restaurantSetting.StartingUnlock != null)
			{
				this.Card.SetUnlock(restaurantSetting.StartingUnlock);
				this.MiniCard.SetUnlock(restaurantSetting.StartingUnlock);
			}
			if (data2.SettingID != this.Data.SettingID)
			{
				if (this.SnowGlobe != null)
				{
					global::UnityEngine.Object.Destroy(this.SnowGlobe);
				}
				if (restaurantSetting.Prefab == null)
				{
					return;
				}
				this.SnowGlobe = global::UnityEngine.Object.Instantiate<GameObject>(restaurantSetting.Prefab);
				this.SnowGlobe.transform.parent = this.Container.transform;
				this.SnowGlobe.transform.Reset();
			}
		}

		// Token: 0x04000250 RID: 592
		[SerializeField]
		[Header("References")]
		private GameObject Container;

		// Token: 0x04000251 RID: 593
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04000252 RID: 594
		[SerializeField]
		private UnlockCardElement Card;

		// Token: 0x04000253 RID: 595
		[SerializeField]
		private GameObject CardContainer;

		// Token: 0x04000254 RID: 596
		[SerializeField]
		private GameObject MiniCardContainer;

		// Token: 0x04000255 RID: 597
		[SerializeField]
		private MiniUnlockCardElement MiniCard;

		// Token: 0x04000256 RID: 598
		[Header("State")]
		private GameObject SnowGlobe;

		// Token: 0x04000257 RID: 599
		private SettingSelectorView.ViewData Data;

		// Token: 0x020000E5 RID: 229
		public class UpdateView : IncrementalViewSystemBase<SettingSelectorView.ViewData>
		{
			// Token: 0x0600027D RID: 637 RVA: 0x0000FC68 File Offset: 0x0000DE68
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000280 RID: 640 RVA: 0x0000FD2C File Offset: 0x0000DF2C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SettingSelectorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000281 RID: 641 RVA: 0x0000FD64 File Offset: 0x0000DF64
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CSettingSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000258 RID: 600
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000259 RID: 601
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000E6 RID: 230
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000282 RID: 642 RVA: 0x0000FDD7 File Offset: 0x0000DFD7
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CSettingSelector info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x06000283 RID: 643 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000284 RID: 644 RVA: 0x0000FE38 File Offset: 0x0000E038
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x06000285 RID: 645 RVA: 0x0000FEBA File Offset: 0x0000E0BA
				public void ScheduleTimeInitialize(SettingSelectorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000286 RID: 646 RVA: 0x0000FED4 File Offset: 0x0000E0D4
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400025A RID: 602
				public SettingSelectorView.UpdateView hostInstance;

				// Token: 0x0400025B RID: 603
				private SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400025C RID: 604
				[NativeDisableUnsafePtrRestriction]
				private unsafe SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400025D RID: 605
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000E7 RID: 231
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000287 RID: 647 RVA: 0x0000FEF5 File Offset: 0x0000E0F5
					public void ScheduleTimeInitialize(SettingSelectorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000288 RID: 648 RVA: 0x0000FF2C File Offset: 0x0000E12C
					public SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SettingSelectorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400025E RID: 606
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400025F RID: 607
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000260 RID: 608
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000261 RID: 609
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CSettingSelector> forParameter_info;

					// Token: 0x020000E8 RID: 232
					public struct Runtimes
					{
						// Token: 0x04000262 RID: 610
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000263 RID: 611
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000264 RID: 612
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000265 RID: 613
						public LambdaParameterValueProvider_IComponentData<CSettingSelector>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x020000E9 RID: 233
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<SettingSelectorView.ViewData>
		{
			// Token: 0x06000289 RID: 649 RVA: 0x0000FF9D File Offset: 0x0000E19D
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<SettingSelectorView>(false);
			}

			// Token: 0x0600028A RID: 650 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
			public bool IsChangedFrom(SettingSelectorView.ViewData check)
			{
				return this.SettingID != check.SettingID || this.BeingLookedAt != check.BeingLookedAt;
			}

			// Token: 0x04000266 RID: 614
			[Key(0)]
			public int SettingID;

			// Token: 0x04000267 RID: 615
			[Key(1)]
			public bool BeingLookedAt;
		}
	}
}
