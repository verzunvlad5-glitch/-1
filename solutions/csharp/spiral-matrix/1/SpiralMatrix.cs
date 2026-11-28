public static class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        var matrix = new int[size, size];

        int row = 0, col = 0;
        int dRow = 0, dCol = 1;  // спочатку рухаємося праворуч

        for (int value = 1; value <= size * size; value++)
        {
            matrix[row, col] = value;

            int nextRow = row + dRow;
            int nextCol = col + dCol;

            // Повертаємо за годинниковою стрілкою, якщо вийшли за межі
            // або комірка вже заповнена
            if (nextRow < 0 || nextRow >= size ||
                nextCol < 0 || nextCol >= size ||
                matrix[nextRow, nextCol] != 0)
            {
                (dRow, dCol) = (dCol, -dRow);
                nextRow = row + dRow;
                nextCol = col + dCol;
            }

            row = nextRow;
            col = nextCol;
        }

        return matrix;
    }
}