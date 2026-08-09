using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000038 RID: 56
	public class DictionaryInfo : Localisation
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00005094 File Offset: 0x00003294
		private void Add(DictionaryInfo other)
		{
			foreach (KeyValuePair<string, string> keyValuePair in other.Text)
			{
				this.Text[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000050FC File Offset: 0x000032FC
		private void CopyKeys(DictionaryInfo other, string value = "", bool confirm = false)
		{
			Debug.Log(value);
			if (!confirm)
			{
				return;
			}
			foreach (KeyValuePair<string, string> keyValuePair in other.Text)
			{
				this.Text[keyValuePair.Key] = value;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005168 File Offset: 0x00003368
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<string, string> keyValuePair in this.Text)
			{
				context.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000051D0 File Offset: 0x000033D0
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Text = new Dictionary<string, string>();
			context.GetAll(this.Text);
		}

		// Token: 0x04000148 RID: 328
		public Dictionary<string, string> Text;
	}
}
