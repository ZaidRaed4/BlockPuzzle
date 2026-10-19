namespace BlockPuzzle.Core
{
    public class Score
    {
        public const int PointsPerBlock = 1;
        public const int PointsPerLine = 10;
        public const int ComboGraceMoves = 2;

        private int _movesWithoutClear;

        public int Value { get; private set; }
        public int Combo { get; private set; }

        public int AddPlacement(int blocks, int lines)
        {
            int before = Value;
            Value += blocks * PointsPerBlock;

            if (lines > 0)
            {
                Combo++;
                _movesWithoutClear = 0;
                Value += lines * lines * PointsPerLine * Combo;
            }
            else
            {
                _movesWithoutClear++;

                if (_movesWithoutClear >= ComboGraceMoves)
                    Combo = 0;
            }

            return Value - before;
        }

        public Score Copy() => (Score)MemberwiseClone();
    }
}