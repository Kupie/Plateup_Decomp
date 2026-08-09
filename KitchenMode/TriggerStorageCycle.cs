using System;

namespace Kitchen
{
	// Token: 0x02000287 RID: 647
	public class TriggerStorageCycle : ItemInteractionSystem
	{
		// Token: 0x06000716 RID: 1814 RVA: 0x0001D508 File Offset: 0x0001B708
		protected override bool IsPossible(ref InteractionData data)
		{
			CItemStorage citemStorage;
			return !base.Has<CPreventUse>(data.Target) && base.Require<CItemStorage>(data.Target, out citemStorage) && !citemStorage.PreventManualCycling;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0001D542 File Offset: 0x0001B742
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Add<CCycleItemStorage>(data.Target);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
