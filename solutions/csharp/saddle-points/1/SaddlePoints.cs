namespace Exercism;

public static class SaddlePoints
{
    public static IEnumerable<(int, int)>  Calculate(int[,] matrix)
    {
        int rowsEastWest = matrix.GetLength(0);
        int colsNorthEast = matrix.GetLength(1);

        if (rowsEastWest == 0 || colsNorthEast == 0)
        {
            return [];
        }

        List<int> tallestTreesInEastWest = ExtractHighestTreesInEastWest(matrix, rowsEastWest, colsNorthEast);
        List<int> smallestTreesInEastWest = ExtractSmallestTreesInNorthSouth(matrix, rowsEastWest, colsNorthEast);
        
        return FindBestSituatedTreeIndices(matrix, rowsEastWest, colsNorthEast, tallestTreesInEastWest, smallestTreesInEastWest);
    }

    private static List<(int, int)> FindBestSituatedTreeIndices(int[,] matrix, 
        int rowsEastWest, 
        int colsNorthEast, 
        List<int> tallestTreesInEastWest, 
        List<int> smallestTreesInEastWest)
    {
        List<(int, int)> bestTreeIndices = [];
        for (int r = 0; r < rowsEastWest; r++)
        {
            for (int c = 0; c < colsNorthEast; c++)
            {
                int treeHeight = matrix[r, c];

                if (IsBestSituatedTreeInArea(treeHeight, tallestTreesInEastWest[r], smallestTreesInEastWest[c]))
                {
                    bestTreeIndices.Add((r + 1, c + 1));
                }
            }
        }

        return bestTreeIndices;
    }

    private static List<int> ExtractSmallestTreesInNorthSouth(int[,] matrix, int rowsEastWest, int colsNorthEast)
    {
        List<int> smallestTrees = [];
        for (int c = 0; c < colsNorthEast; c++)
        {
            int smallestTreeInEastWest = Enumerable.Range(0, rowsEastWest).Min(r => matrix[r, c]);
            smallestTrees.Add(smallestTreeInEastWest);
        }

        return smallestTrees;
    }

    private static List<int> ExtractHighestTreesInEastWest(int[,] matrix, int rowsEastWest, int colsNorthEast)
    {
        List<int> highestTrees = [];
        for (int r = 0; r < rowsEastWest; r++)
        {
            int tallestTreeInEastWest = Enumerable.Range(0, colsNorthEast).Max(c => matrix[r, c]);
            highestTrees.Add(tallestTreeInEastWest);
        }

        return highestTrees;
    }

    private static bool IsBestSituatedTreeInArea(int treeHeight, int tallestTreeInEastWest, int smallestTreeInSouthWest) => 
        treeHeight >= tallestTreeInEastWest && treeHeight <= smallestTreeInSouthWest;
}