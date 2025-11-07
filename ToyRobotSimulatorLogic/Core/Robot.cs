using System;

namespace ToyRobotSimulatorLogic.Core
{
    public class Robot
    {
        private Position? _position;
        private Directions _direction;
        private readonly Table _table;

        public Robot(Table table)
        {
            _table = table;
        }

        public bool IsRobotInPlace
        {
            get
            {
                return _position.HasValue;
            }
        }

        public Position? CurrentPosition
        {
            get
            {
                return _position;
            }
        }

        public Directions CurrentDirection
        {
            get
            {
                return _direction;
            }
        }

        public void PlaceRobot(int x, int y, Directions direction)
        {
            Position pos = new Position(x, y);

            if (_table.IsPositionValid(pos))
            {
                _position = pos;
                _direction = direction;
            }
        }

        public void Move()
        {
            if (!_position.HasValue) return;

            Position newPos = _position.Value.Move(_direction);

            if (_table.IsPositionValid(newPos))
            {
                _position = newPos;
            }
        }

        public void Left()
        {
            if (!_position.HasValue) return;

            switch (_direction)
            {
                case Directions.NORTH:
                    _direction = Directions.WEST;
                    break;
                case Directions.WEST:
                    _direction = Directions.SOUTH;
                    break;
                case Directions.SOUTH:
                    _direction = Directions.EAST;
                    break;
                case Directions.EAST:
                    _direction = Directions.NORTH;
                    break;
            }
        }

        public void Right()
        {
            {
                if (!_position.HasValue) return;

                switch (_direction)
                {
                    case Directions.NORTH:
                        _direction = Directions.EAST;
                        break;
                    case Directions.EAST:
                        _direction = Directions.SOUTH;
                        break;
                    case Directions.SOUTH:
                        _direction = Directions.WEST;
                        break;
                    case Directions.WEST:
                        _direction = Directions.NORTH;
                        break;
                }
            }
        }

        public string Report()
        {
            if (!_position.HasValue) return "Robot is not in place.";

            return $"{_position.Value.X}, {_position.Value.Y}, {_direction}";
        }
    }
}
