using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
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
	// Token: 0x02000263 RID: 611
	[Serializable]
	public class MoneyPopupView : UpdatableObjectView<MoneyPopupView.ViewData>
	{
		// Token: 0x0600074D RID: 1869 RVA: 0x00023E53 File Offset: 0x00022053
		public override void Initialise()
		{
			base.Initialise();
			this.Animator.Update(0f);
			this.Animator.enabled = false;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00023E78 File Offset: 0x00022078
		private void Update()
		{
			if (this.Animator.GetCurrentAnimatorStateInfo(0).IsName("Destroy"))
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00003832 File Offset: 0x00001A32
		public override void Remove()
		{
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00023EAC File Offset: 0x000220AC
		protected override void UpdateData(MoneyPopupView.ViewData view_data)
		{
			if (view_data.Amount == 0)
			{
				return;
			}
			this.Animator.enabled = true;
			if (this.Bits != null)
			{
				this.Bits.SetActive(view_data.TwitchBits > 0);
				this.Coins.SetActive(view_data.TwitchBits <= 0);
				if (view_data.TwitchBits > 0)
				{
					Texture2D texture2D = null;
					Color color = default(Color);
					foreach (MoneyPopupView.BitIcon bitIcon in this.Icons)
					{
						if (bitIcon.Min > view_data.TwitchBits)
						{
							break;
						}
						texture2D = bitIcon.Texture;
						color = bitIcon.Color;
					}
					this.ValueBits.text = string.Format("{0}", view_data.TwitchBits);
					this.ValueBits.color = color;
					base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(MoneyPopupView.Image, texture2D);
				}
			}
			string text = ((view_data.Amount >= 0) ? "+" : "-");
			this.Value.text = string.Format("{0}{1}", text, view_data.Amount);
		}

		// Token: 0x040005D9 RID: 1497
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x040005DA RID: 1498
		[SerializeField]
		private TextMeshPro Value;

		// Token: 0x040005DB RID: 1499
		[SerializeField]
		private GameObject Coins;

		// Token: 0x040005DC RID: 1500
		[SerializeField]
		private GameObject Bits;

		// Token: 0x040005DD RID: 1501
		[SerializeField]
		private TextMeshPro ValueBits;

		// Token: 0x040005DE RID: 1502
		[SerializeField]
		private Renderer Renderer;

		// Token: 0x040005DF RID: 1503
		[SerializeField]
		[Header("Configuration")]
		public List<MoneyPopupView.BitIcon> Icons;

		// Token: 0x040005E0 RID: 1504
		[Header("State")]
		private MoneyPopupView.ViewData Data;

		// Token: 0x040005E1 RID: 1505
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x02000264 RID: 612
		public class UpdateMoneyPopupView : IncrementalViewSystemBase<MoneyPopupView.ViewData>
		{
			// Token: 0x06000753 RID: 1875 RVA: 0x0002401C File Offset: 0x0002221C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x000240E5 File Offset: 0x000222E5
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = MoneyPopupView.UpdateMoneyPopupView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000757 RID: 1879 RVA: 0x0002411C File Offset: 0x0002231C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CMoneyPopup>(),
					ComponentType.ReadOnly<CPosition>(),
					ComponentType.ReadOnly<CRequiresView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040005E2 RID: 1506
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040005E3 RID: 1507
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000265 RID: 613
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000758 RID: 1880 RVA: 0x000241AF File Offset: 0x000223AF
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CMoneyPopup change, [In] ref CPosition pos, [In] ref CRequiresView req)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in change, in pos, in req);
				}

				// Token: 0x06000759 RID: 1881 RVA: 0x000241D4 File Offset: 0x000223D4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600075A RID: 1882 RVA: 0x00024218 File Offset: 0x00022418
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_change.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_req.For(i));
					}
				}

				// Token: 0x0600075B RID: 1883 RVA: 0x000242B8 File Offset: 0x000224B8
				public void ScheduleTimeInitialize(MoneyPopupView.UpdateMoneyPopupView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600075C RID: 1884 RVA: 0x000242D0 File Offset: 0x000224D0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040005E4 RID: 1508
				public MoneyPopupView.UpdateMoneyPopupView hostInstance;

				// Token: 0x040005E5 RID: 1509
				private MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040005E6 RID: 1510
				[NativeDisableUnsafePtrRestriction]
				private unsafe MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040005E7 RID: 1511
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000266 RID: 614
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600075D RID: 1885 RVA: 0x000242F4 File Offset: 0x000224F4
					public void ScheduleTimeInitialize(MoneyPopupView.UpdateMoneyPopupView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_req.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600075E RID: 1886 RVA: 0x00024350 File Offset: 0x00022550
					public MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new MoneyPopupView.UpdateMoneyPopupView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_req = this.forParameter_req.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040005E8 RID: 1512
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040005E9 RID: 1513
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040005EA RID: 1514
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040005EB RID: 1515
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CMoneyPopup> forParameter_change;

					// Token: 0x040005EC RID: 1516
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

					// Token: 0x040005ED RID: 1517
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_req;

					// Token: 0x02000267 RID: 615
					public struct Runtimes
					{
						// Token: 0x040005EE RID: 1518
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040005EF RID: 1519
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040005F0 RID: 1520
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040005F1 RID: 1521
						public LambdaParameterValueProvider_IComponentData<CMoneyPopup>.Runtime runtime_change;

						// Token: 0x040005F2 RID: 1522
						public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

						// Token: 0x040005F3 RID: 1523
						public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_req;
					}
				}
			}
		}

		// Token: 0x02000268 RID: 616
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<MoneyPopupView.ViewData>
		{
			// Token: 0x0600075F RID: 1887 RVA: 0x000243EB File Offset: 0x000225EB
			public bool IsChangedFrom(MoneyPopupView.ViewData check)
			{
				return this.Amount != check.Amount || this.TwitchBits != check.TwitchBits;
			}

			// Token: 0x040005F4 RID: 1524
			[Key(0)]
			public int Amount;

			// Token: 0x040005F5 RID: 1525
			[Key(1)]
			public int TwitchBits;
		}

		// Token: 0x02000269 RID: 617
		[Serializable]
		public struct BitIcon
		{
			// Token: 0x040005F6 RID: 1526
			public int Min;

			// Token: 0x040005F7 RID: 1527
			public Texture2D Texture;

			// Token: 0x040005F8 RID: 1528
			public Color Color;
		}
	}
}
