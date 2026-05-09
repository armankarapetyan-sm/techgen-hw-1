using System.Text;

namespace big_numbers;

public static class BigNumber
{
    public static string Add(string a, string b)
    {
        (bool signA, string absA) = Normalize(a);
        (bool signB, string absB) = Normalize(b);

        if (signA == signB)
        {
            string absResult = AddAbs(absA, absB);
            return (signA ? "-" : "") + absResult;
        }

        int compare = CompareAbs(absA, absB);

        if (compare > 0)
        {
            string res = SubAbs(absA, absB);
            return (signA ? "-" : "") + res;
        }
        else
        {
            string res = SubAbs(absB, absA);
            return (signB ? "-" : "") + res;
        }
    }

    public static string Sub(string a, string b)
    {
        return Add(a, Negate(b));
    }

    private static string Negate(string s)
    {
        if (s == "0")
        {
            return s;
        }

        return s[0] == '-' ? s.Substring(1) : '-' + s;
    }

    //A>=B
    private static string SubAbs(string a, string b)
    {
        int i = a.Length - 1;
        int j = b.Length - 1;
        int borrow = 0;

        StringBuilder sr = new StringBuilder();
        while (i >= 0)
        {
            int da = a[i] - '0' - borrow;
            int db = j >= 0 ? b[j] - '0' : 0;

            if (da < db)
            {
                da += 10;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            sr.Insert(0, (char)('0' + (da - db)));
            i--;
            j--;
        }

        return TrimZeros(sr.ToString());
    }

    private static string AddAbs(string a, string b)
    {
        int i = a.Length - 1;
        int j = b.Length - 1;
        int carry = 0;

        StringBuilder sr = new StringBuilder();

        while (i >= 0 || j >= 0 || carry > 0)
        {
            int da = i >= 0 ? a[i] - '0' : 0;
            int db = j >= 0 ? b[j] - '0' : 0;
            int sum = da + db + carry;

            sr.Insert(0, (char)('0' + sum % 10));
            carry = sum / 10;
            i--;
            j--;
        }

        return TrimZeros(sr.ToString());
    }

    private static (bool sign, string abs) Normalize(string s)
    {
        s = TrimZeros(s);
        if (s[0] == '-')
        {
            return (true, s.Substring(1));
        }

        return (false, s);
    }

    private static string TrimZeros(string s)
    {
        if (s.Length == 0)
        {
            return "0";
        }

        int i = 0;
        while (i < s.Length - 1 && s[i] == '0')
        {
            i++;
        }

        return s.Substring(i);
    }

    private static int CompareAbs(string a, string b)
    {
        if (a.Length > b.Length)
        {
            return 1;
        }

        if (a.Length < b.Length)
        {
            return -1;
        }

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > b[i]) return 1;
            if (a[i] < b[i]) return -1;
        }

        return 0;
    }
}