# Shape Collector

## About the Game
Shape Collector is a simple 3D game developed using Unity and C#. Players need to find and click the correct target shape before time runs out.

The game becomes more challenging as time passes by unlocking new shapes and expanding the movement area.

## Game Features
- 3D shape clicking gameplay
- Score and lives system
- 5-second countdown timer
- Random shape movement
- Increasing movement speed
- New shapes unlock over time
- Expanding movement area
- Game Over screen
- Restart and Main Menu options
- How to Play rules panel

## Shapes
The game includes five shapes:
- Cube
- Sphere
- Capsule
- Cylinder
- Quad

New shapes are unlocked as the game progresses.

## Game Rules
1. Click the correct target shape to earn points.
2. Clicking the wrong shape deducts 5 points and 1 life.
3. Each round has a 5-second time limit.
4. Running out of time deducts 5 points and 1 life.
5. New shapes unlock as time passes.
6. The movement area expands to increase difficulty.
7. The game ends when the score falls below 0 or lives reach 0.

## Technologies Used
- Unity
- C#
- Visual Studio
- GitHub

## OOP Concepts
This project demonstrates four Object-Oriented Programming (OOP) concepts:

- **Encapsulation:** GameManager manages game data and controls access to the score.
- **Inheritance:** CubeShape, SphereShape, CapsuleShape, CylinderShape and QuadShape inherit from the Shape class.
- **Polymorphism:** Each shape implements its own GetShapeName() and GetPoints() methods.
- **Abstraction:** Shape is an abstract base class that defines common shape behaviours.

## How to Run
1. Clone or download this repository.
2. Open the project using Unity Hub.
3. Open the TitleScene.
4. Press Play to start the game.

## Developer
Diploma in Computer Science Student  
New Era University College (NEUC)
