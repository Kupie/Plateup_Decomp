using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000A1 RID: 161
	public class AbandonSavePopup : GenericChoicePopupManager
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000AC5E File Offset: 0x00008E5E
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.AbandonSave;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000AC64 File Offset: 0x00008E64
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, this.ManagedType, PopupLocation.Centre);
			base.CopyData<CLocationPopupRequest>(request, entity);
			return entity;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AC94 File Offset: 0x00008E94
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			AbandonSavePopup.<>c__DisplayClass3_0 CS$<>8__locals1 = default(AbandonSavePopup.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.Require<CLocationPopupRequest>(popup, out CS$<>8__locals1.request))
			{
				return true;
			}
			if (decision != GenericChoiceDecision.Accept)
			{
				return true;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0 <>c__DisplayClass_HandleDecision_LambdaJob = default(AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0);
			<>c__DisplayClass_HandleDecision_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>HandleDecision_LambdaJob0_entityQuery;
			this.<>HandleDecision_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_HandleDecision_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>HandleDecision_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_HandleDecision_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			Persistence.FullWorld.Clear(CS$<>8__locals1.request.Location.Slot);
			return true;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000AD88 File Offset: 0x00008F88
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>HandleDecision_LambdaJob0_entityQuery = AbandonSavePopup.<>GetEntityQuery_ForHandleDecision_LambdaJob0_From(this);
			this.<>HandleDecision_LambdaJob0_profilerMarker = new ProfilerMarker("HandleDecision_LambdaJob0");
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000ADAC File Offset: 0x00008FAC
		public static EntityQuery <>GetEntityQuery_ForHandleDecision_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CLocationChoice>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400017D RID: 381
		private EntityQuery <>HandleDecision_LambdaJob0_entityQuery;

		// Token: 0x0400017E RID: 382
		private ProfilerMarker <>HandleDecision_LambdaJob0_profilerMarker;

		// Token: 0x020000A3 RID: 163
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_HandleDecision_LambdaJob0
		{
			// Token: 0x060001BB RID: 443 RVA: 0x0000AE24 File Offset: 0x00009024
			internal void OriginalLambdaBody(Entity e, ref CLocationChoice choice)
			{
				if (choice.Slot != this.request.Location.Slot)
				{
					return;
				}
				choice.State = SaveState.Empty;
				SSelectedLocation sselectedLocation;
				if (!this.<>4__this.TryGetSingleton<SSelectedLocation>(out sselectedLocation) || !sselectedLocation.Valid)
				{
					this.<>4__this.Set<SSelectedLocation>(new SSelectedLocation
					{
						Valid = true,
						Selected = choice
					});
				}
				this.<>4__this.EntityManager.RemoveComponent<CRequiresGenericInputIndicator>(e);
				this.<>4__this.EntityManager.RemoveComponent<CHasIndicator>(e);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x0000AEBC File Offset: 0x000090BC
			public void ReadFromDisplayClass(ref AbandonSavePopup.<>c__DisplayClass3_0 displayClass)
			{
				this.request = displayClass.request;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060001BD RID: 445 RVA: 0x0000AED6 File Offset: 0x000090D6
			public void WriteToDisplayClass(ref AbandonSavePopup.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.request = this.request;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060001BF RID: 447 RVA: 0x0000AF04 File Offset: 0x00009104
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CLocationChoice clocationChoice2;
				CLocationChoice clocationChoice = ptr.runtime_choice.For(entity, out clocationChoice2);
				UnsafeUtility.AsRef<AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref clocationChoice);
				ptr.runtime_choice.WriteBack(entity, ref clocationChoice, ref clocationChoice2);
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x0000AF78 File Offset: 0x00009178
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x0000AFC1 File Offset: 0x000091C1
			public void ScheduleTimeInitialize(AbandonSavePopup componentSystem, ref AbandonSavePopup.<>c__DisplayClass3_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04000181 RID: 385
			public CLocationPopupRequest request;

			// Token: 0x04000182 RID: 386
			public AbandonSavePopup <>4__this;

			// Token: 0x04000183 RID: 387
			private AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000184 RID: 388
			[NativeDisableUnsafePtrRestriction]
			private unsafe AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000185 RID: 389
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.PerformLambda);

			// Token: 0x020000A4 RID: 164
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001C2 RID: 450 RVA: 0x0000AFCA File Offset: 0x000091CA
				public void ScheduleTimeInitialize(AbandonSavePopup componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_choice.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001C3 RID: 451 RVA: 0x0000AFE8 File Offset: 0x000091E8
				public AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AbandonSavePopup.<>c__DisplayClass_HandleDecision_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_choice = this.forParameter_choice.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000186 RID: 390
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000187 RID: 391
				private LambdaParameterValueProvider_IComponentData<CLocationChoice> forParameter_choice;

				// Token: 0x020000A5 RID: 165
				public struct Runtimes
				{
					// Token: 0x04000188 RID: 392
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000189 RID: 393
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400018A RID: 394
					public LambdaParameterValueProvider_IComponentData<CLocationChoice>.StructuralChangeRuntime runtime_choice;
				}
			}
		}
	}
}
