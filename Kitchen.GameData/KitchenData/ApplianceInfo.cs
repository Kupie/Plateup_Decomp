using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000033 RID: 51
	public class ApplianceInfo : Localisation
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00004B0A File Offset: 0x00002D0A
		public void OnEnable()
		{
			if (this.Sections == null)
			{
				this.Sections = new List<Appliance.Section>();
			}
			if (this.Tags == null)
			{
				this.Tags = new List<string>();
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004B34 File Offset: 0x00002D34
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			context.Add("NAME", this.Name);
			context.Add("DESCRIPTION", this.Description);
			for (int i = 0; i < this.Sections.Count; i++)
			{
				Appliance.Section section = this.Sections[i];
				context.Add(string.Format("SECTION/{0}/TITLE", i), section.Title);
				context.Add(string.Format("SECTION/{0}/DESCRIPTION", i), section.Description);
				context.Add(string.Format("SECTION/{0}/RANGE", i), section.RangeDescription);
			}
			for (int j = 0; j < this.Tags.Count; j++)
			{
				string text = this.Tags[j];
				context.Add(string.Format("TAG/{0}", j), text);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004C1C File Offset: 0x00002E1C
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Name = context.Get("NAME");
			this.Description = context.Get("DESCRIPTION");
			int maxSubKeys = context.GetMaxSubKeys("SECTION");
			this.Sections = new List<Appliance.Section>();
			for (int i = 0; i < maxSubKeys; i++)
			{
				this.Sections.Add(new Appliance.Section
				{
					Title = context.Get(string.Format("SECTION/{0}/TITLE", i)),
					Description = context.Get(string.Format("SECTION/{0}/DESCRIPTION", i)),
					RangeDescription = context.Get(string.Format("SECTION/{0}/RANGE", i))
				});
			}
			int maxSubKeys2 = context.GetMaxSubKeys("TAG");
			this.Tags = new List<string>();
			for (int j = 0; j < maxSubKeys2; j++)
			{
				this.Tags.Add(context.Get(string.Format("TAG/{0}", j)));
			}
		}

		// Token: 0x0400013E RID: 318
		public string Name;

		// Token: 0x0400013F RID: 319
		[TextArea]
		public string Description;

		// Token: 0x04000140 RID: 320
		public List<Appliance.Section> Sections;

		// Token: 0x04000141 RID: 321
		public List<string> Tags;
	}
}
