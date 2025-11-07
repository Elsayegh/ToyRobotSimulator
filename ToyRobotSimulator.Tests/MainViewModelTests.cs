using Xunit;
using ToyRobotSimulator.ViewModels;

public class MainViewModelTests
{
    [Fact]
    public void ExecuteCommand_PlaceCommand_SetsCorrectPositionAndDirection()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 2,3,EAST";
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("2, 3", _mainViewModel.DisplayPosition);
        Assert.Equal("EAST", _mainViewModel.DisplayDirection);
    }

    [Fact]
    public void ExecuteCommand_MoveCommand_UpdatesPosition()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 1,1,NORTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "MOVE";
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("1, 2", _mainViewModel.DisplayPosition);
        Assert.Equal("NORTH", _mainViewModel.DisplayDirection);
    }

    [Fact]
    public void ExecuteCommand_LeftCommand_ChangesDirection()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 0,0,NORTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "LEFT";
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("0, 0", _mainViewModel.DisplayPosition);
        Assert.Equal("WEST", _mainViewModel.DisplayDirection);
    }

    [Fact]
    public void ExecuteCommand_RightCommand_ChangesDirection()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 0,0,NORTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "RIGHT";
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("0, 0", _mainViewModel.DisplayPosition);
        Assert.Equal("EAST", _mainViewModel.DisplayDirection);
    }

    [Fact]
    public void Reset_ClearsPositionAndReport()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 2,2,SOUTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "REPORT";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.ResetCommand.Execute(null);

        Assert.Equal("Robot is not in place yet", _mainViewModel.DisplayPosition);
        Assert.Equal(string.Empty, _mainViewModel.DisplayDirection);
        Assert.Equal(string.Empty, _mainViewModel.Report);
    }

    [Fact]
    public void ExecuteCommand_ReportCommand_SetsCorrectReportText()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 0,0,NORTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "REPORT";
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("0, 0, NORTH", _mainViewModel.Report);
    }

    [Fact]
    public void ExecuteCommand_InvalidCommand_DoesNotChangeState()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 1,1,NORTH";
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "DO Something"; // invalid
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("1, 1", _mainViewModel.DisplayPosition);
        Assert.Equal("NORTH", _mainViewModel.DisplayDirection);
    }

    [Fact]
    public void ExecuteCommand_MoveOffTable_IgnoredAndPositionUnchanged()
    {
        var _mainViewModel = new MainViewModel();

        _mainViewModel.Input = "PLACE 0,4,NORTH"; // top edge
        _mainViewModel.ExecuteCommand(null);

        _mainViewModel.Input = "MOVE"; // would go off-grid
        _mainViewModel.ExecuteCommand(null);

        Assert.Equal("0, 4", _mainViewModel.DisplayPosition);
        Assert.Equal("NORTH", _mainViewModel.DisplayDirection);
    }
}