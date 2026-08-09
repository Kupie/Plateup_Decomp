using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000BD RID: 189
	[UpdateBefore(typeof(ResetEffects))]
	[UpdateInGroup(typeof(EffectsGroup), OrderFirst = true)]
	public class TriggerEffectResetAtStart : GameSystemBase
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000B368 File Offset: 0x00009568
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SIsNightTime>() && !base.HasSingleton<SIsDayFirstUpdate>())
			{
				return;
			}
			if (base.HasSingleton<SRequireEffectUpdate>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SRequireEffectUpdate) });
			base.GetCommandBuffer(ECB.End).DestroyEntity(entity);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
