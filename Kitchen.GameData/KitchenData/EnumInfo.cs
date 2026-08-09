using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x0200003A RID: 58
	public class EnumInfo<T> : Localisation where T : Enum
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000052AC File Offset: 0x000034AC
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<T, string> keyValuePair in this.Name)
			{
				T key = keyValuePair.Key;
				context.Add(key.ToString(), keyValuePair.Value);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005324 File Offset: 0x00003524
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = new Dictionary<T, string>();
			foreach (T t in Enum.GetValues(typeof(T)).Cast<T>())
			{
				this.Name[t] = context.Get(t.ToString());
			}
		}

		// Token: 0x0400014C RID: 332
		public Dictionary<T, string> Name;
	}
}
