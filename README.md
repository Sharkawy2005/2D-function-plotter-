# 2D Function Plotter

A Windows Forms app in C# that plots math functions typed in as text.

## What it does

- Type an equation in x and click **Plot**. It's drawn on a grid with x and y axes.
- Plot several functions on the same graph. Each one gets its own colour (blue, red, green, purple, orange).
- **Clear** removes every function from the graph.
- The default view runs from -10 to 10 on both axes.

## How it works

- Equations are parsed and evaluated with [mXparser](https://mathparser.org/), so you can type expressions like `sin(x) + x^2` instead of hard-coding them.
- Drawing uses GDI+ (`System.Drawing`). The app converts each point from math coordinates to screen pixels and joins the points into a line.

## Run it

1. Open the project in Visual Studio (Windows).
2. Install the `MathParser.org-mXparser` NuGet package.
3. Build and run.

## Built with

C#, .NET Windows Forms, GDI+, mXparser
