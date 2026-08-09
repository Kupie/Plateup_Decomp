using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005DD RID: 1501
	public class DecorationBonusSetElement : Element
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x0004A270 File Offset: 0x00048470
		public override Bounds BoundingBox
		{
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0004A288 File Offset: 0x00048488
		public void Set(DecorationType type)
		{
			int num = 0;
			for (int i = 1; i <= 3; i++)
			{
				this.SetModule(num++, type, i, 0);
			}
			this.ClearAfterIndex(num);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0004A2B8 File Offset: 0x000484B8
		public void Set(DecorationValues values, DecorationType themes)
		{
			int num = 0;
			foreach (DecorationType decorationType in DecorationValues.Types)
			{
				if (values[decorationType] > 0)
				{
					int num2 = values.GetBonusLevel(decorationType) + (themes.Contains(decorationType) ? 1 : 0);
					num2 = Mathf.Clamp(num2, 1, 3);
					for (int j = 1; j <= num2; j++)
					{
						this.SetModule(num++, decorationType, j, values[decorationType]);
					}
				}
			}
			this.ClearAfterIndex(num);
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0004A33C File Offset: 0x0004853C
		private void SetModule(int index, DecorationType type, int level, int progress)
		{
			DecorationBonusElement decorationBonusElement = this.ModuleAtIndex(index);
			DecorationBonus decorationBonus = DecorationValues.Bonus(type, level);
			decorationBonusElement.Set(this.Localisation[decorationBonus], type, progress, level * 3);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0004A370 File Offset: 0x00048570
		private void ClearAfterIndex(int index)
		{
			for (int i = index; i < this.Modules.Count; i++)
			{
				this.Modules[i].Destroy();
			}
			this.Modules.RemoveRange(index, this.Modules.Count - index);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0004A3C0 File Offset: 0x000485C0
		private DecorationBonusElement ModuleAtIndex(int index)
		{
			if (index < this.Modules.Count)
			{
				return this.Modules[index];
			}
			DecorationBonusElement decorationBonusElement = global::UnityEngine.Object.Instantiate<DecorationBonusElement>(this.Template);
			Transform transform = decorationBonusElement.transform;
			transform.parent = base.transform;
			transform.localScale = Vector3.one;
			transform.localRotation = Quaternion.identity;
			Bounds bounds = ((index > 0) ? this.Modules[index - 1].BoundingBox : new Bounds(this.StartOffset, Vector3.zero));
			transform.localPosition = bounds.center - new Vector3(0f, bounds.size.y + 0.2f, 0f);
			this.Modules.Add(decorationBonusElement);
			return decorationBonusElement;
		}

		// Token: 0x04000F47 RID: 3911
		public Vector3 StartOffset;

		// Token: 0x04000F48 RID: 3912
		public DecorationLocalisation Localisation;

		// Token: 0x04000F49 RID: 3913
		public DecorationBonusElement Template;

		// Token: 0x04000F4A RID: 3914
		[HideInInspector]
		public List<DecorationBonusElement> Modules = new List<DecorationBonusElement>();
	}
}
