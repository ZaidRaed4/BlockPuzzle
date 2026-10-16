using BlockPuzzle.Core;
using BlockPuzzle.View;
using UnityEngine;

namespace BlockPuzzle.Game
{
    public class LastMove
    {
        public GridBoard Grid;
        public Score Score;
        public Sprite[,] Sprites;
        public ShapeView Shape;
        public bool NewShapes;
    }
}