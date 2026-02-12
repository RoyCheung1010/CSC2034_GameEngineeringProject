# Game Engineering Project

A Unity-based game project developed as part of the CSC2034 Game Engineering course.

## Overview

This project is a 2D game built using Unity, featuring character movement, AI-controlled enemies, collectibles, and power-ups. The game demonstrates core game development concepts including scene management, prefab systems, physics, and game state management.

## Features

- **Player Character Control**: Move the protagonist around the game world
- **Enemy AI**: Intelligent ghost enemies with pathfinding behavior
- **Collectibles**: Pellets that can be collected for points
- **Power-ups**: Special items that provide temporary advantages
- **Score System**: High score tracking with persistent storage
- **Audio**: Sound effects for various game events
- **Scene Management**: Multiple scenes for gameplay and menus

## Project Structure

```
Assets/
├── Scripts/          # C# game scripts and logic
├── Scenes/           # Unity scene files
├── Prefabs/          # Reusable game object prefabs
├── Materials/        # Textures and material assets
├── Sounds/           # Audio files and clips
└── Resources/        # Runtime configuration files

ProjectSettings/      # Unity project configuration
Packages/            # Unity package dependencies
```

## Requirements

- **Unity Version**: 2022.3 LTS or later
- **Platform**: Windows, macOS, or Linux

## Installation

1. Clone this repository:
```bash
git clone https://github.com/RoyCheung1010/CSC2034_GameEngineeringProject.git
```

2. Open the project in Unity:
   - Launch Unity Hub
   - Click "Open project"
   - Select the `GameEngineeringProject` folder

3. Wait for Unity to import all assets and compile scripts

## How to Play

1. Open the `SampleScene` in the Scenes folder
2. Press Play in the Unity Editor
3. Use arrow keys or WASD to move the character
4. Collect pellets to increase your score
5. Avoid the ghost enemies
6. Use power-ups strategically to defeat enemies temporarily

## Controls

| Input | Action |
|-------|--------|
| Arrow Keys / WASD | Move character |
| Esc | Pause game (if implemented) |

## Game Objects

- **Fellow**: The player-controlled character
- **Ghost**: AI-controlled enemies that chase the player
- **Pellet**: Collectible items that award points
- **Powerup**: Special items that provide temporary invulnerability or abilities
- **Wall**: Static obstacles and level boundaries

## Development

This project was developed using:
- **Engine**: Unity
- **Language**: C#
- **Version Control**: Git

## File Descriptions

- `Assembly-CSharp.csproj` - C# project file containing compiled game scripts
- `GameEngineeringProject.sln` - Visual Studio solution file
- `scores.txt` - Persistent high score data

## Future Enhancements

- [ ] Multiple difficulty levels
- [ ] Additional power-up types
- [ ] More complex level designs
- [ ] Main menu and settings screen
- [ ] Mobile platform support
- [ ] Multiplayer functionality

## License

This project is part of an educational course. Please refer to your institution's guidelines regarding code reuse and distribution.

## Author

Roy Cheung

## Acknowledgments

- CSC2034 Game Engineering course instructors and teaching staff
- Unity documentation and community resources

---

**Note**: This is a work in progress. Features and gameplay may be subject to change during development.
