using System;

namespace Kitchen
{
	// Token: 0x02000050 RID: 80
	public class ActivatePlayerSpecificUIIndicators : InteractionSystem
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000031F0 File Offset: 0x000013F0
		protected override bool ShouldAct(ref InteractionData data)
		{
			if (!base.Require<CTriggerPlayerSpecificUI>(data.Target, out this.Editor))
			{
				return false;
			}
			bool flag = data.Attempt.Type == InteractionType.Grab;
			bool flag2 = base.ShouldAct(ref data);
			return this.Editor.UseGrab == flag && flag2;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000323C File Offset: 0x0000143C
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CTriggerPlayerSpecificUI>(data.Target, out this.Editor) && (!base.Require<COwnedByPlayer>(data.Target, out this.OwnedByPlayer) || !(this.OwnedByPlayer.Player != data.Interactor));
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000328E File Offset: 0x0000148E
		protected override void Perform(ref InteractionData data)
		{
			this.Editor.IsTriggered = true;
			this.Editor.TriggerEntity = data.Interactor;
			base.SetComponent<CTriggerPlayerSpecificUI>(data.Target, this.Editor);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000061 RID: 97
		private CTriggerPlayerSpecificUI Editor;

		// Token: 0x04000062 RID: 98
		private COwnedByPlayer OwnedByPlayer;
	}
}
