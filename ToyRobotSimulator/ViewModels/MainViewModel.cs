
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ToyRobotSimulatorLogic.Core;


namespace ToyRobotSimulator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public ICommand InputCommand { get; }
        public ICommand ResetCommand { get; }

        #region private members
        private ProcessCommand _processCommand;
        private Stack<(Position?, Directions)> UndoAndReset = new Stack<(Position?, Directions)>();
        private string _input;
        private string _report;
        private Position? _position;
        private Directions _direction;
        private double _robotOffsetX;
        private double _robotOffsetY;
        #endregion

        public MainViewModel()
        {
            Table _table = new Table();
            Robot _robot = new Robot(_table);
            _processCommand = new ProcessCommand(_robot, Update, UpdateReport);
            InputCommand = new RelayCommand(ExecuteCommand);
            ResetCommand = new RelayCommand(Reset);
        }

        #region private methods

        public void ExecuteCommand(object obj)
        {
            if (string.IsNullOrWhiteSpace(Input))
                return;

            _processCommand.Execute(Input);
            Input = string.Empty;

            OnPropertyChanged(nameof(Input)); // Also notify that Input was cleared
            OnPropertyChanged(nameof(DisplayPosition));
            OnPropertyChanged(nameof(DisplayDirection));
        }

        private void Reset(object obj)
        {
            _position = null;
            _direction = Directions.NORTH;
            UndoAndReset.Clear();
            Report = string.Empty;
            Input = string.Empty;

            UpdateVisuals();
            OnPropertyChanged(nameof(DisplayPosition));
            OnPropertyChanged(nameof(DisplayDirection));
            OnPropertyChanged(nameof(Input));
        }

        private void UpdateVisuals()
        {
            if (_position.HasValue)
            {
                RobotRow = 4 - _position.Value.Y; 
                RobotColumn = _position.Value.X;

                RobotOffsetX = _position.Value.X * 60;
                RobotOffsetY = (4 - _position.Value.Y) * 60;

                switch (_direction)
                {
                    case Directions.NORTH: RobotRotation = 0; break;
                    case Directions.EAST: RobotRotation = 90; break;
                    case Directions.SOUTH: RobotRotation = 180; break;
                    case Directions.WEST: RobotRotation = 270; break;
                }
            }
            else
            {
                RobotRow = 0;
                RobotColumn = 0;
                RobotOffsetX = 0;
                RobotOffsetY = 0;
                RobotRotation = 0;
            }

            OnPropertyChanged(nameof(RobotRow));
            OnPropertyChanged(nameof(RobotColumn));
            OnPropertyChanged(nameof(RobotOffsetX));
            OnPropertyChanged(nameof(RobotOffsetY));
            OnPropertyChanged(nameof(RobotRotation));
            OnPropertyChanged(nameof(DisplayPosition));
            OnPropertyChanged(nameof(DisplayDirection));
        }

        private void Update(Position? pos, Directions direction)
        {
            _position = pos;
            _direction = direction;

            RobotRow = 4 - _position.Value.Y; 
            RobotColumn = _position.Value.X;


            switch (_direction)
            {
                case Directions.NORTH: RobotRotation = 0; break;
                case Directions.EAST: RobotRotation = 90; break;
                case Directions.SOUTH: RobotRotation = 180; break;
                case Directions.WEST: RobotRotation = 270; break;
            }

            OnPropertyChanged(nameof(RobotRow));
            OnPropertyChanged(nameof(RobotColumn));
            OnPropertyChanged(nameof(RobotRotation));

            UpdateVisuals();

        }

        private void UpdateReport(string report)
        {
            Report = report;
        }

        #endregion

        #region public properties

        public int RobotRow { get; private set; }
        public int RobotColumn { get; private set; }
        public double RobotRotation { get; private set; }

        public double RobotOffsetX
        {
            get { return _robotOffsetX; }
            private set
            {
                _robotOffsetX = value;
                OnPropertyChanged();
            }
        }

       
        public double RobotOffsetY
        {
            get { return _robotOffsetY; }
            private set
            {
                _robotOffsetY = value;
                OnPropertyChanged();
            }
        }

        public string Input
        {
            get
            {
                return _input;
            }
            set
            {
                _input = value;
                OnPropertyChanged();
            }
        }

        public string Report
        {
            get
            {
                return _report;
            }
            set
            {
                _report = value;
                OnPropertyChanged();
            }
        }

        public string DisplayPosition
        {
            get
            {
                if (_position.HasValue)
                {
                    return $"{_position.Value.X}, {_position.Value.Y}";
                }
                else
                {
                    return "Robot is not in place yet";
                }
            }
        }

        public string DisplayDirection
        {
            get
            {
                if(_position.HasValue)
                {
                    return _direction.ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        #endregion

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
