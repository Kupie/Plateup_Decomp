using System;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules.Data
{
	// Token: 0x02000644 RID: 1604
	[CreateAssetMenu(fileName = "Game Credit", menuName = "Kitchen/Credit")]
	public class GameCredit : KitchenObject
	{
		// Token: 0x06001419 RID: 5145 RVA: 0x00051977 File Offset: 0x0004FB77
		private void FromName()
		{
			this.Name = base.name;
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00051988 File Offset: 0x0004FB88
		private void GuessNameParts()
		{
			string[] array = this.Name.Split(new char[] { ' ' });
			this.FirstName = array[0];
			this.SecondName = this.Name.Substring(this.FirstName.Length + 1);
		}

		// Token: 0x040010AD RID: 4269
		public string Icon;

		// Token: 0x040010AE RID: 4270
		[Multiline]
		public string Title;

		// Token: 0x040010AF RID: 4271
		[Multiline]
		public string Name;

		// Token: 0x040010B0 RID: 4272
		public string FirstName;

		// Token: 0x040010B1 RID: 4273
		public string SecondName;

		// Token: 0x040010B2 RID: 4274
		[Multiline]
		public string Affiliation;

		// Token: 0x040010B3 RID: 4275
		public Color Colour;
	}
}
