using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x0200004F RID: 79
	public class NetDataWriter
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000CA05 File Offset: 0x0000AC05
		public int Capacity
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000CA0F File Offset: 0x0000AC0F
		public NetDataWriter()
			: this(true, 64)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000CA1A File Offset: 0x0000AC1A
		public NetDataWriter(bool autoResize)
			: this(autoResize, 64)
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000CA25 File Offset: 0x0000AC25
		public NetDataWriter(bool autoResize, int initialSize)
		{
			this._data = new byte[initialSize];
			this._autoResize = autoResize;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000CA40 File Offset: 0x0000AC40
		public static NetDataWriter FromBytes(byte[] bytes, bool copy)
		{
			if (copy)
			{
				NetDataWriter netDataWriter = new NetDataWriter(true, bytes.Length);
				netDataWriter.Put(bytes);
				return netDataWriter;
			}
			return new NetDataWriter(true, 0)
			{
				_data = bytes,
				_position = bytes.Length
			};
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CA6D File Offset: 0x0000AC6D
		public static NetDataWriter FromBytes(byte[] bytes, int offset, int length)
		{
			NetDataWriter netDataWriter = new NetDataWriter(true, bytes.Length);
			netDataWriter.Put(bytes, offset, length);
			return netDataWriter;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CA81 File Offset: 0x0000AC81
		public static NetDataWriter FromString(string value)
		{
			NetDataWriter netDataWriter = new NetDataWriter();
			netDataWriter.Put(value);
			return netDataWriter;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CA90 File Offset: 0x0000AC90
		public void ResizeIfNeed(int newSize)
		{
			int i = this._data.Length;
			if (i < newSize)
			{
				while (i < newSize)
				{
					i *= 2;
				}
				Array.Resize<byte>(ref this._data, i);
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000CAC0 File Offset: 0x0000ACC0
		public void Reset(int size)
		{
			this.ResizeIfNeed(size);
			this._position = 0;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		public void Reset()
		{
			this._position = 0;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000CADC File Offset: 0x0000ACDC
		public byte[] CopyData()
		{
			byte[] array = new byte[this._position];
			Buffer.BlockCopy(this._data, 0, array, 0, this._position);
			return array;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000CB0A File Offset: 0x0000AD0A
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000CB12 File Offset: 0x0000AD12
		public int Length
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000CB1A File Offset: 0x0000AD1A
		public int SetPosition(int position)
		{
			int position2 = this._position;
			this._position = position;
			return position2;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000CB29 File Offset: 0x0000AD29
		public void Put(float value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000CB61 File Offset: 0x0000AD61
		public void Put(double value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000CB99 File Offset: 0x0000AD99
		public void Put(long value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000CBD1 File Offset: 0x0000ADD1
		public void Put(ulong value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000CC09 File Offset: 0x0000AE09
		public void Put(int value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000CC41 File Offset: 0x0000AE41
		public void Put(uint value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000CC79 File Offset: 0x0000AE79
		public void Put(char value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, (ushort)value);
			this._position += 2;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000CCB1 File Offset: 0x0000AEB1
		public void Put(ushort value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 2;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000CCE9 File Offset: 0x0000AEE9
		public void Put(short value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 2;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000CD21 File Offset: 0x0000AF21
		public void Put(sbyte value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = (byte)value;
			this._position++;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000CD56 File Offset: 0x0000AF56
		public void Put(byte value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = value;
			this._position++;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000CD8A File Offset: 0x0000AF8A
		public void Put(byte[] data, int offset, int length)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + length);
			}
			Buffer.BlockCopy(data, offset, this._data, this._position, length);
			this._position += length;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		public void Put(byte[] data)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length);
			}
			Buffer.BlockCopy(data, 0, this._data, this._position, data.Length);
			this._position += data.Length;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000CE04 File Offset: 0x0000B004
		public void PutSBytesWithLength(sbyte[] data, int offset, int length)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, length);
			Buffer.BlockCopy(data, offset, this._data, this._position + 4, length);
			this._position += length + 4;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000CE64 File Offset: 0x0000B064
		public void PutSBytesWithLength(sbyte[] data)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, data.Length);
			Buffer.BlockCopy(data, 0, this._data, this._position + 4, data.Length);
			this._position += data.Length + 4;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000CECC File Offset: 0x0000B0CC
		public void PutBytesWithLength(byte[] data, int offset, int length)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, length);
			Buffer.BlockCopy(data, offset, this._data, this._position + 4, length);
			this._position += length + 4;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public void PutBytesWithLength(byte[] data)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, data.Length);
			Buffer.BlockCopy(data, 0, this._data, this._position + 4, data.Length);
			this._position += data.Length + 4;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000CF91 File Offset: 0x0000B191
		public void Put(bool value)
		{
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = (value ? 1 : 0);
			this._position++;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		private void PutArray(Array arr, int sz)
		{
			ushort num = ((arr == null) ? 0 : ((ushort)arr.Length));
			sz *= (int)num;
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + sz + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, num);
			if (arr != null)
			{
				Buffer.BlockCopy(arr, 0, this._data, this._position + 2, sz);
			}
			this._position += sz + 2;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000D03F File Offset: 0x0000B23F
		public void PutArray(float[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D049 File Offset: 0x0000B249
		public void PutArray(double[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D053 File Offset: 0x0000B253
		public void PutArray(long[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D05D File Offset: 0x0000B25D
		public void PutArray(ulong[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D067 File Offset: 0x0000B267
		public void PutArray(int[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D071 File Offset: 0x0000B271
		public void PutArray(uint[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D07B File Offset: 0x0000B27B
		public void PutArray(ushort[] value)
		{
			this.PutArray(value, 2);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D085 File Offset: 0x0000B285
		public void PutArray(short[] value)
		{
			this.PutArray(value, 2);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D08F File Offset: 0x0000B28F
		public void PutArray(bool[] value)
		{
			this.PutArray(value, 1);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D09C File Offset: 0x0000B29C
		public void PutArray(string[] value)
		{
			ushort num = ((value == null) ? 0 : ((ushort)value.Length));
			this.Put(num);
			for (int i = 0; i < (int)num; i++)
			{
				this.Put(value[i]);
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
		public void PutArray(string[] value, int maxLength)
		{
			ushort num = ((value == null) ? 0 : ((ushort)value.Length));
			this.Put(num);
			for (int i = 0; i < (int)num; i++)
			{
				this.Put(value[i], maxLength);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D105 File Offset: 0x0000B305
		public void Put(IPEndPoint endPoint)
		{
			this.Put(endPoint.Address.ToString());
			this.Put(endPoint.Port);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D124 File Offset: 0x0000B324
		public void Put(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				this.Put(0);
				return;
			}
			int byteCount = Encoding.UTF8.GetByteCount(value);
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + byteCount + 4);
			}
			this.Put(byteCount);
			Encoding.UTF8.GetBytes(value, 0, value.Length, this._data, this._position);
			this._position += byteCount;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D19C File Offset: 0x0000B39C
		public void Put(string value, int maxLength)
		{
			if (string.IsNullOrEmpty(value))
			{
				this.Put(0);
				return;
			}
			int num = ((value.Length > maxLength) ? maxLength : value.Length);
			int byteCount = Encoding.UTF8.GetByteCount(value);
			if (this._autoResize)
			{
				this.ResizeIfNeed(this._position + byteCount + 4);
			}
			this.Put(byteCount);
			Encoding.UTF8.GetBytes(value, 0, num, this._data, this._position);
			this._position += byteCount;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D21F File Offset: 0x0000B41F
		public void Put<T>(T obj) where T : INetSerializable
		{
			obj.Serialize(this);
		}

		// Token: 0x04000247 RID: 583
		protected byte[] _data;

		// Token: 0x04000248 RID: 584
		protected int _position;

		// Token: 0x04000249 RID: 585
		private const int InitialSize = 64;

		// Token: 0x0400024A RID: 586
		private readonly bool _autoResize;
	}
}
