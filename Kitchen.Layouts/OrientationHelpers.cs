using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000003 RID: 3
	public static class OrientationHelpers
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static Orientation ToOrientation(this quaternion q)
		{
			return OrientationHelpers.GetRelativeOrientation(Vector3.zero, math.mul(q, new float3(0f, 0f, 1f)));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207B File Offset: 0x0000027B
		public static Orientation RotateOrientation(this quaternion q, Orientation o)
		{
			return OrientationHelpers.GetRelativeOrientation(Vector3.zero, math.mul(q, o.ToOffset()));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A0 File Offset: 0x000002A0
		public static Orientation RotateCW(this Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return Orientation.Down;
			case Orientation.Down:
				return Orientation.Left;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return Orientation.Up;
			default:
				if (o == Orientation.Up)
				{
					return Orientation.Right;
				}
				break;
			}
			return Orientation.Down;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E0 File Offset: 0x000002E0
		public static Orientation RotateCCW(this Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return Orientation.Up;
			case Orientation.Down:
				return Orientation.Right;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return Orientation.Down;
			default:
				if (o == Orientation.Up)
				{
					return Orientation.Left;
				}
				break;
			}
			return Orientation.Down;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002120 File Offset: 0x00000320
		public static Orientation Flip(this Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return Orientation.Left;
			case Orientation.Down:
				return Orientation.Up;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return Orientation.Right;
			default:
				if (o == Orientation.Up)
				{
					return Orientation.Down;
				}
				break;
			}
			return Orientation.Down;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000215E File Offset: 0x0000035E
		public static Orientation Combine(this Orientation o, Orientation o2)
		{
			return (o + (int)o2 + 4) % Orientation.Left;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002168 File Offset: 0x00000368
		public static Orientation GetRelativeOrientation(Vector3 start, Vector3 target)
		{
			if (start.x < target.x - 0.1f)
			{
				return Orientation.Right;
			}
			if (start.x > target.x + 0.1f)
			{
				return Orientation.Left;
			}
			if (start.z > target.z + 0.1f)
			{
				return Orientation.Down;
			}
			return Orientation.Up;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021B8 File Offset: 0x000003B8
		private static void BuildLookRotations()
		{
			OrientationHelpers.Rotations = new Dictionary<Orientation, quaternion>();
			foreach (Orientation orientation in OrientationHelpers.All)
			{
				quaternion quaternion = quaternion.LookRotation(orientation.ToOffset(), new float3(0f, 1f, 0f));
				OrientationHelpers.Rotations[orientation] = quaternion;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002218 File Offset: 0x00000418
		public static quaternion ToRotation(this Orientation o)
		{
			if (OrientationHelpers.Rotations == null)
			{
				OrientationHelpers.BuildLookRotations();
			}
			return OrientationHelpers.Rotations[o];
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002234 File Offset: 0x00000434
		public static Vector3 ToOffset(this Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return Vector3.right;
			case Orientation.Down:
				return Vector3.back;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return Vector3.left;
			default:
				if (o == Orientation.Up)
				{
					return Vector3.forward;
				}
				break;
			}
			return Vector3.right;
		}

		// Token: 0x04000007 RID: 7
		public static Orientation[] All = new Orientation[]
		{
			Orientation.Right,
			Orientation.Down,
			Orientation.Left,
			Orientation.Up
		};

		// Token: 0x04000008 RID: 8
		public static Orientation[] PreferredRotations = new Orientation[]
		{
			Orientation.Up,
			Orientation.Right,
			Orientation.Left,
			Orientation.Down
		};

		// Token: 0x04000009 RID: 9
		private static Dictionary<Orientation, quaternion> Rotations;
	}
}
