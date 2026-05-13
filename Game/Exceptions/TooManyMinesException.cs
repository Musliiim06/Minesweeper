using System;

namespace Minesweeper.Exceptions
{
    public class TooManyMinesException : Exception
    {
        public TooManyMinesException(int mines, int max)
            : base($"Слишком много мин: {mines}. Максимум для этого поля: {max}.") { }
    }
}
