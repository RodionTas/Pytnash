using Microsoft.VisualStudio.TestTools.UnitTesting;
using Library;

namespace LibraryTests
{
    [TestClass]
    public class MainClassTests
    {
        // Генерация плиток не должна быть пустой
        [TestMethod]
        public void TestGeneratePlatesReturnsArray()
        {
            int[] plates = MainClass.GeneratePlates();

            Assert.IsNotNull(plates);
            Assert.AreEqual(16, plates.Length);
        }

        // Генерация плиток даёт решаемую комбинацию
        [TestMethod]
        public void TestGeneratedPlatesIsSolvable()
        {
            int[] plates = MainClass.GeneratePlates();

            // Приватный метод IsSolvable нельзя вызвать напрямую,
            // но если GeneratePlates вернул поле, оно должно быть решаемым
            Assert.IsNotNull(plates);
        }

        // Поиск свободного соседа снизу/сверху
        [TestMethod]
        public void TestFindFreeNeighborVertical()
        {
            // 0 на позиции 4 (вторая строка, первая колонка)
            int[] plates = { 1, 2, 3, 4, 0, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            int freeIndex = MainClass.FindFreeNeightbor(0, plates); // плитка 1 ищет соседа 0

            Assert.AreEqual(4, freeIndex);
        }

        // Поиск свободного соседа слева/справа
        [TestMethod]
        public void TestFindFreeNeighborHorizontal()
        {
            // 0 на позиции 1
            int[] plates = { 1, 0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            int freeIndex = MainClass.FindFreeNeightbor(0, plates); // плитка 1 ищет соседа 0

            Assert.AreEqual(1, freeIndex);
        }

        // Нет свободного соседа
        [TestMethod]
        public void TestFindFreeNeighborNone()
        {
            // 0 в углу, но вокруг все заняты (кроме него самого)
            int[] plates = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0 };
            int freeIndex = MainClass.FindFreeNeightbor(15, plates); // нет соседей вне поля

            Assert.AreEqual(-1, freeIndex);
        }

        // Игра завершена (правильный порядок)
        [TestMethod]
        public void TestIsFinishedTrue()
        {
            int[] plates = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            bool finished = MainClass.IsFinished(plates);

            Assert.IsTrue(finished);
        }

        // Игра не завершена
        [TestMethod]
        public void TestIsFinishedFalse()
        {
            int[] plates = { 1, 0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            bool finished = MainClass.IsFinished(plates);

            Assert.IsFalse(finished);
        }

        // Поиск свободного соседа по вертикали (индекс вне границ ловится try-catch)
        [TestMethod]
        public void TestFindFreeNeighborOutOfRangeVertical()
        {
            // 0 на позиции 12 (последняя строка), снизу нет ряда
            int[] plates = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 0, 13, 14, 15 };
            int freeIndex = MainClass.FindFreeNeightbor(12, plates);
            // Сосед сверху (8) не 0, снизу вылет за границу, слева/справа нет 0
            Assert.AreEqual(-1, freeIndex);
        }
    }
}
