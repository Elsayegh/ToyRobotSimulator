# ToyRobotSimulator

A WPF-based desktop application that simulates a toy robot navigating a 5×5 tabletop grid. Built with  MVVM architecture and C#


# Technologies Used


- Language: C# 

- Framework: .NET 6.0 (Windows-specific)

- UI: WPF (Windows Presentation Foundation)

- Architecture: MVVM 

- Testing: xUnit + Microsoft.NET.Test.Sdk

- IDE: Visual Studio 2022

---


# Project Structure

ToyRobotSimulator/

├── ToyRobotSimulator/

    # WPF UI layer

├── ToyRobotSimulatorLogic/ 



# Core robot logic and command processing

├── ToyRobotSimulator.Tests/
	xUnit test suite

└── README.md


- ToyRobotSimulatorLogic contains Robot, Table, Position, and ProcessCommand

- ToyRobotSimulator contains MainViewModel, MainView

- ToyRobotSimulator.Tests contains handcrafted unit tests for logic and ViewModel behavior

---


# Features

- Commands:

 - PLACE X,Y,FACING

 - MOVE

 - LEFT / RIGHT

 - REPORT

 - UNDO

 - RESET

- Visual grid with pixel-perfect robot placement

- Directional rotation and offset calculation

- Robot never falls off

- Reset to original state

- Clean separation of logic and UI

---


# How to Run Tests

1. Open Developer PowerShell or terminal

2. Navigate to the test project folder:

  bash

  cd ToyRobotSimulator.Tests

- Run tests:

	dotnet test
or from Visual Studio,  Test > Run All Tests


# How to Build and Run

- Clone the repository:

- Open the solution in Visual Studio 2022

- Build the solution


# Future Improvements 

- Add command history control with timestamps

- Keyboard shortcuts for MOVE/LEFT/RIGHT

- Save/load robot state to file

- Support for multiple robots

- Extend grid size dynamically

- Add animation for robot movement

- Add error messages for when an invalid command inserted