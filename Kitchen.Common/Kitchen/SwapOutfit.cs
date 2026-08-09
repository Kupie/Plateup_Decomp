using System;

namespace Kitchen
{
	// Token: 0x02000358 RID: 856
	public class SwapOutfit : ItemInteractionSystem
	{
		// Token: 0x06000A11 RID: 2577 RVA: 0x0002CA70 File Offset: 0x0002AC70
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<COutfitSelector>(data.Target, out this.Selector) && (!base.HasComponent<COwnedByPlayer>(data.Target) || !(base.GetComponent<COwnedByPlayer>(data.Target).Player != data.Interactor)) && base.Require<CPlayerCosmetics>(data.Interactor, out this.Cosmetics);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0002CAD8 File Offset: 0x0002ACD8
		protected override void Perform(ref InteractionData data)
		{
			this.Selector.OutfitID = this.Selector.Next().OutfitID;
			base.SetComponent<COutfitSelector>(data.Target, this.Selector);
			this.Cosmetics.OutfitID = this.Selector.OutfitID;
			base.SetComponent<CPlayerCosmetics>(data.Interactor, this.Cosmetics);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002CB42 File Offset: 0x0002AD42
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000913 RID: 2323
		private COutfitSelector Selector;

		// Token: 0x04000914 RID: 2324
		private CPlayerCosmetics Cosmetics;
	}
}
