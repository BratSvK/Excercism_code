using System.Text;

public static class CryptoSquare
{
    private const int PairSize = 2;
    private const int IsIdealCommonMultiplesNotFound = -1;
    private const char EmptySpace = ' ';

    public static string Ciphertext(string plaintext)
    {
        if (string.IsNullOrWhiteSpace(plaintext))
        {
            return string.Empty;
        }

        ReadOnlySpan<char> normalizedText = GetNormalizedText(plaintext);
        int textLenght = normalizedText.Length;

        if (textLenght < PairSize)
        {
            return normalizedText.ToString();
        }

        (int r, int c) = GetRectangleClosestToSquareFaster(textLenght);
        var textMash = BuildCipherMiddlemanMash(normalizedText, textLenght, r, c);

        return CreateCipherText(r, c, textMash);
    }

    private static char[,] BuildCipherMiddlemanMash(ReadOnlySpan<char> normalizedText, int textLenght, int r, int c)
    {
        char[,] textMash = new char[r, c];
        for (int row = 0; row < r; row++)
        {
            for (int col = 0; col < c; col++)
            {
                int index = (row * c) + col;
                if (index >= textLenght)
                {
                    textMash[row, col] = EmptySpace;
                    continue;
                }

                textMash[row, col] = normalizedText[index];
            }
        }

        return textMash;
    }

    private static string CreateCipherText(int r, int c, char[,] textMash)
    {
        StringBuilder sb = new();
        for (int col = 0; col < c; col++)
        {
            for (int row = 0; row < r; row++)
            {
                char charToInsert = textMash[row, col];
                sb.Append(charToInsert);

                if (row == r - 1 && col != c - 1)
                {
                    sb.Append(EmptySpace);
                }

            }
        }

        return sb.ToString();
    }

    private static ReadOnlySpan<char> GetNormalizedText(string plaintext) => string
        .Join("", plaintext.Trim().Where(char.IsLetterOrDigit))
        .ToLowerInvariant()
        .AsSpan();

    private static (int r, int c) GetRectangleClosestToSquareFaster(int textLenght)
    {
        var columns = (int)Math.Ceiling(Math.Sqrt(textLenght));
        var rows = (textLenght + columns - 1) / columns;

        return (rows, columns);
    }

    private static (int r, int c) GetRectangleClosestToSquare(int textLenght)
    {
        int idealIndice = TrySearchForCommonMultiples(textLenght, out List<int[]> foundMultiples);
        if (idealIndice != IsIdealCommonMultiplesNotFound)
        {
            int[] idealSizes = foundMultiples[idealIndice];

            return (idealSizes.Min(), idealSizes.Max());
        }

        return (0, 0);
    }

    private static int TrySearchForCommonMultiples(int textLenght, out List<int[]> multiplesOptions)
    {
        multiplesOptions = [];
        int idealIndice = IsIdealCommonMultiplesNotFound;
        
        while (idealIndice == IsIdealCommonMultiplesNotFound)
        {
            multiplesOptions = GetCommonMultiplesOptions(textLenght++);
            idealIndice = GetIdealOptionIndice(multiplesOptions);
        }

        return idealIndice;
    }

    private static int GetIdealOptionIndice(List<int[]> multiplesOptions)
    {
        const int idealSquareRectangleProportion = 1;

        int foundPairIndice = IsIdealCommonMultiplesNotFound;
        for (var i = 0; i < multiplesOptions.Count; i++)
        {
            int[] actualMultiplePair = multiplesOptions[i];

            int pairDistance = Math.Abs(actualMultiplePair[0] - actualMultiplePair[1]);
            if (pairDistance <= idealSquareRectangleProportion)
            {
                foundPairIndice = i;
                break;
            }
        }

        return foundPairIndice;
    }

    private static List<int[]> GetCommonMultiplesOptions(int rectangleSize)
    {
        List<int[]> multiples = [];

        Queue<int> nodes = [];
        HashSet<int> visitedNodes = [];
        nodes.Enqueue(rectangleSize);
        while (nodes.Count > 0)
        {
            int nodeNumber = nodes.Dequeue();
            visitedNodes.Add(nodeNumber);

            if (IsPrime(nodeNumber, out int divider))
            {
                continue; 
            }

            nodeNumber /= divider;
            if (visitedNodes.Contains(nodeNumber))
            {
                continue;
            }

            int[] visitedPair = { nodeNumber, rectangleSize / nodeNumber };
            multiples.Add(visitedPair);

            foreach (int item in visitedPair)
            {
                nodes.Enqueue(item);
            }
        }


        return multiples;
    }

    public static bool IsPrime(int number, out int divider)
    {
        divider = PairSize;
        if (number <= 1)
        {
            divider = 1;

            return false;
        }

        if (number == 2) return true;
        if (number % 2 == 0) return false;

        var boundary = (int)Math.Floor(Math.Sqrt(number));

        for (int i = 3; i <= boundary; i += 2)
        {
            if (number % i == 0)
            {
                divider = i;

                return false;
            }
        }
            
        return true;
    }

    ///// <summary>
    ///// Euklidov algo
    ///// </summary>
    //private static int NSD,(int left, int right)
    //{
    //    while (right != 0)
    //    {
    //        (left, right) = (right, left % right);
    //    }

    //    return left;
    //}
}