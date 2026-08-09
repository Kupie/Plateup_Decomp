using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x0200004E RID: 78
	public class NetDataReader
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000BDB9 File Offset: 0x00009FB9
		public byte[] RawData
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000BDC1 File Offset: 0x00009FC1
		public int RawDataSize
		{
			get
			{
				return this._dataSize;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000BDC9 File Offset: 0x00009FC9
		public int UserDataOffset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000BDD1 File Offset: 0x00009FD1
		public int UserDataSize
		{
			get
			{
				return this._dataSize - this._offset;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		public bool IsNull
		{
			get
			{
				return this._data == null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000BDEB File Offset: 0x00009FEB
		public int Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000BDF3 File Offset: 0x00009FF3
		public bool EndOfData
		{
			get
			{
				return this._position == this._dataSize;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000BE03 File Offset: 0x0000A003
		public int AvailableBytes
		{
			get
			{
				return this._dataSize - this._position;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000BE12 File Offset: 0x0000A012
		public void SkipBytes(int count)
		{
			this._position += count;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000BE22 File Offset: 0x0000A022
		public void SetSource(NetDataWriter dataWriter)
		{
			this._data = dataWriter.Data;
			this._position = 0;
			this._offset = 0;
			this._dataSize = dataWriter.Length;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000BE4A File Offset: 0x0000A04A
		public void SetSource(byte[] source)
		{
			this._data = source;
			this._position = 0;
			this._offset = 0;
			this._dataSize = source.Length;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000BE6A File Offset: 0x0000A06A
		public void SetSource(byte[] source, int offset)
		{
			this._data = source;
			this._position = offset;
			this._offset = offset;
			this._dataSize = source.Length;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000BE8A File Offset: 0x0000A08A
		public void SetSource(byte[] source, int offset, int maxSize)
		{
			this._data = source;
			this._position = offset;
			this._offset = offset;
			this._dataSize = maxSize;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		public NetDataReader()
		{
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		public NetDataReader(NetDataWriter writer)
		{
			this.SetSource(writer);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000BEBF File Offset: 0x0000A0BF
		public NetDataReader(byte[] source)
		{
			this.SetSource(source);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000BECE File Offset: 0x0000A0CE
		public NetDataReader(byte[] source, int offset)
		{
			this.SetSource(source, offset);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BEDE File Offset: 0x0000A0DE
		public NetDataReader(byte[] source, int offset, int maxSize)
		{
			this.SetSource(source, offset, maxSize);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000BEF0 File Offset: 0x0000A0F0
		public IPEndPoint GetNetEndPoint()
		{
			string @string = this.GetString(1000);
			int @int = this.GetInt();
			return NetUtils.MakeEndPoint(@string, @int);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000BF15 File Offset: 0x0000A115
		public byte GetByte()
		{
			byte b = this._data[this._position];
			this._position++;
			return b;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000BF32 File Offset: 0x0000A132
		public sbyte GetSByte()
		{
			sbyte b = (sbyte)this._data[this._position];
			this._position++;
			return b;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000BF50 File Offset: 0x0000A150
		public bool[] GetBoolArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			bool[] array = new bool[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)num);
			this._position += (int)num;
			return array;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
		public ushort[] GetUShortArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			ushort[] array = new ushort[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 2));
			this._position += (int)(num * 2);
			return array;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C004 File Offset: 0x0000A204
		public short[] GetShortArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			short[] array = new short[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 2));
			this._position += (int)(num * 2);
			return array;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C060 File Offset: 0x0000A260
		public long[] GetLongArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			long[] array = new long[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 8));
			this._position += (int)(num * 8);
			return array;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		public ulong[] GetULongArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			ulong[] array = new ulong[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 8));
			this._position += (int)(num * 8);
			return array;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C118 File Offset: 0x0000A318
		public int[] GetIntArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			int[] array = new int[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 4));
			this._position += (int)(num * 4);
			return array;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000C174 File Offset: 0x0000A374
		public uint[] GetUIntArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			uint[] array = new uint[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 4));
			this._position += (int)(num * 4);
			return array;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public float[] GetFloatArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			float[] array = new float[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 4));
			this._position += (int)(num * 4);
			return array;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C22C File Offset: 0x0000A42C
		public double[] GetDoubleArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			double[] array = new double[(int)num];
			Buffer.BlockCopy(this._data, this._position, array, 0, (int)(num * 8));
			this._position += (int)(num * 8);
			return array;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C288 File Offset: 0x0000A488
		public string[] GetStringArray()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			string[] array = new string[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				array[i] = this.GetString();
			}
			return array;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
		public string[] GetStringArray(int maxStringLength)
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			string[] array = new string[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				array[i] = this.GetString(maxStringLength);
			}
			return array;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000C31F File Offset: 0x0000A51F
		public bool GetBool()
		{
			bool flag = this._data[this._position] > 0;
			this._position++;
			return flag;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000C33F File Offset: 0x0000A53F
		public char GetChar()
		{
			char c = BitConverter.ToChar(this._data, this._position);
			this._position += 2;
			return c;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C360 File Offset: 0x0000A560
		public ushort GetUShort()
		{
			ushort num = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			return num;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C381 File Offset: 0x0000A581
		public short GetShort()
		{
			short num = BitConverter.ToInt16(this._data, this._position);
			this._position += 2;
			return num;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000C3A2 File Offset: 0x0000A5A2
		public long GetLong()
		{
			long num = BitConverter.ToInt64(this._data, this._position);
			this._position += 8;
			return num;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000C3C3 File Offset: 0x0000A5C3
		public ulong GetULong()
		{
			ulong num = BitConverter.ToUInt64(this._data, this._position);
			this._position += 8;
			return num;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		public int GetInt()
		{
			int num = BitConverter.ToInt32(this._data, this._position);
			this._position += 4;
			return num;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000C405 File Offset: 0x0000A605
		public uint GetUInt()
		{
			uint num = BitConverter.ToUInt32(this._data, this._position);
			this._position += 4;
			return num;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C426 File Offset: 0x0000A626
		public float GetFloat()
		{
			float num = BitConverter.ToSingle(this._data, this._position);
			this._position += 4;
			return num;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000C447 File Offset: 0x0000A647
		public double GetDouble()
		{
			double num = BitConverter.ToDouble(this._data, this._position);
			this._position += 8;
			return num;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000C468 File Offset: 0x0000A668
		public string GetString(int maxLength)
		{
			int @int = this.GetInt();
			if (@int <= 0 || @int > maxLength * 2)
			{
				return string.Empty;
			}
			if (Encoding.UTF8.GetCharCount(this._data, this._position, @int) > maxLength)
			{
				return string.Empty;
			}
			string @string = Encoding.UTF8.GetString(this._data, this._position, @int);
			this._position += @int;
			return @string;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public string GetString()
		{
			int @int = this.GetInt();
			if (@int <= 0)
			{
				return string.Empty;
			}
			string @string = Encoding.UTF8.GetString(this._data, this._position, @int);
			this._position += @int;
			return @string;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000C517 File Offset: 0x0000A717
		public ArraySegment<byte> GetRemainingBytesSegment()
		{
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(this._data, this._position, this.AvailableBytes);
			this._position = this._data.Length;
			return arraySegment;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C540 File Offset: 0x0000A740
		public T Get<T>() where T : INetSerializable, new()
		{
			T t = new T();
			t.Deserialize(this);
			return t;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000C564 File Offset: 0x0000A764
		public byte[] GetRemainingBytes()
		{
			byte[] array = new byte[this.AvailableBytes];
			Buffer.BlockCopy(this._data, this._position, array, 0, this.AvailableBytes);
			this._position = this._data.Length;
			return array;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C5A5 File Offset: 0x0000A7A5
		public void GetBytes(byte[] destination, int start, int count)
		{
			Buffer.BlockCopy(this._data, this._position, destination, start, count);
			this._position += count;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C5C9 File Offset: 0x0000A7C9
		public void GetBytes(byte[] destination, int count)
		{
			Buffer.BlockCopy(this._data, this._position, destination, 0, count);
			this._position += count;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public sbyte[] GetSBytesWithLength()
		{
			int @int = this.GetInt();
			sbyte[] array = new sbyte[@int];
			Buffer.BlockCopy(this._data, this._position, array, 0, @int);
			this._position += @int;
			return array;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C630 File Offset: 0x0000A830
		public byte[] GetBytesWithLength()
		{
			int @int = this.GetInt();
			byte[] array = new byte[@int];
			Buffer.BlockCopy(this._data, this._position, array, 0, @int);
			this._position += @int;
			return array;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C66E File Offset: 0x0000A86E
		public byte PeekByte()
		{
			return this._data[this._position];
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C67D File Offset: 0x0000A87D
		public sbyte PeekSByte()
		{
			return (sbyte)this._data[this._position];
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C68D File Offset: 0x0000A88D
		public bool PeekBool()
		{
			return this._data[this._position] > 0;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C69F File Offset: 0x0000A89F
		public char PeekChar()
		{
			return BitConverter.ToChar(this._data, this._position);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C6B2 File Offset: 0x0000A8B2
		public ushort PeekUShort()
		{
			return BitConverter.ToUInt16(this._data, this._position);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000C6C5 File Offset: 0x0000A8C5
		public short PeekShort()
		{
			return BitConverter.ToInt16(this._data, this._position);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		public long PeekLong()
		{
			return BitConverter.ToInt64(this._data, this._position);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C6EB File Offset: 0x0000A8EB
		public ulong PeekULong()
		{
			return BitConverter.ToUInt64(this._data, this._position);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C6FE File Offset: 0x0000A8FE
		public int PeekInt()
		{
			return BitConverter.ToInt32(this._data, this._position);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C711 File Offset: 0x0000A911
		public uint PeekUInt()
		{
			return BitConverter.ToUInt32(this._data, this._position);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C724 File Offset: 0x0000A924
		public float PeekFloat()
		{
			return BitConverter.ToSingle(this._data, this._position);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C737 File Offset: 0x0000A937
		public double PeekDouble()
		{
			return BitConverter.ToDouble(this._data, this._position);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C74C File Offset: 0x0000A94C
		public string PeekString(int maxLength)
		{
			int num = BitConverter.ToInt32(this._data, this._position);
			if (num <= 0 || num > maxLength * 2)
			{
				return string.Empty;
			}
			if (Encoding.UTF8.GetCharCount(this._data, this._position + 4, num) > maxLength)
			{
				return string.Empty;
			}
			return Encoding.UTF8.GetString(this._data, this._position + 4, num);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		public string PeekString()
		{
			int num = BitConverter.ToInt32(this._data, this._position);
			if (num <= 0)
			{
				return string.Empty;
			}
			return Encoding.UTF8.GetString(this._data, this._position + 4, num);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C7FA File Offset: 0x0000A9FA
		public bool TryGetByte(out byte result)
		{
			if (this.AvailableBytes >= 1)
			{
				result = this.GetByte();
				return true;
			}
			result = 0;
			return false;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C813 File Offset: 0x0000AA13
		public bool TryGetSByte(out sbyte result)
		{
			if (this.AvailableBytes >= 1)
			{
				result = this.GetSByte();
				return true;
			}
			result = 0;
			return false;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C82C File Offset: 0x0000AA2C
		public bool TryGetBool(out bool result)
		{
			if (this.AvailableBytes >= 1)
			{
				result = this.GetBool();
				return true;
			}
			result = false;
			return false;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C845 File Offset: 0x0000AA45
		public bool TryGetChar(out char result)
		{
			if (this.AvailableBytes >= 2)
			{
				result = this.GetChar();
				return true;
			}
			result = '\0';
			return false;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C85E File Offset: 0x0000AA5E
		public bool TryGetShort(out short result)
		{
			if (this.AvailableBytes >= 2)
			{
				result = this.GetShort();
				return true;
			}
			result = 0;
			return false;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000C877 File Offset: 0x0000AA77
		public bool TryGetUShort(out ushort result)
		{
			if (this.AvailableBytes >= 2)
			{
				result = this.GetUShort();
				return true;
			}
			result = 0;
			return false;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000C890 File Offset: 0x0000AA90
		public bool TryGetInt(out int result)
		{
			if (this.AvailableBytes >= 4)
			{
				result = this.GetInt();
				return true;
			}
			result = 0;
			return false;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000C8A9 File Offset: 0x0000AAA9
		public bool TryGetUInt(out uint result)
		{
			if (this.AvailableBytes >= 4)
			{
				result = this.GetUInt();
				return true;
			}
			result = 0U;
			return false;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
		public bool TryGetLong(out long result)
		{
			if (this.AvailableBytes >= 8)
			{
				result = this.GetLong();
				return true;
			}
			result = 0L;
			return false;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000C8DC File Offset: 0x0000AADC
		public bool TryGetULong(out ulong result)
		{
			if (this.AvailableBytes >= 8)
			{
				result = this.GetULong();
				return true;
			}
			result = 0UL;
			return false;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000C8F6 File Offset: 0x0000AAF6
		public bool TryGetFloat(out float result)
		{
			if (this.AvailableBytes >= 4)
			{
				result = this.GetFloat();
				return true;
			}
			result = 0f;
			return false;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000C913 File Offset: 0x0000AB13
		public bool TryGetDouble(out double result)
		{
			if (this.AvailableBytes >= 8)
			{
				result = this.GetDouble();
				return true;
			}
			result = 0.0;
			return false;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000C934 File Offset: 0x0000AB34
		public bool TryGetString(out string result)
		{
			if (this.AvailableBytes >= 4)
			{
				int num = this.PeekInt();
				if (this.AvailableBytes >= num + 4)
				{
					result = this.GetString();
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000C96C File Offset: 0x0000AB6C
		public bool TryGetStringArray(out string[] result)
		{
			ushort num;
			if (!this.TryGetUShort(out num))
			{
				result = null;
				return false;
			}
			result = new string[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				if (!this.TryGetString(out result[i]))
				{
					result = null;
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		public bool TryGetBytesWithLength(out byte[] result)
		{
			if (this.AvailableBytes >= 4)
			{
				int num = this.PeekInt();
				if (num >= 0 && this.AvailableBytes >= num + 4)
				{
					result = this.GetBytesWithLength();
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000C9EE File Offset: 0x0000ABEE
		public void Clear()
		{
			this._position = 0;
			this._dataSize = 0;
			this._data = null;
		}

		// Token: 0x04000243 RID: 579
		protected byte[] _data;

		// Token: 0x04000244 RID: 580
		protected int _position;

		// Token: 0x04000245 RID: 581
		protected int _dataSize;

		// Token: 0x04000246 RID: 582
		private int _offset;
	}
}
