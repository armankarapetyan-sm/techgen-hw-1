namespace techgen_hw_1;

class Program
{
    static void Main(string[] args)
    {
        int[] bits = FloatToIEEE754(0);
        Console.WriteLine(string.Join(" ", bits));
        float number = IEEE754ToFloat(bits);
        Console.WriteLine(number.ToString("G9"));
    }

    static float IEEE754ToFloat(int[] bits)
    {
        int signBit = bits[0];
        int exponentBits = ReadBitsToInt(bits, 1, 8);

        bool mantissaIsZero = true;
        for (int i = 9; i < 32; i++)
        {
            if (bits[i] == 1)
            {
                mantissaIsZero = false;
                break;
            }
        }

        if (exponentBits==255)
        {
            if (mantissaIsZero)
            {
                if (signBit == 0)
                    return float.PositiveInfinity;
                else
                    return float.NegativeInfinity;
            }

            return float.NaN;
        }


        if (exponentBits==0 && mantissaIsZero)
        {
            if (signBit == 0)
            {
                return 0f;
            }
            else
            {
                return -0f;
            }
        }

        int sign = signBit == 0 ? 1 : -1;
        
        int exponent = exponentBits - 127;

        float mantissa = 1f;
        float power = 0.5f;

        for (int i = 9; i < 32; i++)
        {
            if (bits[i] == 1)
            {
                mantissa += power;
            }

            power /= 2f;
        }

        float result = sign * mantissa * MathF.Pow(2f, exponent);
        return result;
    }
    
    static int[] FloatToIEEE754(float number)
    {
        int[] bits = new int[32];

        if (float.IsNaN(number))
        {
            WriteIntToBits(bits, 1, 8, 255);
            bits[9] = 1;
            return bits;
        }

        if (float.IsPositiveInfinity(number))
        {
            WriteIntToBits(bits, 1, 8, 255);
            return bits;
        }

        if (float.IsNegativeInfinity(number))
        {
            bits[0] = 1;
            WriteIntToBits(bits, 1, 8, 255);
            return bits;
        }

        if (number<0)
        {
            bits[0] = 1;
            number = -number;
        }

        if (number==0f)
        {
            return bits;
        }

        int exponent = 0;

        while (number>=2f)
        {
            number/=2f;
            exponent++;
        }

        while (number<1f)
        {
            number *= 2f;
            exponent--;
        }

        int biased = exponent + 127;
        WriteIntToBits(bits, 1, 8, biased);
        number -= 1f;

        for (int i = 9; i < 32; i++)
        {
            number*=2f;
            if (number>=1f)
            {
                bits[i] = 1;
                number -= 1f;
            }
        }

        return bits;
    }
    static void WriteIntToBits(int[] bits, int start, int count, int value)
    {
        for (int i = start+count-1; i >= start; i--)
        {
            bits[i] = value % 2;
            value /= 2;
        }
    }

    static int ReadBitsToInt(int[] bits, int start, int count)
    {
        int value = 0;
        for (int i = start; i < start+count; i++)
        {
            value = value * 2 + bits[i];
        }

        return value;
    }
}