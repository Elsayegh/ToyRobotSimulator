using Xunit;
using ToyRobotSimulatorLogic.Core;

public class ProcessCommandTests
{
    private Position? _finalPosition;
    private Directions _finalDirection;
    private string _reportOutput;

    private void SetPosition(Position? position, Directions direction)
    {
        _finalPosition = position;
        _finalDirection = direction;
    }

    private void CaptureReport(string report)
    {
        _reportOutput = report;
    }

    private ProcessCommand CreateCommand(Robot robot)
    {
        return new ProcessCommand(robot, SetPosition, CaptureReport);
    }

    [Fact]
    public void PlaceCommand_SetsCorrectPositionAndDirection()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 0,0,NORTH");

        Assert.NotNull(_finalPosition);
        Assert.Equal(0, _finalPosition.Value.X);
        Assert.Equal(0, _finalPosition.Value.Y);
        Assert.Equal(Directions.NORTH, _finalDirection);
    }

    [Fact]
    public void MoveCommand_UpdatesPositionCorrectly()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 0,0,NORTH");
        command.Execute("MOVE");

        Assert.Equal(0, _finalPosition.Value.X);
        Assert.Equal(1, _finalPosition.Value.Y);
    }

    [Fact]
    public void LeftCommand_ChangesDirectionCorrectly()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 0,0,NORTH");
        command.Execute("LEFT");

        Assert.Equal(Directions.WEST, _finalDirection);
    }

    [Fact]
    public void RightCommand_ChangesDirectionCorrectly()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 0,0,NORTH");
        command.Execute("RIGHT");

        Assert.Equal(Directions.EAST, _finalDirection);
    }

    [Fact]
    public void MoveCommand_DoesNotExceedTableBounds()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 0,4,NORTH");
        command.Execute("MOVE");

        Assert.Equal(0, _finalPosition.Value.X);
        Assert.Equal(4, _finalPosition.Value.Y); 
    }

    [Fact]
    public void ReportCommand_OutputsCorrectText()
    {
        var table = new Table();
        var robot = new Robot(table);
        var command = CreateCommand(robot);

        command.Execute("PLACE 1,2,EAST");
        command.Execute("REPORT");

        Assert.Equal("1, 2, EAST", _reportOutput);
    }
}