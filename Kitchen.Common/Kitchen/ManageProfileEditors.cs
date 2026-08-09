using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200019F RID: 415
	public class ManageProfileEditors : GenericSystemBase
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x000163E8 File Offset: 0x000145E8
		protected override void OnUpdate()
		{
			ManageProfileEditors.<>c__DisplayClass3_0 CS$<>8__locals1 = default(ManageProfileEditors.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001652C File Offset: 0x0001472C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManageProfileEditors.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = ManageProfileEditors.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001659C File Offset: 0x0001479C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<ManageProfileEditors.COpensProfileEditor>(),
				ComponentType.ReadWrite<CTriggerPlayerSpecificUI>(),
				ComponentType.ReadOnly<COwnedByPlayer>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<ManageProfileEditors.CHasProfileEditor>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00016654 File Offset: 0x00014854
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<ManageProfileEditors.CProfileEditor>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000490 RID: 1168
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000491 RID: 1169
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000492 RID: 1170
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000493 RID: 1171
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020001A0 RID: 416
		public struct CHasProfileEditor : IComponentData
		{
			// Token: 0x04000494 RID: 1172
			public Entity Editor;
		}

		// Token: 0x020001A1 RID: 417
		public struct CProfileEditor : IComponentData
		{
			// Token: 0x04000495 RID: 1173
			public Entity Trigger;

			// Token: 0x04000496 RID: 1174
			public int PlayerID;

			// Token: 0x04000497 RID: 1175
			public Entity Player;

			// Token: 0x04000498 RID: 1176
			public bool IsComplete;
		}

		// Token: 0x020001A2 RID: 418
		public struct COpensProfileEditor : IApplianceProperty, IAttachableProperty, IComponentData
		{
		}

		// Token: 0x020001A4 RID: 420
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000573 RID: 1395 RVA: 0x000166E0 File Offset: 0x000148E0
			internal void OriginalLambdaBody(Entity appliance, ref CTriggerPlayerSpecificUI interact, in COwnedByPlayer owner, in CPosition pos)
			{
				if (interact.IsTriggered)
				{
					if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(owner.Player))
					{
						return;
					}
					Entity entity = this.ecb.CreateEntity();
					this.ecb.AddComponent<CPosition>(entity, new CPosition(pos + new Vector3(-2f, 1f, 0f)));
					this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
					{
						ViewMode = ViewMode.WorldToScreen,
						Type = ViewType.ProfileEditor
					});
					this.ecb.AddComponent<ManageProfileEditors.CProfileEditor>(entity, new ManageProfileEditors.CProfileEditor
					{
						Trigger = appliance,
						PlayerID = this._ComponentDataFromEntity_CPlayer_0[owner.Player].ID,
						Player = owner.Player
					});
					this.ecb.AddComponent<ManageProfileEditors.CHasProfileEditor>(appliance, new ManageProfileEditors.CHasProfileEditor
					{
						Editor = entity
					});
					interact.IsTriggered = false;
				}
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x000167E1 File Offset: 0x000149E1
			public void ReadFromDisplayClass(ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000575 RID: 1397 RVA: 0x000167EF File Offset: 0x000149EF
			public void WriteToDisplayClass(ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000576 RID: 1398 RVA: 0x00016800 File Offset: 0x00014A00
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000577 RID: 1399 RVA: 0x00016844 File Offset: 0x00014A44
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_appliance.For(i), runtimes.runtime_interact.For(i), runtimes.runtime_owner.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000578 RID: 1400 RVA: 0x000168C6 File Offset: 0x00014AC6
			public void ScheduleTimeInitialize(ManageProfileEditors componentSystem, ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x06000579 RID: 1401 RVA: 0x000168EC File Offset: 0x00014AEC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400049B RID: 1179
			public EntityCommandBuffer ecb;

			// Token: 0x0400049C RID: 1180
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x0400049D RID: 1181
			private ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400049E RID: 1182
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400049F RID: 1183
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001A5 RID: 421
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600057A RID: 1402 RVA: 0x0001690D File Offset: 0x00014B0D
				public void ScheduleTimeInitialize(ManageProfileEditors componentSystem)
				{
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interact.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_owner.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600057B RID: 1403 RVA: 0x00016944 File Offset: 0x00014B44
				public ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interact = this.forParameter_interact.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_owner = this.forParameter_owner.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004A0 RID: 1184
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_appliance;

				// Token: 0x040004A1 RID: 1185
				private LambdaParameterValueProvider_IComponentData<CTriggerPlayerSpecificUI> forParameter_interact;

				// Token: 0x040004A2 RID: 1186
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<COwnedByPlayer> forParameter_owner;

				// Token: 0x040004A3 RID: 1187
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020001A6 RID: 422
				public struct Runtimes
				{
					// Token: 0x040004A4 RID: 1188
					public LambdaParameterValueProvider_Entity.Runtime runtime_appliance;

					// Token: 0x040004A5 RID: 1189
					public LambdaParameterValueProvider_IComponentData<CTriggerPlayerSpecificUI>.Runtime runtime_interact;

					// Token: 0x040004A6 RID: 1190
					public LambdaParameterValueProvider_IComponentData<COwnedByPlayer>.Runtime runtime_owner;

					// Token: 0x040004A7 RID: 1191
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}

		// Token: 0x020001A7 RID: 423
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600057C RID: 1404 RVA: 0x000169B4 File Offset: 0x00014BB4
			internal void OriginalLambdaBody(Entity editor, in ManageProfileEditors.CProfileEditor interact)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(interact.Player) || interact.IsComplete)
				{
					this.ecb.DestroyEntity(editor);
					if (this._ComponentDataFromEntity_CHasProfileEditor_1.HasComponent(interact.Trigger))
					{
						this.ecb.RemoveComponent<ManageProfileEditors.CHasProfileEditor>(interact.Trigger);
					}
				}
			}

			// Token: 0x0600057D RID: 1405 RVA: 0x00016A0E File Offset: 0x00014C0E
			public void ReadFromDisplayClass(ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600057E RID: 1406 RVA: 0x00016A1C File Offset: 0x00014C1C
			public void WriteToDisplayClass(ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600057F RID: 1407 RVA: 0x00016A2C File Offset: 0x00014C2C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000580 RID: 1408 RVA: 0x00016A70 File Offset: 0x00014C70
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_editor.For(i), runtimes.runtime_interact.For(i));
				}
			}

			// Token: 0x06000581 RID: 1409 RVA: 0x00016AD4 File Offset: 0x00014CD4
			public void ScheduleTimeInitialize(ManageProfileEditors componentSystem, ref ManageProfileEditors.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
				this._ComponentDataFromEntity_CHasProfileEditor_1 = componentSystem.GetComponentDataFromEntity<ManageProfileEditors.CHasProfileEditor>(true);
			}

			// Token: 0x06000582 RID: 1410 RVA: 0x00016B08 File Offset: 0x00014D08
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004A8 RID: 1192
			public EntityCommandBuffer ecb;

			// Token: 0x040004A9 RID: 1193
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040004AA RID: 1194
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<ManageProfileEditors.CHasProfileEditor> _ComponentDataFromEntity_CHasProfileEditor_1;

			// Token: 0x040004AB RID: 1195
			private ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004AC RID: 1196
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004AD RID: 1197
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001A8 RID: 424
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000583 RID: 1411 RVA: 0x00016B29 File Offset: 0x00014D29
				public void ScheduleTimeInitialize(ManageProfileEditors componentSystem)
				{
					this.forParameter_editor.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interact.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000584 RID: 1412 RVA: 0x00016B48 File Offset: 0x00014D48
				public ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageProfileEditors.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_editor = this.forParameter_editor.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interact = this.forParameter_interact.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004AE RID: 1198
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_editor;

				// Token: 0x040004AF RID: 1199
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<ManageProfileEditors.CProfileEditor> forParameter_interact;

				// Token: 0x020001A9 RID: 425
				public struct Runtimes
				{
					// Token: 0x040004B0 RID: 1200
					public LambdaParameterValueProvider_Entity.Runtime runtime_editor;

					// Token: 0x040004B1 RID: 1201
					public LambdaParameterValueProvider_IComponentData<ManageProfileEditors.CProfileEditor>.Runtime runtime_interact;
				}
			}
		}
	}
}
