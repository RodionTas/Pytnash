namespace Library
{
    public static class MainClass
    {
        public static int[] GeneratePlates()
        {
            int[] plates = new int[16];
            for (int i = 0; i < 16; i++)
            {
                plates[i] = i;
            }

            Random rnd = new Random((int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            while (!IsSolvable(plates) || IsFinished(plates)) {
                for (int i = plates.Length - 1; i > 0; i--)
                {
                    int j = rnd.Next(0, plates.Length - 1);

                    int buf = plates[i];
                    plates[i] = plates[j];
                    plates[j] = buf;
                }
            }

            //plates = [4, 1, 2, 3, 0, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];

            return plates;
        }

        private static bool IsSolvable(int[] plates)
        {
            int invCount = 0;
            for (int i = 0; i < 16; i++)
            {
                for (int j = i + 1; j < 16; j++)
                {
                    if (plates[i] != 0 && plates[j] != 0 && plates[i] > plates[j])
                    {
                        invCount++;
                    }
                }
            }

            int emptyRow = 0;
            for (int i = 0; i < 16; i++)
            {
                if (plates[i] == 0)
                {
                    emptyRow = 4 - i / 4;
                    break;
                }
            }

            return (invCount + emptyRow) % 2 == 0;
        }

        /// <summary>
        ///     Поиск является ли сосед свободной клеткой
        /// </summary>
        /// <param name="curIndex"></param>
        /// <param name="plates"></param>
        /// <returns> -1, если нет свободных соседей, индекс, если такой сосед есть </returns>
        public static int FindFreeNeightbor(int curIndex, int[] plates)
        {
            for (int i = -1; i < 2; i++)
            {
                if (i != 0) {
                    try
                    {
                        if (plates[curIndex + i * 4] == 0) { return curIndex + i * 4; }
                    }
                    catch (Exception e) { }
                }
            }

            for (int i = -1; i < 2; i++)
            {
                if (i != 0)
                {
                    try
                    {
                        if (plates[curIndex + i] == 0) { return curIndex + i; }
                    }
                    catch (Exception e) { }
                }
            }

            return -1;
        }

        public static bool IsFinished(int[] plates)
        {
            for (int i = 0; i < 15; i++)
            {
                if (plates[i + 1] - plates[i] != 1)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
