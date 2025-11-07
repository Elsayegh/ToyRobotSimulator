

namespace ToyRobotSimulatorLogic.Core
{
    public class Table
    {
        private readonly int _width;
        private readonly int _height;

        public Table(int width = 5, int height = 5)
        {
            _width = width;
            _height = height;
        }

        public bool IsPositionValid(Position pos)
        {
            return pos.X >= 0 && pos.X < _width &&
                   pos.Y >= 0 && pos.Y < _height;
        }
    }
}
