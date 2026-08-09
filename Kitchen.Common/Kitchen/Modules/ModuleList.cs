using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200063D RID: 1597
	public class ModuleList : ModuleSet
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x00050C3C File Offset: 0x0004EE3C
		public override Bounds BoundingBox
		{
			get
			{
				Bounds boundingBox = base.BoundingBox;
				boundingBox.Expand(new Vector3((this.Direction == Direction.Horizontal) ? this.Padding : 0f, (this.Direction == Direction.Vertical) ? this.Padding : 0f));
				return boundingBox;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x00050C88 File Offset: 0x0004EE88
		protected Vector2 ExtremeMidpoint
		{
			get
			{
				Bounds boundingBox = this.BoundingBox;
				Vector2 vector = default(Vector2);
				Direction direction = this.Direction;
				if (direction != Direction.Vertical)
				{
					if (direction == Direction.Horizontal)
					{
						vector.x = boundingBox.max.x + this.Padding;
						vector.y = 0f;
					}
				}
				else
				{
					vector.x = 0f;
					vector.y = boundingBox.min.y - this.Padding;
				}
				return vector;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00050D04 File Offset: 0x0004EF04
		protected Vector2 DirectionVector
		{
			get
			{
				Direction direction = this.Direction;
				if (direction == Direction.Vertical)
				{
					return new Vector2(0f, -1f);
				}
				if (direction == Direction.Horizontal)
				{
					return new Vector2(1f, 0f);
				}
				return default(Vector2);
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00050D48 File Offset: 0x0004EF48
		protected Vector2 GetBoundsInDirection(Bounds b)
		{
			Direction direction = this.Direction;
			Vector2 vector;
			if (direction != Direction.Vertical)
			{
				if (direction == Direction.Horizontal)
				{
					vector = new Vector2(b.extents.x / 2f, 0f);
				}
				else
				{
					vector = default(Vector2);
				}
			}
			else
			{
				vector = -new Vector2(0f, b.extents.y / 2f);
			}
			return vector;
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00050DB0 File Offset: 0x0004EFB0
		public void AddModule(IModule module)
		{
			if (this.Modules.Count == 0)
			{
				module.Position = Vector2.zero;
			}
			else
			{
				module.Position = this.ExtremeMidpoint + this.GetBoundsInDirection(module.BoundingBox);
			}
			base.AddModule(module, module.Position);
		}

		// Token: 0x04001099 RID: 4249
		public Direction Direction;

		// Token: 0x0400109A RID: 4250
		public float Padding = 0.1f;
	}
}
