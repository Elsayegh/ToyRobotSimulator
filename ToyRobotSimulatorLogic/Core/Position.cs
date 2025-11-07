using System;

namespace ToyRobotSimulatorLogic.Core
{
    public struct Position
    {
        public int X{ get; }
        public int Y{ get; }
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Position Move(Directions direction)
        {
            switch (direction)
            {
                case Directions.NORTH:
                    return new Position(X, Y + 1);
                case Directions.EAST:
                    return new Position(X + 1, Y);
                case Directions.SOUTH:
                    return new Position(X, Y - 1);
                case Directions.WEST:
                    return new Position(X - 1, Y);
                default:
                    throw new Exception("Invalid direction");
            }
        }
    }
}
