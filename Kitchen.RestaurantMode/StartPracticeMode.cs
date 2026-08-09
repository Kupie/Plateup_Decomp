using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017C RID: 380
	public class StartPracticeMode : ApplianceInteractionSystem
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x000164AC File Offset: 0x000146AC
		protected override void Initialise()
		{
			base.Initialise();
			this.CarriedAppliances = base.GetEntityQuery(new ComponentType[] { typeof(CHeldAppliance) });
			this.Popups = base.GetEntityQuery(new ComponentType[] { typeof(StartPracticePopup.CRequest) });
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001650F File Offset: 0x0001470F
		protected override bool BeforeRun()
		{
			this.ShouldPrompt = false;
			return this.Popups.IsEmpty;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00016523 File Offset: 0x00014723
		protected override void AfterRun()
		{
			base.AfterRun();
			if (this.ShouldPrompt)
			{
				base.Set<CRequestPracticeMode>();
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001653A File Offset: 0x0001473A
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.HasComponent<CTriggerPracticeMode>(data.Target);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001654D File Offset: 0x0001474D
		protected override void Perform(ref InteractionData data)
		{
			this.ShouldPrompt = true;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00016558 File Offset: 0x00014758
		protected override void OnUpdate()
		{
			base.OnUpdate();
			if (base.Has<CRequestPracticeMode>())
			{
				if (!base.HasSingleton<SStartDayWarnings>())
				{
					Debug.LogWarning("Has No Singleton SStartDayWarnings");
					return;
				}
				PopupType popupType = ((this._SingletonEntityQuery_SStartDayWarnings_42.GetSingleton<SStartDayWarnings>().PostUnopened.IsBlocking() || !this.CarriedAppliances.IsEmpty) ? PopupType.PracticeBlockedByParcelOrHolding : PopupType.EnterPracticeMode);
				base.PopupUtilities.RequestManagedPopup(popupType);
			}
			base.Clear<CRequestPracticeMode>();
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000165F4 File Offset: 0x000147F4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SStartDayWarnings_42 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SStartDayWarnings>() });
		}

		// Token: 0x0400038E RID: 910
		private bool ShouldPrompt;

		// Token: 0x0400038F RID: 911
		private EntityQuery CarriedAppliances;

		// Token: 0x04000390 RID: 912
		private EntityQuery Popups;

		// Token: 0x04000391 RID: 913
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SStartDayWarnings_42;
	}
}
