using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E6 RID: 1510
	public class AchievementElement : Element
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0004AD11 File Offset: 0x00048F11
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, this.Panel.transform.localScale);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0004AD34 File Offset: 0x00048F34
		public void SetAchievement(string data, bool show_as_locked = false)
		{
			this.Achievement = data;
			this.Name.text = GameData.Main.GlobalLocalisation.GetAchievementName(data);
			this.Description.text = (show_as_locked ? GameData.Main.GlobalLocalisation.GetAchievementDescriptionLocked(data) : GameData.Main.GlobalLocalisation.GetAchievementDescription(data));
			this.Panel.SetColour(show_as_locked ? this.LockedColor : this.UnlockedColor);
		}

		// Token: 0x04000F6E RID: 3950
		public string Achievement;

		// Token: 0x04000F6F RID: 3951
		public PanelElement Panel;

		// Token: 0x04000F70 RID: 3952
		public TextMeshPro Name;

		// Token: 0x04000F71 RID: 3953
		public TextMeshPro Description;

		// Token: 0x04000F72 RID: 3954
		public Color LockedColor;

		// Token: 0x04000F73 RID: 3955
		public Color UnlockedColor;
	}
}
