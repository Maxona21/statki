# Battleship Game - WPF Implementation

## Overview
A complete implementation of the Battleship game in WPF (Windows Presentation Foundation) using C# 12 and .NET 8. The game features a 10×10 board with randomly placed ships that the player must locate and sink.

## Architecture

### Project Structure
```
statki/
??? Models/
?   ??? BoardCell.cs      - Represents a single cell on the game board
?   ??? Ship.cs           - Represents a ship in the game
??? ViewModels/
?   ??? GameViewModel.cs   - Game logic and state management (MVVM pattern)
??? MainWindow.xaml        - UI layout (dynamic board generation)
??? MainWindow.xaml.cs     - Code-behind (ViewModel binding)
??? StateConverter.cs      - Value converter for cell state visualization
??? App.xaml               - Application configuration
```

## Key Features

### 1. **Dynamic Board Generation**
- 10×10 game board created dynamically using `ItemsControl` with `DataTemplate`
- Each cell is a `Button` with command binding
- Buttons are automatically laid out in a uniform grid

### 2. **Ship Placement**
- 10 ships with varying lengths (4, 3, 3, 2, 2, 2, 1, 1, 1, 1)
- Randomly placed on the board at game start
- Ships cannot overlap or be adjacent to each other (proper validation)

### 3. **Game Mechanics**
- Click any cell to fire a shot
- **Hit**: Cell turns red (??)
- **Miss**: Cell turns blue (?)
- Cannot fire at the same cell twice
- Game ends when all ships are sunk

### 4. **MVVM Pattern**
- **Model**: `BoardCell`, `Ship` classes
- **ViewModel**: `GameViewModel` with ICommand implementations
- **View**: XAML with data bindings

### 5. **Custom Commands**
- `FireCommand`: Execute when clicking a board cell
  - Parameter binding: `CommandParameter="{Binding .}"` (the cell)
  - Can execute check: Only fire at hidden cells when game is active
- `ResetGameCommand`: Start a new game

## Technical Highlights

### INotifyPropertyChanged Implementation
```csharp
public class BoardCell : INotifyPropertyChanged
{
    public CellState State { get; set; }  // Triggers PropertyChanged
    public string DisplayColor { get; }   // Computed property based on State
}
```

### RelayCommand Pattern
Implements `ICommand` interface for MVVM-friendly command binding:
```csharp
FireCommand = new RelayCommand<BoardCell>(Fire, CanFire);
```

### Data Binding Features
- **OneWay Binding**: `{Binding ShipsRemaining}`, `{Binding GameMessage}`
- **Value Converter**: `{Binding State, Converter={StaticResource StateConverter}}`
- **RelativeSource**: Button command binding to parent ItemsControl's DataContext
- **CommandParameter**: Pass cell object directly to command

### Dynamic UI Updates
- Color changes: `DisplayColor` property updates when `State` changes
- Status messages: `GameMessage` updates on each shot
- Ship counter: `ShipsRemaining` decrements as ships are sunk
- Game over state: Disables further shots when `GameOver = true`

## Game Rules

1. **Objective**: Locate and sink all 10 enemy ships
2. **Board Layout**: 10×10 grid (100 cells total)
3. **Ships Present**:
   - 1 ship of length 4
   - 2 ships of length 3
   - 3 ships of length 2
   - 4 ships of length 1
4. **Gameplay**:
   - Click any cell to fire
   - Red = Hit, Blue = Miss
   - Cannot fire at same cell twice
   - Game ends when all ships sunk
5. **Victory**: Sink all ships to win

## UI Elements

- **Title**: "? Battleship Game ?"
- **Status Bar**: Shows ships remaining and game status
- **Game Board**: 10×10 grid of buttons with color-coded cells
  - Gray (#E0E0E0): Unfired
  - Red (#FF0000): Hit
  - Blue (#0000FF): Miss
- **New Game Button**: Green button to reset and start over

## Color Scheme

| State | Color | Symbol |
|-------|-------|--------|
| Hidden | Light Gray | (empty) |
| Hit | Red | ?? |
| Miss | Blue | ? |

## Code Examples

### Firing a Shot
```csharp
private void Fire(BoardCell? cell)
{
    if (cell?.HasShip ?? false)
        cell.State = CellState.Hit;
    else
        cell.State = CellState.Miss;
    CheckGameOver();
}
```

### Checking Victory
```csharp
private void CheckGameOver()
{
    int shipsLeft = _ships.Count(s => !s.IsSunk(GetBoard()));
    if (shipsLeft == 0)
    {
        GameOver = true;
        GameMessage = "?? You won! All ships have been sunk!";
    }
}
```

### Random Ship Placement
```csharp
while (!placed)
{
    int row = _random.Next(10);
    int col = _random.Next(10);
    
    if (CanPlaceShip(row, col, length, isHorizontal))
    {
        // Place ship and add to list
        placed = true;
    }
}
```

## Running the Game

1. Build the solution: `dotnet build`
2. Run the application: `dotnet run`
3. Click cells to fire shots
4. Click "New Game" to restart

## Technologies Used

- **Framework**: .NET 8
- **Language**: C# 12
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Pattern**: MVVM (Model-View-ViewModel)

## Future Enhancements

- Two-player mode (local multiplayer)
- AI opponent with strategic targeting
- Manual ship placement UI
- Difficulty levels
- Game statistics (shots fired, accuracy, time)
- Sound effects and animations
- Persistent high scores
