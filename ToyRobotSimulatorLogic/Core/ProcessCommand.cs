using System;
using System.Text;

namespace ToyRobotSimulatorLogic.Core
{
    public class ProcessCommand
    {
        private readonly Robot _robot;
        private readonly Action<Position?, Directions> _updateAction;
        private readonly Action<string> _reportAction;

        public ProcessCommand(Robot robot, Action<Position?,
            Directions> updateAction, Action<string> reportAction)
        {
            _robot = robot;
            _updateAction = updateAction;
            _reportAction = reportAction;
        }

        public void Execute(string input)
        {
            if(string.IsNullOrEmpty(input)) return;

            string command = input.Trim().ToUpper();

            if(command.StartsWith("PLACE"))
            {
                /*
                 - "PLACE" is 5 characters
                 - The space after it is the 6th character
                 - So Substring(6) starts at index 6, right after the space
                 */
                string[] parts = command.Substring(6).Split(',');

                if (parts.Length != 3) return;

                int x, y;
                Directions _direction;

                bool _isValidX = int.TryParse(parts[0], out x);
                bool _isValidY = int.TryParse(parts[1], out y);
                bool _isValidDirection = Enum.TryParse(parts[2], out _direction);

                if(!_isValidX || !_isValidY || !_isValidDirection)
                    return;

                _robot.PlaceRobot(x, y, _direction);

                _updateAction(_robot.CurrentPosition, _robot.CurrentDirection);

                return;
            }

            if (_robot.IsRobotInPlace)
            {
                switch (command)
                {
                    case "MOVE":
                        _robot.Move();
                        break;
                    case "LEFT":
                        _robot.Left();
                        break;
                    case "RIGHT":
                        _robot.Right();
                        break;
                    case "REPORT":
                        string report = _robot.Report();
                        _reportAction(report);
                        break;
                    default:
                        return;
                }
                _updateAction(_robot.CurrentPosition, _robot.CurrentDirection);
            }
            
        }
    }
}
