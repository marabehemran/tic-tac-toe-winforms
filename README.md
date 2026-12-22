# Tic-Tac-Toe

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat&logo=dotnet&logoColor=white) ![.NET Framework 4.7.2](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=flat&logo=dotnet&logoColor=white) ![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D4?style=flat)

A two-player X and O game for Windows, written in C# with Windows Forms.

![Tic-Tac-Toe](screenshots/winner.png)

## Features

- Turn indicator and winner display
- Checks all eight winning lines and highlights the winning one
- Detects a draw and rejects moves on a taken square
- Restart button

## Tech

C#, .NET Framework 4.7.2, Windows Forms, GDI+ for the board lines

## Run

1. Open `WindowsFormsApp5.sln` in Visual Studio 2022 with the **.NET desktop development** workload.
2. Press **F5**.

## How it works

Each square stores its state in the button's `Tag` (`?`, `X` or `O`). After every move, `CheckWinner` compares the tags along each line.
