using System;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005EF RID: 1519
	public class ConsentElementTick : MonoBehaviour
	{
		// Token: 0x06001261 RID: 4705 RVA: 0x0004BAF8 File Offset: 0x00049CF8
		public void Setup(Color c, int sides, bool ready)
		{
			if (this.Polygon != null)
			{
				this.Polygon.gameObject.SetActive(ready);
				RegularPolygon polygon = this.Polygon;
				int num;
				switch (sides)
				{
				case 0:
					num = 10;
					break;
				case 1:
					num = 3;
					break;
				case 2:
					num = 4;
					break;
				default:
					num = 6;
					break;
				}
				polygon.Sides = num;
				this.Polygon.Roundness = ((sides == 0) ? 1f : 0.25f);
				this.Polygon.Radius = ((this.Polygon.Sides == 3) ? 0.4f : 0.3f);
				this.Polygon.Color = c;
			}
			if (this.Tick != null)
			{
				this.Tick.gameObject.SetActive(ready);
				float num2;
				float num3;
				float num4;
				Color.RGBToHSV(c, out num2, out num3, out num4);
				num4 *= 0.75f;
				Color color = Color.HSVToRGB(num2, num3, num4);
				this.Tick.color = (ready ? color : new Color(0f, 0f, 0f, 0f));
			}
		}

		// Token: 0x04000F96 RID: 3990
		public RegularPolygon Polygon;

		// Token: 0x04000F97 RID: 3991
		public SpriteRenderer Tick;
	}
}
