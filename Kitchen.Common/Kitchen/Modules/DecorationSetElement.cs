using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005DE RID: 1502
	public class DecorationSetElement : Element
	{
		// Token: 0x060011F9 RID: 4601 RVA: 0x0004A498 File Offset: 0x00048698
		public void SetRange(string text)
		{
			if (this.Range == null)
			{
				return;
			}
			this.Range.text = text;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x0004A4B8 File Offset: 0x000486B8
		public void SetValues(DecorationValues values)
		{
			if (this.Container != null)
			{
				global::UnityEngine.Object.Destroy(this.Container);
			}
			this.Bounds = default(Bounds);
			this.Container = new GameObject();
			this.Container.transform.parent = base.transform;
			this.Container.transform.localPosition = Vector3.zero;
			this.Container.transform.localRotation = Quaternion.identity;
			this.Container.transform.localScale = Vector3.one;
			Vector3 vector = this.Base;
			foreach (object obj in Enum.GetValues(typeof(DecorationType)))
			{
				DecorationType decorationType = (DecorationType)obj;
				if (this.PrefabDrawMode != DecorationSetElement.DrawMode.Number)
				{
					int bonusLevel = values.GetBonusLevel(decorationType);
					for (int i = 0; i <= bonusLevel; i++)
					{
						if ((i > 0 && this.PrefabDrawMode == DecorationSetElement.DrawMode.Info) || (i == bonusLevel && this.PrefabDrawMode != DecorationSetElement.DrawMode.Info))
						{
							int num = ((i == bonusLevel) ? values.GetPartialLevel(decorationType) : 0);
							if (num > 0 || i > 0)
							{
								Element element = this.CreateModule(decorationType, i, (this.PrefabDrawMode == DecorationSetElement.DrawMode.Info) ? 0 : num, vector);
								Vector3 vector2 = (this.DrawHorizontal ? (Vector3.right * element.BoundingBox.size.x) : (Vector3.back * element.BoundingBox.size.y));
								vector += vector2 + this.Padding;
								this.Bounds.Encapsulate(element.BoundingBox);
							}
						}
					}
				}
				else
				{
					int num2 = values[decorationType];
					if (num2 != 0)
					{
						Element element2 = this.CreateModule(decorationType, 0, num2, vector);
						Vector3 vector3 = (this.DrawHorizontal ? (Vector3.right * element2.BoundingBox.size.x) : (Vector3.back * element2.BoundingBox.size.y));
						vector += vector3 + this.Padding;
						this.Bounds.Encapsulate(element2.BoundingBox);
					}
				}
			}
			if (this.Centre)
			{
				this.Container.transform.localPosition = -this.Bounds.center;
			}
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x0004A764 File Offset: 0x00048964
		private Element CreateModule(DecorationType type, int count, int partial, Vector3 position)
		{
			DecorationValueElement decorationValueElement;
			switch (this.PrefabDrawMode)
			{
			case DecorationSetElement.DrawMode.Normal:
				decorationValueElement = this.Prefab;
				break;
			case DecorationSetElement.DrawMode.Info:
				decorationValueElement = this.PrefabWithInfo;
				break;
			case DecorationSetElement.DrawMode.Number:
				decorationValueElement = this.PrefabNumbered;
				break;
			default:
				decorationValueElement = this.Prefab;
				break;
			}
			DecorationValueElement decorationValueElement2 = global::UnityEngine.Object.Instantiate<DecorationValueElement>(decorationValueElement, this.Container.transform, true);
			decorationValueElement2.Set(type, count, partial, this.DrawSigns);
			Transform transform = decorationValueElement2.transform;
			transform.localScale = Vector3.one;
			transform.localPosition = position + Vector3.back * decorationValueElement2.BoundingBox.extents.y;
			return decorationValueElement2;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0004A80B File Offset: 0x00048A0B
		public override Bounds BoundingBox
		{
			get
			{
				return this.Bounds;
			}
		}

		// Token: 0x04000F4B RID: 3915
		public DecorationValueElement Prefab;

		// Token: 0x04000F4C RID: 3916
		public DecorationValueElement PrefabWithInfo;

		// Token: 0x04000F4D RID: 3917
		public DecorationValueElement PrefabNumbered;

		// Token: 0x04000F4E RID: 3918
		public Vector3 Base;

		// Token: 0x04000F4F RID: 3919
		public Vector3 Padding;

		// Token: 0x04000F50 RID: 3920
		public bool Centre;

		// Token: 0x04000F51 RID: 3921
		public bool DrawHorizontal;

		// Token: 0x04000F52 RID: 3922
		public bool DrawSigns;

		// Token: 0x04000F53 RID: 3923
		public TextMeshPro Range;

		// Token: 0x04000F54 RID: 3924
		private GameObject Container;

		// Token: 0x04000F55 RID: 3925
		public DecorationSetElement.DrawMode PrefabDrawMode;

		// Token: 0x04000F56 RID: 3926
		private Bounds Bounds;

		// Token: 0x020005DF RID: 1503
		public enum DrawMode
		{
			// Token: 0x04000F58 RID: 3928
			Normal,
			// Token: 0x04000F59 RID: 3929
			Info,
			// Token: 0x04000F5A RID: 3930
			Number
		}
	}
}
