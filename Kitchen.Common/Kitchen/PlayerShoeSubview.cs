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
	// Token: 0x02000429 RID: 1065
	[Serializable]
	public class PlayerShoeSubview : UpdatableObjectView<PlayerShoeSubview.ViewData>
	{
		// Token: 0x06000C04 RID: 3076 RVA: 0x000369BC File Offset: 0x00034BBC
		protected override void UpdateData(PlayerShoeSubview.ViewData view_data)
		{
			if (!this.IsInitialised)
			{
				this.DefaultSpeed = this.PlayerView.Speed;
				this.DefaultMass = this.Rigidbody.mass;
				this.IsInitialised = true;
			}
			GameObject prefab = this.GetPrefab(view_data.Shoe);
			foreach (PlayerShoeSubview.ShoeTransform shoeTransform in this.Transforms)
			{
				this.DestroyChildren(shoeTransform.Transform);
				if (!(prefab == null))
				{
					global::UnityEngine.Object.Instantiate<GameObject>(prefab, shoeTransform.Transform).transform.Reset();
				}
			}
			float num = ((view_data.Shoe == PlayerShoe.WorkBoots) ? 1.5f : 1f);
			this.Rigidbody.mass = this.DefaultMass * num;
			this.PlayerView.Speed = this.DefaultSpeed * num;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00036AB0 File Offset: 0x00034CB0
		private void DestroyChildren(Transform t)
		{
			while (t.childCount > 0)
			{
				global::UnityEngine.Object.DestroyImmediate(t.GetChild(0).gameObject);
			}
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00036AD0 File Offset: 0x00034CD0
		private GameObject GetPrefab(PlayerShoe shoe)
		{
			foreach (PlayerShoeSubview.ShoePrefab shoePrefab in this.Prefabs)
			{
				if (shoePrefab.Shoe == shoe)
				{
					return shoePrefab.Prefab;
				}
			}
			return null;
		}

		// Token: 0x04000B27 RID: 2855
		[SerializeField]
		[Header("References")]
		private List<PlayerShoeSubview.ShoeTransform> Transforms = new List<PlayerShoeSubview.ShoeTransform>();

		// Token: 0x04000B28 RID: 2856
		[SerializeField]
		private List<PlayerShoeSubview.ShoePrefab> Prefabs = new List<PlayerShoeSubview.ShoePrefab>();

		// Token: 0x04000B29 RID: 2857
		[SerializeField]
		private Rigidbody Rigidbody;

		// Token: 0x04000B2A RID: 2858
		[SerializeField]
		private PlayerView PlayerView;

		// Token: 0x04000B2B RID: 2859
		[Header("State")]
		private GameObject Container;

		// Token: 0x04000B2C RID: 2860
		private float DefaultSpeed;

		// Token: 0x04000B2D RID: 2861
		private float DefaultMass;

		// Token: 0x04000B2E RID: 2862
		private bool IsInitialised;

		// Token: 0x0200042A RID: 1066
		public class UpdateView : IncrementalViewSystemBase<PlayerShoeSubview.ViewData>
		{
			// Token: 0x06000C08 RID: 3080 RVA: 0x00036B54 File Offset: 0x00034D54
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000C0B RID: 3083 RVA: 0x00036C0B File Offset: 0x00034E0B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlayerShoeSubview.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000C0C RID: 3084 RVA: 0x00036C40 File Offset: 0x00034E40
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CPlayerCosmetics>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000B2F RID: 2863
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000B30 RID: 2864
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200042B RID: 1067
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000C0D RID: 3085 RVA: 0x00036CB3 File Offset: 0x00034EB3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CPlayerCosmetics cosmetics)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in cosmetics);
				}

				// Token: 0x06000C0E RID: 3086 RVA: 0x00036CD0 File Offset: 0x00034ED0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000C0F RID: 3087 RVA: 0x00036D14 File Offset: 0x00034F14
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_cosmetics.For(i));
					}
				}

				// Token: 0x06000C10 RID: 3088 RVA: 0x00036D96 File Offset: 0x00034F96
				public void ScheduleTimeInitialize(PlayerShoeSubview.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000C11 RID: 3089 RVA: 0x00036DB0 File Offset: 0x00034FB0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000B31 RID: 2865
				public PlayerShoeSubview.UpdateView hostInstance;

				// Token: 0x04000B32 RID: 2866
				private PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000B33 RID: 2867
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000B34 RID: 2868
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200042C RID: 1068
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000C12 RID: 3090 RVA: 0x00036DD1 File Offset: 0x00034FD1
					public void ScheduleTimeInitialize(PlayerShoeSubview.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000C13 RID: 3091 RVA: 0x00036E08 File Offset: 0x00035008
					public PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlayerShoeSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000B35 RID: 2869
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000B36 RID: 2870
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000B37 RID: 2871
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000B38 RID: 2872
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

					// Token: 0x0200042D RID: 1069
					public struct Runtimes
					{
						// Token: 0x04000B39 RID: 2873
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000B3A RID: 2874
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000B3B RID: 2875
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000B3C RID: 2876
						public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
					}
				}
			}
		}

		// Token: 0x0200042E RID: 1070
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerShoeSubview.ViewData>
		{
			// Token: 0x06000C14 RID: 3092 RVA: 0x00036E79 File Offset: 0x00035079
			public bool IsChangedFrom(PlayerShoeSubview.ViewData check)
			{
				return this.Shoe != check.Shoe;
			}

			// Token: 0x06000C15 RID: 3093 RVA: 0x00036E8C File Offset: 0x0003508C
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlayerShoeSubview>(false);
			}

			// Token: 0x04000B3D RID: 2877
			[Key(0)]
			public PlayerShoe Shoe;
		}

		// Token: 0x0200042F RID: 1071
		[Serializable]
		private struct ShoeTransform
		{
			// Token: 0x04000B3E RID: 2878
			public Transform Transform;
		}

		// Token: 0x02000430 RID: 1072
		[Serializable]
		private struct ShoePrefab
		{
			// Token: 0x04000B3F RID: 2879
			public PlayerShoe Shoe;

			// Token: 0x04000B40 RID: 2880
			public GameObject Prefab;
		}
	}
}
