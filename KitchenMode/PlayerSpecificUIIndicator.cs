using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A8 RID: 1448
	public abstract class PlayerSpecificUIIndicator<TAppProperty, TUIInfo> : IndicatorManager where TAppProperty : struct, IComponentData, IPlayerSpecificUISource where TUIInfo : struct, IComponentData, IPlayerSpecificUI
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00044D0D File Offset: 0x00042F0D
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.CostumeChangeInfo;
			}
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x00044F87 File Offset: 0x00043187
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[]
			{
				typeof(TAppProperty),
				typeof(CPosition)
			});
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00003F02 File Offset: 0x00002102
		protected virtual bool CheckIfIndicatorShouldBeCreated(Entity trigger)
		{
			return true;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00044FC4 File Offset: 0x000431C4
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			CHasIndicator chasIndicator;
			if (base.Require<CHasIndicator>(candidate, out chasIndicator))
			{
				CTriggerPlayerSpecificUI ctriggerPlayerSpecificUI;
				if (base.Require<CTriggerPlayerSpecificUI>(candidate, out ctriggerPlayerSpecificUI) && ctriggerPlayerSpecificUI.IsTriggered)
				{
					base.Set<CTriggerPlayerSpecificUI>(candidate, ctriggerPlayerSpecificUI.Reset());
				}
				TUIInfo tuiinfo;
				return base.Require<TUIInfo>(chasIndicator.Indicator, out tuiinfo) && base.Has<CPlayer>(tuiinfo.PlayerEntity) && !this.ShouldDismiss(tuiinfo);
			}
			if (!base.Has<CPosition>(candidate))
			{
				return false;
			}
			CTriggerPlayerSpecificUI ctriggerPlayerSpecificUI2;
			if (!base.Require<CTriggerPlayerSpecificUI>(candidate, out ctriggerPlayerSpecificUI2))
			{
				return false;
			}
			CPlayer cplayer;
			if (!base.Require<CPlayer>(ctriggerPlayerSpecificUI2.TriggerEntity, out cplayer))
			{
				return false;
			}
			if (!this.CheckIfIndicatorShouldBeCreated(ctriggerPlayerSpecificUI2.TriggerEntity))
			{
				base.Set<CTriggerPlayerSpecificUI>(candidate, ctriggerPlayerSpecificUI2.Reset());
				return false;
			}
			return ctriggerPlayerSpecificUI2.IsTriggered;
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00045084 File Offset: 0x00043284
		protected override Entity CreateIndicator(Entity source)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(source, out cposition))
			{
				return default(Entity);
			}
			TAppProperty tappProperty;
			if (!base.Require<TAppProperty>(source, out tappProperty))
			{
				return default(Entity);
			}
			CTriggerPlayerSpecificUI ctriggerPlayerSpecificUI;
			if (!base.Require<CTriggerPlayerSpecificUI>(source, out ctriggerPlayerSpecificUI))
			{
				return default(Entity);
			}
			CPlayer cplayer;
			if (!base.Require<CPlayer>(ctriggerPlayerSpecificUI.TriggerEntity, out cplayer))
			{
				return default(Entity);
			}
			Entity entity = base.CreateIndicator(source);
			base.Set<CTriggerPlayerSpecificUI>(source, ctriggerPlayerSpecificUI.Reset());
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(cposition + tappProperty.DrawLocation));
			base.EntityManager.AddComponentData<TUIInfo>(entity, this.GetInfo(source, tappProperty, ctriggerPlayerSpecificUI, cplayer));
			return entity;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00045152 File Offset: 0x00043352
		protected virtual bool ShouldDismiss(TUIInfo info)
		{
			return info.IsComplete;
		}

		// Token: 0x06001053 RID: 4179
		protected abstract TUIInfo GetInfo(Entity source, TAppProperty selector, CTriggerPlayerSpecificUI trigger, CPlayer player);

		// Token: 0x06001055 RID: 4181 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
