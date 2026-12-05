using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Utility;

public struct Integer
{
	public enum ValueSign
	{
		Positive,
		Zero,
		Negative
	}

	private readonly object _value;

	public Integer(sbyte value)
	{
		_value = value;
	}

	public Integer(byte value)
	{
		_value = value;
	}

	public Integer(short value)
	{
		_value = value;
	}

	public Integer(ushort value)
	{
		_value = value;
	}

	public Integer(int value)
	{
		_value = value;
	}

	public Integer(uint value)
	{
		_value = value;
	}

	public Integer(long value)
	{
		_value = value;
	}

	public Integer(ulong value)
	{
		_value = value;
	}

	public Integer(nint value)
	{
		_value = value;
	}

	public Integer(nuint value)
	{
		_value = value;
	}

	public static implicit operator Integer(sbyte value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(byte value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(short value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(ushort value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(int value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(uint value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(long value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(ulong value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(nint value)
	{
		return new Integer(value);
	}

	public static implicit operator Integer(nuint value)
	{
		return new Integer(value);
	}

	public static explicit operator sbyte(Integer i)
	{
		return (sbyte)i._value;
	}

	public static explicit operator byte(Integer i)
	{
		return (byte)i._value;
	}

	public static explicit operator short(Integer i)
	{
		return (short)i._value;
	}

	public static explicit operator ushort(Integer i)
	{
		return (ushort)i._value;
	}

	public static explicit operator int(Integer i)
	{
		return (int)i._value;
	}

	public static explicit operator uint(Integer i)
	{
		return (uint)i._value;
	}

	public static explicit operator long(Integer i)
	{
		return (long)i._value;
	}

	public static explicit operator ulong(Integer i)
	{
		return (ulong)i._value;
	}

	public static explicit operator nint(Integer i)
	{
		return (IntPtr)i._value;
	}

	public static explicit operator nuint(Integer i)
	{
		return (UIntPtr)i._value;
	}

	public static Integer operator +(Integer a, Integer b)
	{
		return new Integer((long)a + (long)b);
	}

	public static Integer operator -(Integer a, Integer b)
	{
		return new Integer((long)a - (long)b);
	}

	public static Integer operator *(Integer a, Integer b)
	{
		return new Integer((long)a * (long)b);
	}

	public static Integer operator /(Integer a, Integer b)
	{
		return new Integer((long)a / (long)b);
	}

	public readonly ValueSign GetSign()
	{
		decimal num = Convert.ToDecimal(_value);
		if (num > 0m)
		{
			return ValueSign.Positive;
		}
		if (num == 0m)
		{
			return ValueSign.Zero;
		}
		return ValueSign.Negative;
	}

	public readonly T To<T>()
	{
		return (T)_value;
	}

	public readonly object Value()
	{
		return _value;
	}
}
