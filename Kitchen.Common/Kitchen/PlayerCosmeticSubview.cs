using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200041A RID: 1050
	[Serializable]
	public class PlayerCosmeticSubview : UpdatableObjectView<PlayerCosmeticSubview.ViewData>
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x00035924 File Offset: 0x00033B24
		private void Start()
		{
			if (this.Defaults.Count != 0)
			{
				PlayerCosmeticSubview.ViewData viewData = default(PlayerCosmeticSubview.ViewData);
				viewData.Cosmetics = DataObjectList.FromList<PlayerCosmetic>(this.Defaults, (PlayerCosmetic c) => c.ID);
				this.UpdateData(viewData);
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00035980 File Offset: 0x00033B80
		public void SetCosmetic(PlayerCosmetic cosmetic)
		{
			this.UpdateData(new PlayerCosmeticSubview.ViewData
			{
				Cosmetics = new DataObjectList(cosmetic.ID)
			});
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000359AE File Offset: 0x00033BAE
		protected override void UpdateData(PlayerCosmeticSubview.ViewData view_data)
		{
			this.CleanAttachments(view_data);
			this.AddMissingAttachments(view_data);
			this.SetHatVisibility(view_data);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000359C8 File Offset: 0x00033BC8
		private void SetHatVisibility(PlayerCosmeticSubview.ViewData view_data)
		{
			bool flag = false;
			float num = 1f;
			bool flag2 = false;
			foreach (int num2 in view_data.Cosmetics)
			{
				PlayerCosmetic playerCosmetic;
				if (GameData.Main.TryGet<PlayerCosmetic>(num2, out playerCosmetic, false))
				{
					if (playerCosmetic.BlockHats)
					{
						flag = true;
					}
					if (Math.Abs(playerCosmetic.HeadSize - 1f) > 0.01f)
					{
						num = playerCosmetic.HeadSize;
					}
					flag2 |= playerCosmetic.HideBody;
				}
			}
			foreach (PlayerCosmeticSubview.AttachedCosmetic attachedCosmetic in this.AttachedCosmetics)
			{
				PlayerOutfitComponent component = attachedCosmetic.GameObject.GetComponent<PlayerOutfitComponent>();
				if (component && attachedCosmetic.Cosmetic.CosmeticType == CosmeticType.Outfit)
				{
					component.SetHatVisibility(!flag);
				}
			}
			this.BoneSource.renderingLayerMask = (flag2 ? 0U : uint.MaxValue);
			foreach (Transform transform in this.HideHeadBones)
			{
				transform.localScale = Vector3.one * num;
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00035B34 File Offset: 0x00033D34
		private void CleanAttachments(PlayerCosmeticSubview.ViewData view_data)
		{
			for (int i = this.AttachedCosmetics.Count - 1; i >= 0; i--)
			{
				PlayerCosmeticSubview.AttachedCosmetic attachedCosmetic = this.AttachedCosmetics[i];
				bool flag = false;
				using (DataObjectList.ItemComponentEnumerator enumerator = view_data.Cosmetics.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == attachedCosmetic.Cosmetic.ID)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this.RemoveAttachment(attachedCosmetic);
					this.AttachedCosmetics.RemoveAt(i);
				}
			}
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00035BD0 File Offset: 0x00033DD0
		private void AddMissingAttachments(PlayerCosmeticSubview.ViewData view_data)
		{
			foreach (int num in view_data.Cosmetics)
			{
				PlayerCosmetic playerCosmetic;
				if (GameData.Main.TryGet<PlayerCosmetic>(num, out playerCosmetic, false))
				{
					bool flag = false;
					using (List<PlayerCosmeticSubview.AttachedCosmetic>.Enumerator enumerator2 = this.AttachedCosmetics.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (!(enumerator2.Current.Cosmetic != playerCosmetic))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						this.AddAttachment(playerCosmetic);
					}
				}
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00035C88 File Offset: 0x00033E88
		private void RemoveAttachment(PlayerCosmeticSubview.AttachedCosmetic attachment)
		{
			GameObject gameObject = attachment.GameObject;
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00035CAC File Offset: 0x00033EAC
		private void AddAttachment(PlayerCosmetic cosmetic)
		{
			foreach (PlayerCosmeticSubview.AttachmentPoint attachmentPoint in this.AttachmentPoints)
			{
				if (cosmetic.CosmeticType == attachmentPoint.Type)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(cosmetic.Visual, attachmentPoint.Transform, false);
					PlayerOutfitComponent component = gameObject.GetComponent<PlayerOutfitComponent>();
					if (component)
					{
						component.SetupBones(this.BoneSource);
					}
					this.AttachedCosmetics.Add(new PlayerCosmeticSubview.AttachedCosmetic
					{
						Cosmetic = cosmetic,
						GameObject = gameObject
					});
				}
			}
		}

		// Token: 0x04000AEB RID: 2795
		[SerializeField]
		[Header("References")]
		private List<PlayerCosmetic> Defaults = new List<PlayerCosmetic>();

		// Token: 0x04000AEC RID: 2796
		[SerializeField]
		public SkinnedMeshRenderer BoneSource;

		// Token: 0x04000AED RID: 2797
		[SerializeField]
		private List<PlayerCosmeticSubview.AttachmentPoint> AttachmentPoints = new List<PlayerCosmeticSubview.AttachmentPoint>();

		// Token: 0x04000AEE RID: 2798
		[SerializeField]
		private List<PlayerCosmeticSubview.AttachedCosmetic> AttachedCosmetics = new List<PlayerCosmeticSubview.AttachedCosmetic>();

		// Token: 0x04000AEF RID: 2799
		[SerializeField]
		private List<Transform> HideHeadBones = new List<Transform>();

		// Token: 0x0200041B RID: 1051
		public class UpdateView : IncrementalViewSystemBase<PlayerCosmeticSubview.ViewData>
		{
			// Token: 0x06000BDB RID: 3035 RVA: 0x00035D90 File Offset: 0x00033F90
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000BDE RID: 3038 RVA: 0x00035E47 File Offset: 0x00034047
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlayerCosmeticSubview.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000BDF RID: 3039 RVA: 0x00035E7C File Offset: 0x0003407C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CPlayerCosmetics>(),
					ComponentType.ReadOnly<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000AF0 RID: 2800
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000AF1 RID: 2801
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200041C RID: 1052
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000BE0 RID: 3040 RVA: 0x00035EEF File Offset: 0x000340EF
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CPlayerCosmetics cosmetics, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref cosmetics, in linked_view);
				}

				// Token: 0x06000BE1 RID: 3041 RVA: 0x00035F0C File Offset: 0x0003410C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000BE2 RID: 3042 RVA: 0x00035F50 File Offset: 0x00034150
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_cosmetics.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x06000BE3 RID: 3043 RVA: 0x00035FD2 File Offset: 0x000341D2
				public void ScheduleTimeInitialize(PlayerCosmeticSubview.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000BE4 RID: 3044 RVA: 0x00035FEC File Offset: 0x000341EC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000AF2 RID: 2802
				public PlayerCosmeticSubview.UpdateView hostInstance;

				// Token: 0x04000AF3 RID: 2803
				private PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000AF4 RID: 2804
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000AF5 RID: 2805
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200041D RID: 1053
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000BE5 RID: 3045 RVA: 0x0003600D File Offset: 0x0003420D
					public void ScheduleTimeInitialize(PlayerCosmeticSubview.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000BE6 RID: 3046 RVA: 0x00036044 File Offset: 0x00034244
					public PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlayerCosmeticSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000AF6 RID: 2806
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000AF7 RID: 2807
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000AF8 RID: 2808
					private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

					// Token: 0x04000AF9 RID: 2809
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0200041E RID: 1054
					public struct Runtimes
					{
						// Token: 0x04000AFA RID: 2810
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000AFB RID: 2811
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000AFC RID: 2812
						public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;

						// Token: 0x04000AFD RID: 2813
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x0200041F RID: 1055
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerCosmeticSubview.ViewData>
		{
			// Token: 0x06000BE7 RID: 3047 RVA: 0x000360B5 File Offset: 0x000342B5
			public bool IsChangedFrom(PlayerCosmeticSubview.ViewData check)
			{
				return !this.Cosmetics.IsEquivalent(check.Cosmetics);
			}

			// Token: 0x06000BE8 RID: 3048 RVA: 0x000360CB File Offset: 0x000342CB
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlayerCosmeticSubview>(false);
			}

			// Token: 0x04000AFE RID: 2814
			[Key(0)]
			public DataObjectList Cosmetics;
		}

		// Token: 0x02000420 RID: 1056
		[Serializable]
		private struct AttachmentPoint
		{
			// Token: 0x04000AFF RID: 2815
			public CosmeticType Type;

			// Token: 0x04000B00 RID: 2816
			public Transform Transform;
		}

		// Token: 0x02000421 RID: 1057
		[Serializable]
		private struct AttachedCosmetic
		{
			// Token: 0x04000B01 RID: 2817
			public PlayerCosmetic Cosmetic;

			// Token: 0x04000B02 RID: 2818
			public GameObject GameObject;
		}
	}
}
