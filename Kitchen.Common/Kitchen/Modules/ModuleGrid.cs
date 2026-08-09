using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200063C RID: 1596
	public class ModuleGrid : ModuleSet
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x00050A94 File Offset: 0x0004EC94
		public override Bounds BoundingBox
		{
			get
			{
				Bounds boundingBox = base.BoundingBox;
				boundingBox.Expand(new Vector3(this.Padding, this.Padding));
				return boundingBox;
			}
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00050AC4 File Offset: 0x0004ECC4
		public void AddModule(IModule module)
		{
			int num = this.Modules.Count % this.RowLength;
			int num2 = (this.Modules.Count - num) / this.RowLength;
			module.Position = new Vector2(this.XSpacing * (float)num, -this.YSpacing * (float)num2);
			base.AddModule(module, module.Position);
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00050B24 File Offset: 0x0004ED24
		protected override void MoveVertical(bool up, bool is_looping = false)
		{
			this.Move(up ? Orientation.Up : Orientation.Down);
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00050B33 File Offset: 0x0004ED33
		protected override void MoveHorizontal(bool right)
		{
			this.Move(right ? Orientation.Right : Orientation.Left);
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00050B44 File Offset: 0x0004ED44
		private void Move(Orientation dir)
		{
			if (base.Selected == null)
			{
				return;
			}
			int num = this.Modules.IndexOf(base.Selected);
			if (num < 0)
			{
				base.Selected = this.Modules[0];
				return;
			}
			int num2 = num;
			int num3;
			switch (dir)
			{
			case Orientation.Right:
				num3 = 1;
				goto IL_006F;
			case Orientation.Down:
				num3 = this.RowLength;
				goto IL_006F;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				num3 = -1;
				goto IL_006F;
			default:
				if (dir == Orientation.Up)
				{
					num3 = -this.RowLength;
					goto IL_006F;
				}
				break;
			}
			num3 = 0;
			IL_006F:
			num = num2 + num3;
			if (num < 0 || num >= this.ColumnLength * this.RowLength)
			{
				return;
			}
			if (!this.Modules[num].Module.IsSelectable)
			{
				return;
			}
			base.Selected = this.Modules[num];
		}

		// Token: 0x04001094 RID: 4244
		public float Padding = 0.1f;

		// Token: 0x04001095 RID: 4245
		public int RowLength = 5;

		// Token: 0x04001096 RID: 4246
		public int ColumnLength = 5;

		// Token: 0x04001097 RID: 4247
		public float XSpacing = 0.5f;

		// Token: 0x04001098 RID: 4248
		public float YSpacing = 0.5f;
	}
}
