using System;

namespace Minesweeper.Exceptions
{
    public class InvalidBoardSizeException : Exception
    {
        public InvalidBoardSizeException(int size)
            : base($"Недопустимый размер поля: {size}. Минимум 5, максимум 30.") { }
    }
}

