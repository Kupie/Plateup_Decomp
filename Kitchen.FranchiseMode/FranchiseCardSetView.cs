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
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x0200015D RID: 349
	[Serializable]
	public class FranchiseCardSetView : UpdatableObjectView<FranchiseCardSetView.ViewData>
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x00017078 File Offset: 0x00015278
		protected override void UpdateData(FranchiseCardSetView.ViewData data)
		{
			FranchiseCardSetView.ViewData data2 = this.Data;
			this.Data = data;
			bool flag = data.Cards.Count > 0;
			Texture2D texture2D = null;
			for (int i = this.Data.Cards.Count - 1; i >= 0; i--)
			{
				int num = this.Data.Cards[i];
				Unlock unlock;
				if (GameData.Main.TryGet<Unlock>(num, out unlock, false))
				{
					Dish dish = unlock as Dish;
					if (dish != null && dish.Type == DishType.Base && dish.IconPrefab != null)
					{
						texture2D = PrefabSnapshot.GetSnapshot(dish.IconPrefab, false);
						break;
					}
				}
			}
			if (texture2D == null)
			{
				texture2D = new Texture2D(1, 1);
			}
			if (this.Label != null)
			{
				this.Label.text = data.Name;
			}
			if (this.Projector != null)
			{
				bool flag2 = !this.Projector.gameObject.activeSelf;
				this.Projector.gameObject.SetActive(flag);
				if (flag2 && flag)
				{
					this.Projector.Simulate(0.01f, 1000U);
				}
				if (flag)
				{
					this.Projector.SetTexture("Image", texture2D);
				}
			}
			if (this.BackingRenderer != null)
			{
				base.RegisterDisposable<Material>(this.BackingRenderer.material).color = (flag ? new Color(0.45f, 0.45f, 0.45f, 0.05f) : new Color(0.24f, 0.26f, 0.26f, 0f));
			}
			if (this.Renderer != null)
			{
				this.Renderer.gameObject.SetActive(flag);
				base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(FranchiseCardSetView.Image, texture2D);
			}
			if (this.ActiveFranchiseLabel != null)
			{
				this.ActiveFranchiseLabel.text = base.Localisation[flag ? "ACTIVE_FRANCHISE" : "NO_ACTIVE_FRANCHISE"] + "\n<size=-50><color=grey>" + (flag ? string.Format("{0}/{1}", this.Data.FranchiseIndex, this.Data.FranchiseCount - 1) : base.Localisation["FRANCHISES_AVAILABLE", new object[] { this.Data.FranchiseCount - 1 }]) + "</color></size>";
				this.ActiveFranchiseLabel.color = (flag ? new Color(0.62f, 1f, 0f) : new Color(0.7f, 0.7f, 0.7f));
			}
		}

		// Token: 0x040003BE RID: 958
		[Header("References")]
		[SerializeField]
		private TextMeshPro ActiveFranchiseLabel;

		// Token: 0x040003BF RID: 959
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x040003C0 RID: 960
		[SerializeField]
		private MeshRenderer Renderer;

		// Token: 0x040003C1 RID: 961
		[SerializeField]
		private MeshRenderer BackingRenderer;

		// Token: 0x040003C2 RID: 962
		[SerializeField]
		private VisualEffect Projector;

		// Token: 0x040003C3 RID: 963
		[Header("State")]
		private FranchiseCardSetView.ViewData Data;

		// Token: 0x040003C4 RID: 964
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x0200015E RID: 350
		public class UpdateView : IncrementalViewSystemBase<FranchiseCardSetView.ViewData>
		{
			// Token: 0x060003F1 RID: 1009 RVA: 0x00017330 File Offset: 0x00015530
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x000174BE File Offset: 0x000156BE
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = FranchiseCardSetView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x000174F4 File Offset: 0x000156F4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SFranchiseSelector>(),
					ComponentType.ReadOnly<CAvailableFranchises>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040003C5 RID: 965
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040003C6 RID: 966
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200015F RID: 351
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003F6 RID: 1014 RVA: 0x00017577 File Offset: 0x00015777
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked, [In] ref SFranchiseSelector selector, [In] ref DynamicBuffer<CAvailableFranchises> franchises)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked, in selector, in franchises);
				}

				// Token: 0x060003F7 RID: 1015 RVA: 0x00017598 File Offset: 0x00015798
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003F8 RID: 1016 RVA: 0x000175DC File Offset: 0x000157DC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked.For(i);
						ref SFranchiseSelector ptr2 = ref runtimes.runtime_selector.For(i);
						DynamicBuffer<CAvailableFranchises> dynamicBuffer = runtimes.runtime_franchises.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref ptr2, ref dynamicBuffer);
					}
				}

				// Token: 0x060003F9 RID: 1017 RVA: 0x00017675 File Offset: 0x00015875
				public void ScheduleTimeInitialize(FranchiseCardSetView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060003FA RID: 1018 RVA: 0x00017690 File Offset: 0x00015890
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040003C7 RID: 967
				public FranchiseCardSetView.UpdateView hostInstance;

				// Token: 0x040003C8 RID: 968
				private FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040003C9 RID: 969
				[NativeDisableUnsafePtrRestriction]
				private unsafe FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040003CA RID: 970
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000160 RID: 352
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003FB RID: 1019 RVA: 0x000176B4 File Offset: 0x000158B4
					public void ScheduleTimeInitialize(FranchiseCardSetView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_franchises.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003FC RID: 1020 RVA: 0x00017704 File Offset: 0x00015904
					public FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new FranchiseCardSetView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked = this.forParameter_linked.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_franchises = this.forParameter_franchises.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003CB RID: 971
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040003CC RID: 972
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040003CD RID: 973
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked;

					// Token: 0x040003CE RID: 974
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SFranchiseSelector> forParameter_selector;

					// Token: 0x040003CF RID: 975
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CAvailableFranchises> forParameter_franchises;

					// Token: 0x02000161 RID: 353
					public struct Runtimes
					{
						// Token: 0x040003D0 RID: 976
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040003D1 RID: 977
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040003D2 RID: 978
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked;

						// Token: 0x040003D3 RID: 979
						public LambdaParameterValueProvider_IComponentData<SFranchiseSelector>.Runtime runtime_selector;

						// Token: 0x040003D4 RID: 980
						public LambdaParameterValueProvider_DynamicBuffer<CAvailableFranchises>.Runtime runtime_franchises;
					}
				}
			}
		}

		// Token: 0x02000162 RID: 354
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<FranchiseCardSetView.ViewData>
		{
			// Token: 0x060003FD RID: 1021 RVA: 0x0001778A File Offset: 0x0001598A
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<FranchiseCardSetView>(false);
			}

			// Token: 0x060003FE RID: 1022 RVA: 0x00017794 File Offset: 0x00015994
			public bool IsChangedFrom(FranchiseCardSetView.ViewData check)
			{
				return !check.Cards.IsEquivalent(this.Cards) || this.Name != check.Name || this.FranchiseIndex != check.FranchiseIndex || this.FranchiseCount != check.FranchiseCount;
			}

			// Token: 0x040003D5 RID: 981
			[Key(0)]
			public string Name;

			// Token: 0x040003D6 RID: 982
			[Key(1)]
			public DataObjectList Cards;

			// Token: 0x040003D7 RID: 983
			[Key(2)]
			public int FranchiseIndex;

			// Token: 0x040003D8 RID: 984
			[Key(3)]
			public int FranchiseCount;
		}
	}
}
