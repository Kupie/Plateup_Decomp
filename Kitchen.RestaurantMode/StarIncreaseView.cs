using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using JetBrains.Annotations;
using Kitchen.Components;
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
	// Token: 0x020001E8 RID: 488
	public class StarIncreaseView : BaseDismissableView<StarIncreaseView.ViewData, StarIncreaseView.ResponseData>
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001D661 File Offset: 0x0001B861
		[UsedImplicitly]
		private void PlaySparkle()
		{
			if (this.Sound != null)
			{
				this.Sound.Play();
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001D67C File Offset: 0x0001B87C
		public override void Initialise()
		{
			base.Initialise();
			this.GracePeriod = this.PopupGracePeriod;
			this.Animator.Update(0f);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		private void Start()
		{
			ViewStateCommunicator.Main.AddPopup(this);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0000F6B5 File Offset: 0x0000D8B5
		protected override void OnDestroy()
		{
			base.OnDestroy();
			ViewStateCommunicator.Main.RemovePopup(this);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
		protected override void UpdateData(StarIncreaseView.ViewData view_data)
		{
			if (view_data.StarCount != this.StarCount)
			{
				this.CreationTime = Time.realtimeSinceStartup;
				this.StarCount = view_data.StarCount;
				StringBuilder stringBuilder = new StringBuilder(7);
				for (int i = 0; i < 5; i++)
				{
					if (i == this.StarCount - 1)
					{
						stringBuilder.Append("<color=black>");
					}
					stringBuilder.Append('V');
				}
				stringBuilder.Append("</color>");
				this.OldStars.text = stringBuilder.ToString();
				Vector3 localPosition = this.NewStar.rectTransform.localPosition;
				localPosition.x = (float)(this.StarCount - 3) * 1.125f;
				this.NewStar.rectTransform.localPosition = localPosition;
				this.Animator.Play("Entry");
			}
			base.CheckForDismissal(view_data.Inputs);
		}

		// Token: 0x04000495 RID: 1173
		[Header("Configuration")]
		[SerializeField]
		public float PopupGracePeriod = 3f;

		// Token: 0x04000496 RID: 1174
		[SerializeField]
		[Header("References")]
		private TextMeshPro OldStars;

		// Token: 0x04000497 RID: 1175
		[SerializeField]
		private TextMeshPro NewStar;

		// Token: 0x04000498 RID: 1176
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000499 RID: 1177
		[SerializeField]
		private SoundSource Sound;

		// Token: 0x0400049A RID: 1178
		[Header("State")]
		private int StarCount;

		// Token: 0x020001E9 RID: 489
		public class UpdateView : ResponsiveViewSystemBase<StarIncreaseView.ViewData, StarIncreaseView.ResponseData>
		{
			// Token: 0x060005DE RID: 1502 RVA: 0x0001D78C File Offset: 0x0001B98C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060005E1 RID: 1505 RVA: 0x0001D8A1 File Offset: 0x0001BAA1
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = StarIncreaseView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060005E2 RID: 1506 RVA: 0x0001D8D8 File Offset: 0x0001BAD8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CStarIncreasePopup>(),
					ComponentType.ReadWrite<CPopup>(),
					ComponentType.ReadOnly<CCapturedUserInput>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400049B RID: 1179
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400049C RID: 1180
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001EB RID: 491
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060005E5 RID: 1509 RVA: 0x0001D974 File Offset: 0x0001BB74
				public void OriginalLambdaBody(Entity entity, ref CStarIncreasePopup info, ref CPopup dismiss, [In] ref CLinkedView linked_view, [In] ref DynamicBuffer<CCapturedUserInput> input_users)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, ref info, ref dismiss, in linked_view, in input_users);
				}

				// Token: 0x060005E6 RID: 1510 RVA: 0x0001D998 File Offset: 0x0001BB98
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060005E7 RID: 1511 RVA: 0x0001D9DC File Offset: 0x0001BBDC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						ref CStarIncreasePopup ptr = ref runtimes.runtime_info.For(i);
						ref CPopup ptr2 = ref runtimes.runtime_dismiss.For(i);
						ref CLinkedView ptr3 = ref runtimes.runtime_linked_view.For(i);
						DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_input_users.For(i);
						this.OriginalLambdaBody(entity, ref ptr, ref ptr2, ref ptr3, ref dynamicBuffer);
					}
				}

				// Token: 0x060005E8 RID: 1512 RVA: 0x0001DA75 File Offset: 0x0001BC75
				public void ScheduleTimeInitialize(StarIncreaseView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060005E9 RID: 1513 RVA: 0x0001DA90 File Offset: 0x0001BC90
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400049E RID: 1182
				public StarIncreaseView.UpdateView hostInstance;

				// Token: 0x0400049F RID: 1183
				private StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040004A0 RID: 1184
				[NativeDisableUnsafePtrRestriction]
				private unsafe StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040004A1 RID: 1185
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001EC RID: 492
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060005EA RID: 1514 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
					public void ScheduleTimeInitialize(StarIncreaseView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_dismiss.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_input_users.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060005EB RID: 1515 RVA: 0x0001DB04 File Offset: 0x0001BD04
					public StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new StarIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_dismiss = this.forParameter_dismiss.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_input_users = this.forParameter_input_users.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040004A2 RID: 1186
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040004A3 RID: 1187
					private LambdaParameterValueProvider_IComponentData<CStarIncreasePopup> forParameter_info;

					// Token: 0x040004A4 RID: 1188
					private LambdaParameterValueProvider_IComponentData<CPopup> forParameter_dismiss;

					// Token: 0x040004A5 RID: 1189
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040004A6 RID: 1190
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_input_users;

					// Token: 0x020001ED RID: 493
					public struct Runtimes
					{
						// Token: 0x040004A7 RID: 1191
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040004A8 RID: 1192
						public LambdaParameterValueProvider_IComponentData<CStarIncreasePopup>.Runtime runtime_info;

						// Token: 0x040004A9 RID: 1193
						public LambdaParameterValueProvider_IComponentData<CPopup>.Runtime runtime_dismiss;

						// Token: 0x040004AA RID: 1194
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040004AB RID: 1195
						public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_input_users;
					}
				}
			}
		}

		// Token: 0x020001EE RID: 494
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<StarIncreaseView.ViewData>
		{
			// Token: 0x060005EC RID: 1516 RVA: 0x0000F560 File Offset: 0x0000D760
			public bool IsChangedFrom(StarIncreaseView.ViewData check)
			{
				return true;
			}

			// Token: 0x040004AC RID: 1196
			[Key(0)]
			public List<PlayerInputData> Inputs;

			// Token: 0x040004AD RID: 1197
			[Key(1)]
			public int StarCount;
		}

		// Token: 0x020001EF RID: 495
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001DB88 File Offset: 0x0001BD88
			// (set) Token: 0x060005EE RID: 1518 RVA: 0x0001DB90 File Offset: 0x0001BD90
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}
	}
}
