using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x02000037 RID: 55
	public class DecorationBonusInfo : Localisation
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public void CopyKeys(DecorationBonusInfo other, bool confirm = false)
		{
			this.Icons = new Dictionary<DecorationType, string>();
			this.Text = new Dictionary<DecorationBonus, string>();
			foreach (KeyValuePair<DecorationType, string> keyValuePair in other.Icons)
			{
				this.Icons[keyValuePair.Key] = "XXX";
			}
			foreach (KeyValuePair<DecorationBonus, string> keyValuePair2 in other.Text)
			{
				this.Text[keyValuePair2.Key] = "XXX";
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004EC4 File Offset: 0x000030C4
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<DecorationType, string> keyValuePair in this.Icons)
			{
				context.Add(keyValuePair.Key.ToString(), keyValuePair.Value);
			}
			foreach (KeyValuePair<DecorationBonus, string> keyValuePair2 in this.Text)
			{
				context.Add(keyValuePair2.Key.ToString(), keyValuePair2.Value);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004F98 File Offset: 0x00003198
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Icons = new Dictionary<DecorationType, string>();
			this.Text = new Dictionary<DecorationBonus, string>();
			foreach (DecorationType decorationType in Enum.GetValues(typeof(DecorationType)).Cast<DecorationType>())
			{
				this.Icons[decorationType] = context.Get(decorationType.ToString());
			}
			foreach (DecorationBonus decorationBonus in Enum.GetValues(typeof(DecorationBonus)).Cast<DecorationBonus>())
			{
				this.Text[decorationBonus] = context.Get(decorationBonus.ToString());
			}
		}

		// Token: 0x04000146 RID: 326
		public Dictionary<DecorationType, string> Icons;

		// Token: 0x04000147 RID: 327
		public Dictionary<DecorationBonus, string> Text;
	}
}
