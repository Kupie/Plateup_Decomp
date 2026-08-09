using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x0200003B RID: 59
	public class EnumBasicInfo<T> : Localisation where T : Enum
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000053B4 File Offset: 0x000035B4
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<T, GenericLocalisationStruct> keyValuePair in this.Text)
			{
				T t = keyValuePair.Key;
				context.Add(t.ToString() + "/NAME", keyValuePair.Value.Name);
				t = keyValuePair.Key;
				context.Add(t.ToString() + "/DESCRIPTION", keyValuePair.Value.Description);
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000546C File Offset: 0x0000366C
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Text = new Dictionary<T, GenericLocalisationStruct>();
			foreach (T t in Enum.GetValues(typeof(T)).Cast<T>())
			{
				this.Text.Add(t, new GenericLocalisationStruct
				{
					Name = context.Get(t.ToString() + "/NAME"),
					Description = context.Get(t.ToString() + "/DESCRIPTION")
				});
			}
		}

		// Token: 0x0400014D RID: 333
		public Dictionary<T, GenericLocalisationStruct> Text;
	}
}
