using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000357 RID: 855
	public class SetShoes : InteractionSystem
	{
		// Token: 0x06000A0D RID: 2573 RVA: 0x0002C920 File Offset: 0x0002AB20
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<CPlayerCosmetics>(data.Interactor, out this.Cosmetics))
			{
				return false;
			}
			if (!base.Require<CShoeSelector>(data.Target, out this.Selector))
			{
				return false;
			}
			if (this.Selector.Available > -1)
			{
				this.IsReturningShoes = this.Cosmetics.Shoe == this.Selector.Shoe;
				if (this.Selector.Available == this.Selector.Max && this.IsReturningShoes)
				{
					return false;
				}
				if (this.Cosmetics.Shoe != PlayerShoe.None && !this.IsReturningShoes)
				{
					return false;
				}
				if (this.Selector.Available == 0 && !this.IsReturningShoes)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002C9D8 File Offset: 0x0002ABD8
		protected override void Perform(ref InteractionData data)
		{
			bool flag = this.Cosmetics.Shoe != this.Selector.Shoe;
			this.Cosmetics.Shoe = (flag ? this.Selector.Shoe : PlayerShoe.None);
			data.Context.Set<CPlayerCosmetics>(data.Interactor, this.Cosmetics);
			if (this.Selector.Available > -1)
			{
				this.Selector.Available = this.Selector.Available + (flag ? (-1) : 1);
				data.Context.Set<CShoeSelector>(data.Target, this.Selector);
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000910 RID: 2320
		private CPlayerCosmetics Cosmetics;

		// Token: 0x04000911 RID: 2321
		private CShoeSelector Selector;

		// Token: 0x04000912 RID: 2322
		private bool IsReturningShoes;
	}
}
